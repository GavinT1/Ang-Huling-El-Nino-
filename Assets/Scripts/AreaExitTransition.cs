using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class AreaExitTransition : MonoBehaviour
{
    [Header("Destination Scene")]
    [Tooltip("Exact scene name in Build Settings (e.g., Area3)")]
    public string nextSceneName = "Area3";

    [Header("Player & Audio Cleanup")]
    [Tooltip("Freeze player movement once they reach the exit so they don't fall back down during fade-out")]
    public bool freezePlayerOnExit = true;
    [Tooltip("Stop the rising water siren when entering the exit")]
    public bool stopRisingWaterSiren = true;

    private bool hasTriggered = false;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered || !other.CompareTag("Player")) return;
        hasTriggered = true;

        // 1. Stop the rising water siren
        if (stopRisingWaterSiren && RisingWaterSirenController.Instance != null)
        {
            RisingWaterSirenController.Instance.StopSiren();
        }

        // 2. Freeze player in place so they don't fall back into the water during screen fade
        if (freezePlayerOnExit)
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }

            foreach (MonoBehaviour script in other.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (script != null) script.enabled = false;
            }
        }

        // 3. Transition cleanly to the next scene
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(nextSceneName);
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}