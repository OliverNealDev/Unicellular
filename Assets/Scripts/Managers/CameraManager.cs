using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// Looking around the dish: drag to pan, wheel or pinch to zoom, click or tap a cell to follow it.
public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance;

    private const float SmallestView = 1f, LargestView = 200f;

    private Camera cam;
    private Vector3 ResetCamera;
    private float size; // Half the height of the view, in units, before the wider look it opens with
    private int screenHeight;
    private bool isCentring;
    public Unicell followedUnicell;
    private Unicell hoveredUnicell;

    // What's pressing on the dish itself. A finger that lands on a button belongs to the button until it lifts.
    private readonly List<int> fingers = new List<int>(2);
    private readonly List<Vector2> fingerPositions = new List<Vector2>(2);
    private bool isPressed, isTap;
    private Vector2 pressPosition, lastPosition;
    private Unicell pressedUnicell;

    private readonly List<Collider2D> nearby = new List<Collider2D>(32);
    private ContactFilter2D anything;
    private readonly List<RaycastResult> covering = new List<RaycastResult>(8);
    private PointerEventData probe;

    void Awake()
    {
        Instance = this;

        cam = GetComponent<Camera>();
        ResetCamera = transform.position;
        anything = ContactFilter2D.noFilter;
        screenHeight = Screen.height;
        size = HomeSize();
        Apply();
        Web.TouchChanged += OnTouchChanged;
    }

    void OnDestroy()
    {
        Web.TouchChanged -= OnTouchChanged;
    }

    void OnTouchChanged(bool isTouch)
    {
        Hover(null);
        fingers.Clear();
        fingerPositions.Clear();
        isPressed = isTap = false;
    }

    /// The view the game opens on: cells big enough to have faces, and no wider than the dish.
    float HomeSize()
    {
        float shape = (float)Screen.width / Screen.height;
        return Mathf.Min(Screen.height / Web.Px / 28f, Mathf.Sqrt(3200f / (4 * shape)));
    }

    void Apply()
    {
        cam.orthographicSize = size * Mathf.Lerp(1, 1.45f, Web.Opening);
    }

    private float UnitsPerPixel => 2 * cam.orthographicSize / Screen.height;

    /// The part of the dish that can be seen.
    public Rect View
    {
        get
        {
            Vector2 half = new Vector2(cam.orthographicSize * Screen.width / Screen.height, cam.orthographicSize);
            return new Rect((Vector2)transform.position - half, half * 2);
        }
    }

    /// Far enough from where it began to want a way back.
    public bool IsAway
    {
        get
        {
            if (followedUnicell != null || isCentring) return false;
            Vector2 off = transform.position - ResetCamera;
            Rect view = View;
            float zoom = size / HomeSize();
            return Mathf.Abs(off.x) > view.width * 0.6f || Mathf.Abs(off.y) > view.height * 0.6f || zoom > 2.2f || zoom < 0.4f;
        }
    }

    public void Centre()
    {
        StopFollowing();
        isCentring = true;
    }

    void Update()
    {
        // Turned over or resized: cells stay the size they were
        if (Screen.height != screenHeight)
        {
            size = Mathf.Clamp(size * Screen.height / screenHeight, SmallestView, LargestView);
            screenHeight = Screen.height;
        }
        Apply();

        if (Web.Touch)
        {
            Fingers();
        }
        else
        {
            Mouse();
        }
    }

    void LateUpdate()
    {
        float ease = 1 - Mathf.Exp(-8 * Time.unscaledDeltaTime);
        if (followedUnicell != null)
        {
            // In the middle of whatever the panels leave clear
            Vector2 middle = Layout.Instance.Clear.center - new Vector2(Screen.width, Screen.height) / 2;
            Vector3 target = followedUnicell.Body.position - (Vector3)(middle * UnitsPerPixel);
            target.z = ResetCamera.z;
            transform.position = Vector3.Lerp(transform.position, target, ease);
        }
        else if (isCentring)
        {
            transform.position = Vector3.Lerp(transform.position, ResetCamera, ease);
            size = Mathf.Lerp(size, HomeSize(), ease);
            Apply();
            isCentring = Vector3.Distance(transform.position, ResetCamera) > 0.05f || Mathf.Abs(size - HomeSize()) > 0.05f;
        }
    }

    // ---------- by mouse ----------
    void Mouse()
    {
        Vector2 position = Input.mousePosition;
        bool isCovered = EventSystem.current && EventSystem.current.IsPointerOverGameObject();

        if (!isPressed && !isCovered && (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)))
        {
            isPressed = true;
            isTap = Input.GetMouseButtonDown(0);
            pressPosition = lastPosition = position;
            pressedUnicell = isTap ? Nearest(position, 16) : null;
        }
        else if (isPressed && !Input.GetMouseButton(0) && !Input.GetMouseButton(1))
        {
            isPressed = false;
            if (isTap) Pick(pressedUnicell);
            isTap = false;
        }
        else if (isPressed)
        {
            Drag(position, 4);
        }

        if (!isTap) Hover(isPressed || isCovered ? null : Nearest(position, 16));

        // Reset Camera with middle click
        if (Input.GetKeyDown(KeyCode.Mouse2))
        {
            Centre();
        }

        float wheel = Mathf.Clamp(Input.mouseScrollDelta.y, -3, 3);
        if (wheel != 0 && !isCovered)
        {
            isCentring = false;
            size = Mathf.Clamp(size - wheel * (size / 20), SmallestView, LargestView);
            Apply();
        }
    }

    void Hover(Unicell unicell)
    {
        if (ReferenceEquals(unicell, hoveredUnicell)) return;
        if (hoveredUnicell != null) hoveredUnicell.isHovered = false;
        hoveredUnicell = unicell;
        if (unicell != null)
        {
            unicell.isHovered = true;
            SelectSquareManager.Instance.InstantiateSelectSquare(unicell);
            UIManager.Instance.ShowUnicellStats(unicell);
        }
        else
        {
            UIManager.Instance.HideUnicellStats();
        }
    }

    // ---------- by fingers ----------
    void Fingers()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            int known = fingers.IndexOf(touch.fingerId);

            if (touch.phase == TouchPhase.Began)
            {
                if (known >= 0 || fingers.Count == 2 || IsCovered(touch.position)) continue;
                fingers.Add(touch.fingerId);
                fingerPositions.Add(touch.position);
                isCentring = false;
                isTap = fingers.Count == 1;
                if (isTap)
                {
                    // Cells don't keep still, so it's the one that was there when the finger landed
                    pressPosition = lastPosition = touch.position;
                    pressedUnicell = Nearest(touch.position, 28);
                }
            }
            else if (known < 0)
            {
                continue;
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                fingers.RemoveAt(known);
                fingerPositions.RemoveAt(known);
                if (isTap && touch.phase == TouchPhase.Ended) Pick(pressedUnicell);
                isTap = false;
                if (fingers.Count == 1) lastPosition = fingerPositions[0];
            }
            else if (fingers.Count == 1)
            {
                fingerPositions[0] = touch.position;
                Drag(touch.position, 8);
            }
        }

        if (fingers.Count == 2) Pinch();
    }

    void Pinch()
    {
        Vector2 a = fingerPositions[0], b = fingerPositions[1], newA = a, newB = b;
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.fingerId == fingers[0]) newA = touch.position;
            else if (touch.fingerId == fingers[1]) newB = touch.position;
        }
        fingerPositions[0] = newA;
        fingerPositions[1] = newB;

        // What was between the fingers stays between them
        Vector2 screen = new Vector2(Screen.width, Screen.height) / 2, was = (a + b) / 2 - screen, now = (newA + newB) / 2 - screen;
        Vector2 point = (Vector2)transform.position + was * UnitsPerPixel;
        size = Mathf.Clamp(size * Mathf.Max(1, Vector2.Distance(a, b)) / Mathf.Max(1, Vector2.Distance(newA, newB)), SmallestView, LargestView);
        Apply();
        if (followedUnicell == null) MoveTo(point - now * UnitsPerPixel);
    }

    bool IsCovered(Vector2 position)
    {
        if (!EventSystem.current) return false;
        if (probe == null) probe = new PointerEventData(EventSystem.current);
        probe.position = position;
        covering.Clear();
        EventSystem.current.RaycastAll(probe, covering);
        return covering.Count > 0;
    }

    // ---------- both ----------
    /// The dish stays under the pointer.
    void Drag(Vector2 position, float slack)
    {
        if (isTap && Vector2.Distance(position, pressPosition) > slack * Web.Px)
        {
            isTap = false;
            lastPosition = position;
        }
        if (isTap || position == lastPosition) return;

        isCentring = false;
        if (followedUnicell != null) StopFollowing();
        MoveTo((Vector2)transform.position - (position - lastPosition) * UnitsPerPixel);
        lastPosition = position;
    }

    void MoveTo(Vector2 position)
    {
        transform.position = new Vector3(position.x, position.y, ResetCamera.z);
    }

    /// The cell nearest to a point on the screen, if there's one within reach (in CSS pixels).
    Unicell Nearest(Vector2 position, float reach)
    {
        Vector2 point = cam.ScreenToWorldPoint(position);
        int count = Physics2D.OverlapCircle(point, reach * Web.Px * UnitsPerPixel, anything, nearby);
        Unicell nearest = null;
        float least = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            if (!nearby[i].TryGetComponent(out Unicell unicell)) continue;
            float distance = Vector2.Distance(point, unicell.Body.position) - unicell.Body.localScale.x / 2;
            if (distance < least)
            {
                least = distance;
                nearest = unicell;
            }
        }
        return nearest;
    }

    void Pick(Unicell unicell)
    {
        if (unicell != null)
        {
            FollowUnicell(unicell);
        }
        else if (UIManager.Instance.isStatsLocked)
        {
            StopFollowing();
        }
        else
        {
            Layout.Instance.TapOutside();
        }
    }

    public void FollowUnicell(Unicell unicell)
    {
        isCentring = false;
        followedUnicell = unicell;
        UIManager.Instance.LockUnicellStats(unicell);
        SelectSquareManager.Instance.InstantiateSelectSquare(unicell);
    }

    public void StopFollowing()
    {
        followedUnicell = null;
        UIManager.Instance.UnlockAndHideUnicellStats();
    }
}
