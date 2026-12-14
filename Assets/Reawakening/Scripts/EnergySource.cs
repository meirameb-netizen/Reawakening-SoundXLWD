using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class EnergySource : MonoBehaviour
{
    [Header("Interaction")]
    public Transform player;
    public TMP_Text interactionPrompt;
    public float interactionDistance = 3f;

    [Header("Activation Events")]
    public UnityEvent onActivationStarted;
    public UnityEvent onActivated;

    [Header("Startup Settings")]
    public bool useAudioDuration = true;

    [Min(0f)]
    public float startupDuration = 5f;

    [Header("Visuals")]
    public Light sourceLight;
    public Renderer coreRenderer;
    public Color inactiveColor = new Color(1f, 0.25f, 0f);
    public Color activeColor = Color.cyan;
    public float inactiveIntensity = 1.5f;
    public float activeIntensity = 5f;

    [Header("Audio Sources")]
    public AudioSource staticAudioSource;
    public AudioSource effectAudioSource;

    [Header("Interaction Audio")]
    public AudioSource interactionAudioSource;
    public AudioClip buttonSound;
    [Range(0f, 1f)] public float buttonVolume = 0.8f;

    [Header("Audio Clips")]
    public AudioClip staticSound;
    public AudioClip powerUpSound;
    public AudioClip activeHumSound;

    [Header("Audio Settings")]
    [Range(0f, 1f)]
    public float staticVolume = 0.25f;

    [Range(0f, 1f)]
    public float powerUpVolume = 0.8f;

    [Range(0f, 1f)]
    public float humVolume = 0.35f;

    public float humFadeDuration = 5f;

    private bool activated = false;
    private bool activating = false;
    private Material coreMaterial;

    void Start()
    {
        // Automatically find player
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        // Automatically find UI prompt
        if (interactionPrompt == null)
        {
            GameObject promptObject =
                GameObject.Find("InteractionPrompt");

            if (promptObject != null)
                interactionPrompt =
                    promptObject.GetComponent<TMP_Text>();
        }

        // Initialize visuals
        if (coreRenderer != null)
            coreMaterial = coreRenderer.material;

        SetColor(inactiveColor, inactiveIntensity);

        if (interactionPrompt != null)
            interactionPrompt.gameObject.SetActive(false);

        // Start electrical static
        if (staticAudioSource != null && staticSound != null)
        {
            staticAudioSource.clip = staticSound;
            staticAudioSource.loop = true;
            staticAudioSource.volume = staticVolume;
            staticAudioSource.Play();
        }
    }

    void Update()
    {
        if (activated || activating || player == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        bool canInteract = distance <= interactionDistance;

        if (interactionPrompt != null)
            interactionPrompt.gameObject.SetActive(canInteract);

        if (canInteract && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(ActivateGenerator());
        }
    }

    IEnumerator ActivateGenerator()
    {
        activating = true;

        if (interactionAudioSource != null && buttonSound != null)
        {
            interactionAudioSource.PlayOneShot(buttonSound, buttonVolume);
        }

        onActivationStarted?.Invoke();

        if (interactionPrompt != null)
            interactionPrompt.gameObject.SetActive(false);

        // PHASE 1: Stop inactive static
        if (staticAudioSource != null)
        {
            staticAudioSource.Stop();
        }

        // PHASE 2: Determine startup duration
        float duration = Mathf.Max(0f, startupDuration);

        if (effectAudioSource != null && powerUpSound != null)
        {
            effectAudioSource.loop = false;
            effectAudioSource.volume = powerUpVolume;
            effectAudioSource.clip = powerUpSound;
            effectAudioSource.Play();

            if (useAudioDuration)
                duration = powerUpSound.length;
        }

        // Wait until startup is complete
        yield return new WaitForSeconds(duration);

        if (effectAudioSource != null)
            effectAudioSource.Stop();

        // Change the generator's appearance
        SetColor(activeColor, activeIntensity);

        activated = true;
        activating = false;

        Debug.Log($"{gameObject.name}: Activation complete");
        Debug.Log($"Connected events: {onActivated?.GetPersistentEventCount()}");

        onActivated?.Invoke();

        // PHASE 3: Play hum and fade it out
        if (effectAudioSource != null && activeHumSound != null)
        {
            effectAudioSource.clip = activeHumSound;
            effectAudioSource.loop = true;
            effectAudioSource.volume = humVolume;
            effectAudioSource.Play();

            yield return StartCoroutine(FadeOutHum());
        }
    }

    IEnumerator FadeOutHum()
    {
        float elapsed = 0f;
        float startingVolume = humVolume;
        float duration = Mathf.Max(0.01f, humFadeDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            effectAudioSource.volume = Mathf.Lerp(
                startingVolume,
                0f,
                progress
            );

            yield return null;
        }

        effectAudioSource.volume = 0f;
        effectAudioSource.Stop();
    }

    void SetColor(Color color, float intensity)
    {
        if (sourceLight != null)
        {
            sourceLight.color = color;
            sourceLight.intensity = intensity;
        }

        if (coreMaterial != null)
        {
            coreMaterial.SetColor("_BaseColor", color);
            coreMaterial.EnableKeyword("_EMISSION");
            coreMaterial.SetColor(
                "_EmissionColor",
                color * 3f
            );
        }
    }
}