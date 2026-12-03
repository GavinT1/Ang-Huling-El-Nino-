using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class RedLaserDoor : MonoBehaviour
{
    [Header("Door Open Settings")]
    [Tooltip("How fast the red wall retracts upward when opened")]
    public float openSpeed = 6f;
    public bool disableObjectWhenOpened = true;

    private Collider2D doorCollider;
    private bool isOpen = false;

    private void Awake()
    {
        doorCollider = GetComponent<Collider2D>();
    }

    public void OpenDoor()
    {
        if (isOpen) return;
        isOpen = true;

        // Immediately let the player pass through
        if (doorCollider != null) doorCollider.enabled = false;

        StartCoroutine(RetractRoutine());
    }

    private IEnumerator RetractRoutine()
    {
        Vector3 startScale = transform.localScale;
        Vector3 startPos = transform.position;
        float progress = 0f;

        while (progress < 1f)
        {
            progress += Time.deltaTime * openSpeed;
            float t = Mathf.Clamp01(progress);

            // Shrink vertically upward like a retracting laser gate
            float newYScale = Mathf.Lerp(startScale.y, 0f, t);
            transform.localScale = new Vector3(startScale.x, newYScale, startScale.z);

            yield return null;
        }

        if (disableObjectWhenOpened)
        {
            gameObject.SetActive(false);
        }
    }
}