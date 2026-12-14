using System.Collections;
using UnityEngine;

public class AdaptiveAmbience : MonoBehaviour
{
    public AudioSource roomTone;
    public AudioSource eerieAtmosphere;
    public AudioSource ambientDrone;

    [Range(0f, 1f)] public float roomVolume = 0.35f;
    [Range(0f, 1f)] public float eerieVolume = 0.25f;
    [Range(0f, 1f)] public float droneVolume = 0.25f;
    [Min(0f)] public float fadeDuration = 8f;

    [Header("Intermittent Drone")]
    public Vector2 droneSilenceRange = new Vector2(10f, 25f);
    public Vector2 droneHoldRange = new Vector2(8f, 15f);
    [Min(0f)] public float droneFadeIn = 4f;
    [Min(0f)] public float droneFadeOut = 5f;

    private bool eerieActivated;
    private bool droneActivated;

    void Start()
    {
        Prepare(roomTone, roomVolume);
        Prepare(eerieAtmosphere, 0f);
        Prepare(ambientDrone, 0f);
    }

    void Prepare(AudioSource source, float volume)
    {
        if (source == null) return;
        source.loop = true;
        source.volume = volume;
        if (source.clip != null) source.Play();
    }

    public void ActivateEerieAtmosphere()
    {
        if (eerieActivated || eerieAtmosphere == null) return;
        eerieActivated = true;
        StartCoroutine(FadeIn(eerieAtmosphere, eerieVolume));
    }

    public void ActivateAmbientDrone()
    {
        if (droneActivated || ambientDrone == null) return;
        droneActivated = true;
        StartCoroutine(DroneCycle());
    }

    IEnumerator DroneCycle()
    {
        while (ambientDrone != null)
        {
            yield return new WaitForSeconds(RandomDelay(droneSilenceRange));
            yield return Fade(ambientDrone, droneVolume, droneFadeIn);
            yield return new WaitForSeconds(RandomDelay(droneHoldRange));
            yield return Fade(ambientDrone, 0f, droneFadeOut);
        }
    }

    float RandomDelay(Vector2 range)
    {
        return Random.Range(Mathf.Max(0f, Mathf.Min(range.x, range.y)),
            Mathf.Max(0f, Mathf.Max(range.x, range.y)));
    }

    IEnumerator FadeIn(AudioSource source, float targetVolume)
    {
        yield return Fade(source, targetVolume, fadeDuration);
    }

    IEnumerator Fade(AudioSource source, float targetVolume, float seconds)
    {
        float initialVolume = source.volume;
        float duration = Mathf.Max(0.01f, seconds);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            source.volume = Mathf.Lerp(initialVolume, targetVolume,
                Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration)));
            yield return null;
        }
        source.volume = targetVolume;
    }
}
