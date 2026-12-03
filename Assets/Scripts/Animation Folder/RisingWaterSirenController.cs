using System.Collections;
using UnityEngine;

public class RisingWaterSirenController : MonoBehaviour
{
    public static RisingWaterSirenController Instance { get; private set; }

    [Header("Siren Audio")]
    public AudioSource sirenAudioSource;
    public AudioClip sirenClip;
    [Range(0f, 1f)] public float maxVolume = 0.85f;
    public float fadeInDuration = 0.5f;
    public float fadeOutDuration = 1.0f;

    [Header("Trigger Option (Optional)")]
    [Tooltip("Check this if this script is directly on the rising water Collider2D trigger")]
    public bool triggerOnPlayerEnter = true;

    private Coroutine fadeCoroutine;
    private bool isSirenActive = false;

    private void Awake()
    {
        Instance = this;

        if (sirenAudioSource == null)
        {
            sirenAudioSource = GetComponent<AudioSource>();
            if (sirenAudioSource == null)
            {
                sirenAudioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        sirenAudioSource.playOnAwake = false;
        sirenAudioSource.loop = true;
        sirenAudioSource.spatialBlend = 0f; // 2D so you still hear it clearly as you climb higher
        if (sirenClip != null) sirenAudioSource.clip = sirenClip;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!triggerOnPlayerEnter || !other.CompareTag("Player")) return;
        StartSiren();
    }

    // Call this from your Rising Water script or Trigger
    public void StartSiren()
    {
        if (isSirenActive || sirenAudioSource == null || sirenAudioSource.clip == null) return;

        isSirenActive = true;
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeSirenRoutine(maxVolume, fadeInDuration, stopAtEnd: false));
    }

    // Call this when entering the next area or when the Cutscene starts
    public void StopSiren()
    {
        if (!isSirenActive || sirenAudioSource == null) return;

        isSirenActive = false;
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeSirenRoutine(0f, fadeOutDuration, stopAtEnd: true));
    }

    private IEnumerator FadeSirenRoutine(float targetVolume, float duration, bool stopAtEnd)
    {
        if (!stopAtEnd && !sirenAudioSource.isPlaying)
        {
            sirenAudioSource.volume = 0f;
            sirenAudioSource.Play();
        }

        float startVolume = sirenAudioSource.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;
            sirenAudioSource.volume = Mathf.Lerp(startVolume, targetVolume, t);
            yield return null;
        }

        sirenAudioSource.volume = targetVolume;

        if (stopAtEnd)
        {
            sirenAudioSource.Stop();
        }

        fadeCoroutine = null;
    }
}