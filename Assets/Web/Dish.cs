using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// The game on the web: it opens on a dish with life in it, and goes on living while it waits for the player's first touch.
public class Dish : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        SceneManager.sceneLoaded += (s, m) => New();
        New();
    }

    static void New()
    {
        UIManager.Instance.gameObject.AddComponent<Layout>();
        new GameObject("Game").AddComponent<Dish>();
    }

    static bool begun;

    IEnumerator Start()
    {
        Input.simulateMouseWithTouches = false;   // or two fingers would be a right click
        EventSystem.current.sendNavigationEvents = false;   // or the space bar would press the last button again
        EntityManager.MostAlive = int.MaxValue;
        Time.maximumDeltaTime = .1f;   // a slow phone runs the dish slower, instead of falling further and further behind
        if (!begun) Web.Wait(false);   // starting over doesn't bring the page's strip back
        begun = true;

        Sharpness(Web.Touch);
        Web.TouchChanged += Sharpness;

        yield return null;   // the save has been read by now
        Rect view = CameraManager.Instance.View;
        EntityManager.Instance.Fill(view, Mathf.Clamp((int)(Screen.width / Web.Px * Screen.height / Web.Px / 7000), 72, 240));
        yield return null;
        yield return null;
        yield return new WaitForEndOfFrame();
        Web.Ready();
    }

    void OnDestroy() => Web.TouchChanged -= Sharpness;

    /// A phone's pixels are too small for jagged edges to show, and smoothing them costs it dearly.
    static void Sharpness(bool touch)
    {
        Camera.main.GetUniversalAdditionalCameraData().antialiasing = touch ? AntialiasingMode.None : AntialiasingMode.SubpixelMorphologicalAntiAliasing;
    }

    void Update()
    {
        if (Web.Waiting && (Input.touchCount > 0 || Input.anyKeyDown || Input.mouseScrollDelta.y != 0)) Web.Go();
        KeepUp();
    }

    float frame = 1 / 60f, since;

    /// There's no limit to a colony until the device falls below 26 frames a second. Then only as many cells as it can draw at about 45
    /// are kept alive for the rest of the visit, each standing for a few of the player's, so that they earn the same.
    void KeepUp()
    {
        float took = Time.unscaledDeltaTime;
        if (Time.timeScale == 0 || took > .5f) return;
        frame = Mathf.Lerp(frame, took, took / 3);
        since += took;
        int alive = EntityManager.Instance.Alive;
        if (frame < 1 / 26f || since < 8 || alive < 300) return;
        EntityManager.MostAlive = Mathf.Max(250, (int)(alive * Mathf.Clamp(1 / 45f / frame, .3f, .8f)));
        frame = 1 / 45f;
        since = 0;
    }
}
