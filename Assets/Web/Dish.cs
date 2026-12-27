using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// The game on oliverneal.dev: it opens on a dish with life in it, which goes on living while it waits for the first click.
public class Dish : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin() => new GameObject("Game").AddComponent<Dish>();

    Canvas canvas; RectTransform topBar, info; GameObject counter; Vector2 infoAt;

    IEnumerator Start()
    {
        Web.Wait(false);

        var ui = UIManager.Instance.transform;
        canvas = ui.GetComponent<Canvas>();
        // The panels were laid out for a 16:9 window. In a wider one they'd run off the top and bottom.
        ui.GetComponent<CanvasScaler>().screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        topBar = (RectTransform)ui.Find("TopBarUI");
        info = (RectTransform)topBar.Find("InfoButton");
        infoAt = info.anchoredPosition;
        counter = ui.Find("DataText").gameObject;

        yield return null;   // the save has been read by now, and the camera set
        var cam = Camera.main;
        var half = new Vector2(cam.orthographicSize * cam.aspect, cam.orthographicSize);
        EntityManager.Instance.Fill(new Rect((Vector2)cam.transform.position - half, half * 2));
        yield return null;
        yield return null;
        yield return new WaitForEndOfFrame();
        Web.Ready();
    }

    void Update()
    {
        if (Web.Waiting && (Input.anyKeyDown || Input.mouseScrollDelta.y != 0)) Web.Go();
    }

    /// The page's strip lies across the top until the first click, and its three buttons stay in the corner.
    void LateUpdate()
    {
        if (!info) return;
        // Not half of a row of buttons showing below the strip
        bool covered = Web.Waiting && Screen.height - Top(topBar.Find("PurchasePanelButton")) < Web.Inset.y;
        if (topBar.gameObject.activeSelf == covered) { topBar.gameObject.SetActive(!covered); counter.SetActive(!covered); }

        // The information button moves along if it would be under the page's own
        info.anchoredPosition = infoAt;
        info.GetWorldCorners(corners);
        float over = corners[2].x - (Screen.width - Web.Tools.x);
        if (over > 0 && Screen.height - corners[2].y < Web.Tools.y) info.anchoredPosition += Vector2.left * (over / canvas.scaleFactor + 12);
    }
    readonly Vector3[] corners = new Vector3[4];
    float Top(Transform t) { ((RectTransform)t).GetWorldCorners(corners); return corners[1].y; }
}
