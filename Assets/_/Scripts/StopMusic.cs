using System.Collections;
using UnityEngine;

public class StopMusic : MonoBehaviour
{
    [SerializeField] private float fadeTime = 1f;

    private IEnumerator Start()
    {
        MusicPlayer mp = FindFirstObjectByType<MusicPlayer>();
        if (mp == null) yield break;

        AudioSource music = mp.GetComponent<AudioSource>();
        if (music != null)
        {
            float startVolume = music.volume;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / fadeTime;
                music.volume = Mathf.Lerp(startVolume, 0f, t);
                yield return null;
            }
        }

        // Supprimé pour de bon : le prochain niveau aura la sienne
        Destroy(mp.gameObject);
    }
}