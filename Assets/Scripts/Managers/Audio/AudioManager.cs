using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

/// Plays the songs in a random order, with a gap between them. On the web each is fetched as it's played (see music.jslib).
public class MusicManager : MonoBehaviour
{
    [SerializeField] private List<string> songs = new List<string>(); // files in StreamingAssets
    [SerializeField] private float fadeDuration = 2f; // fade in duration in seconds

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void SongPlay(string url);
    [DllImport("__Internal")] private static extern void SongSet(float volume, int on);
    [DllImport("__Internal")] private static extern int SongOver();
#else
    private static void SongPlay(string url) { }
    private static void SongSet(float volume, int on) { }
    private static int SongOver() => 0;
#endif

    private float volume;

    void Start()
    {
        if (songs.Count > 0)
        {
            StartCoroutine(PlayShuffledMusic());
        }
    }

    void Update()
    {
        // The page's own sound button and pause work on this
        SongSet(volume * AudioListener.volume, AudioListener.pause ? 0 : 1);
    }

    void OnDestroy()
    {
        SongSet(0, 0);
    }

    void ShufflePlaylist()
    {
        // Shuffle using Fisher-Yates algorithm
        for (int i = 0; i < songs.Count; i++)
        {
            int randomIndex = Random.Range(i, songs.Count);
            (songs[i], songs[randomIndex]) = (songs[randomIndex], songs[i]);
        }
    }

    IEnumerator PlayShuffledMusic()
    {
        while (true)
        {
            ShufflePlaylist();
            for (int i = 0; i < songs.Count; i++)
            {
                volume = 0;
                SongPlay(Application.streamingAssetsPath + "/" + songs[i]);

                while (SongOver() == 0)
                {
                    volume = Mathf.MoveTowards(volume, 1, Time.deltaTime / fadeDuration);
                    yield return null;
                }

                // Wait an additional random delay (20 to 60 seconds)
                yield return new WaitForSeconds(Random.Range(20f, 60f));
            }
        }
    }
}
