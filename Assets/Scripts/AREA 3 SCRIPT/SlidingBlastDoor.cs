using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SlidingBlastDoor : MonoBehaviour
{
    [Header("Sliding Settings")]
    [Tooltip("How many units upward the door slides (match your door's tile height, e.g. 2 or 3)")]
    public float slideDistance = 2f;
    
    [Tooltip("How fast the door slides open")]
    public float slideSpeed = 3f;

    [Tooltip("Disable collider immediately when triggered, or wait until fully open")]
    public bool disableColliderOnStart = true;

    private Collider2D doorCollider;
    private Vector3 closedPos;
    private Vector3 openPos;
    private bool isOpen = false;

    private void Awake()
    {
        doorCollider = GetComponent<Collider2D>();
        closedPos = transform.localPosition;
        openPos = closedPos + new Vector3(0f, slideDistance, 0f);
    }

    public void OpenDoor()
    {
        if (isOpen) return;
        isOpen = true;

        if (disableColliderOnStart && doorCollider != null)
        {
            doorCollider.enabled = false;
        }

        StartCoroutine(SlideRoutine());
    }

    private IEnumerator SlideRoutine()
    {
        float progress = 0f;

        while (progress < 1f)
        {
            progress += Time.deltaTime * slideSpeed;
            // SmoothStep makes it start and stop smoothly like a heavy mechanical door
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(progress));

            transform.localPosition = Vector3.Lerp(closedPos, openPos, t);
            yield return null;
        }

        transform.localPosition = openPos;

        if (!disableColliderOnStart && doorCollider != null)
        {
            doorCollider.enabled = false;
        }
    }
}