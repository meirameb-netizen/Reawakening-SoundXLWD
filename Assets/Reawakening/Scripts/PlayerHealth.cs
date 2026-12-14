using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;

    [Header("Impact Audio")]
    public AudioClip[] impactSounds;
    public UnityEngine.Audio.AudioMixerGroup impactMixerGroup;
    public Vector2 pitchRange = new Vector2(0.95f, 1.05f);
    public Vector2 volumeRange = new Vector2(0.75f, 0.9f);

    private float currentHealth;
    private bool isDead;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        currentHealth = Mathf.Max(0f,
            currentHealth - damage);

        Debug.Log("Player Health: " + currentHealth);

        if (damage > 0f)
            PlayImpact();

        if (currentHealth <= 0)
            Die();
    }

    void PlayImpact()
    {
        if (impactSounds == null || impactSounds.Length == 0)
            return;

        AudioClip clip = impactSounds[Random.Range(0, impactSounds.Length)];
        if (clip == null)
            return;

        GameObject emitter = new GameObject("ImpactAudio");
        emitter.transform.position = transform.position;
        AudioSource source = emitter.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.clip = clip;
        source.loop = false;
        source.spatialBlend = 0f;
        source.dopplerLevel = 0f;
        source.minDistance = 2f;
        source.maxDistance = 20f;
        source.outputAudioMixerGroup = impactMixerGroup;
        source.pitch = Mathf.Max(0.01f, Random.Range(pitchRange.x, pitchRange.y));
        source.volume = Mathf.Clamp01(Random.Range(volumeRange.x, volumeRange.y));
        source.Play();
        Destroy(emitter, clip.length / source.pitch + 0.1f);
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Player defeated");

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }
}