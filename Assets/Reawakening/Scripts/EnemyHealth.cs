using UnityEngine;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    [Header("Loot")]
    public GameObject gunPickup;
    [Header("Death Events")]
    public UnityEvent onDeath;

    [Header("Impact Audio")]
    public AudioClip[] impactSounds;
    public UnityEngine.Audio.AudioMixerGroup impactMixerGroup;
    public Vector2 pitchRange = new Vector2(0.9f, 1.1f);
    public Vector2 volumeRange = new Vector2(0.65f, 0.8f);

    [Header("Death Audio")]
    public AudioClip deathSound;
    [Range(0f, 1f)] public float deathVolume = 0.7f;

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

        currentHealth -= damage;

        Debug.Log(gameObject.name + 
            " Health: " + currentHealth);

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
        source.spatialBlend = 1f;
        source.dopplerLevel = 0f;
        source.minDistance = 2f;
        source.maxDistance = 20f;
        source.outputAudioMixerGroup = impactMixerGroup;
        source.pitch = Mathf.Max(0.01f, Random.Range(pitchRange.x, pitchRange.y));
        source.volume = Mathf.Clamp01(Random.Range(volumeRange.x, volumeRange.y));
        source.Play();
        Destroy(emitter, clip.length / source.pitch + 0.1f);
    }

    void PlayDeathSound()
    {
        if (deathSound == null)
            return;

        GameObject emitter = new GameObject("EnemyDeathAudio");
        emitter.transform.position = transform.position;
        AudioSource source = emitter.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.clip = deathSound;
        source.loop = false;
        source.spatialBlend = 1f;
        source.dopplerLevel = 0f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 2f;
        source.maxDistance = 20f;
        source.outputAudioMixerGroup = impactMixerGroup;
        source.volume = deathVolume;
        source.Play();
        Destroy(emitter, deathSound.length + 0.1f);
    }

    void Die()
    {
        isDead = true;
        PlayDeathSound();

        Debug.Log(gameObject.name + ": Defeated");

        if (gunPickup != null)
        {
            gunPickup.transform.position =
                transform.position + Vector3.down * 0.7f;

            gunPickup.SetActive(true);
        }

        onDeath?.Invoke();

        gameObject.SetActive(false);
    }
}