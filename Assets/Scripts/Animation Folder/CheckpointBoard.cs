using System.Collections;
using UnityEngine;
using TMPro;

public class CheckpointBoard : MonoBehaviour
{
    [Header("Checkpoint Text UI")]
    public GameObject checkpointBanner;   // Drag your UI panel/text object here
    public TMP_Text checkpointText;       // Optional: Drag TMP_Text if you want custom text per board
    [TextArea(1, 3)]
    public string message = "Checkpoint Reached";

    [Header("Display Timing")]
    public float fadeDuration = 0.25f;
    public float showDuration = 2.0f;
    public bool triggerOnce = true;

    [Header("Optional Audio")]
    public AudioSource audioSource;
    public AudioClip checkpointSound;

    // Stores the latest activated checkpoint position in the scene
    public static Vector3 LastCheckpointPosition { get; private set; }
    public static bool HasCheckpoint { get; private set; }

    private bool activated = false;
    private CanvasGroup bannerCanvasGroup;
    private Coroutine displayCoroutine;

    void Start()
    {
        if (checkpointBanner != null)
        {
            bannerCanvasGroup = checkpointBanner.GetComponent<CanvasGroup>();
            if (bannerCanvasGroup == null)
            {
                bannerCanvasGroup = checkpointBanner.AddComponent<CanvasGroup>();
            }
            bannerCanvasGroup.alpha = 0f;
            checkpointBanner.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggerOnce && activated) return;

        // Detects PLAYER by name or "Player" tag
        if (other.CompareTag("Player") || other.transform.root.name == "PLAYER")
        {
            activated = true;
            LastCheckpointPosition = transform.position;
            HasCheckpoint = true;

            if (audioSource != null && checkpointSound != null)
            {
                audioSource.PlayOneShot(checkpointSound);
            }

            if (checkpointText != null && !string.IsNullOrEmpty(message))
            {
                checkpointText.text = message;
            }

            if (checkpointBanner != null)
            {
                if (displayCoroutine != null) StopCoroutine(displayCoroutine);
                displayCoroutine = StartCoroutine(ShowBannerRoutine());
            }
        }
    }

    private IEnumerator ShowBannerRoutine()
    {
        checkpointBanner.SetActive(true);

        // Fade in
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            bannerCanvasGroup.alpha = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }
        bannerCanvasGroup.alpha = 1f;

        // Stay visible
        yield return new WaitForSeconds(showDuration);

        // Fade out
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            bannerCanvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }
        bannerCanvasGroup.alpha = 0f;
        checkpointBanner.SetActive(false);
        displayCoroutine = null;
    }
}