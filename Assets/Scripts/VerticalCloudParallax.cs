using UnityEngine;

public class VerticalCloudParallax : MonoBehaviour
{
    [Header("Camera Reference")]
    [Tooltip("Leave empty to automatically use Main Camera")]
    public Transform cameraTransform;

    [Header("Vertical & Horizontal Parallax (0 = locked to world, 1 = moves with camera)")]
    [Range(0f, 1f)]
    [Tooltip("0.7 to 0.9 works best for high distant clouds as you climb up")]
    public float verticalParallaxFactor = 0.8f;

    [Range(0f, 1f)]
    public float horizontalParallaxFactor = 0.85f;

    [Header("Gentle Wind Drift (Optional)")]
    [Tooltip("Slow horizontal breeze in units per second")]
    public float windSpeedX = 0.35f;

    [Header("Infinite Vertical & Horizontal Wrapping")]
    public bool wrapVertically = true;
    public float verticalWrapSpan = 16f;
    public bool wrapHorizontally = true;
    public float horizontalWrapSpan = 26f;

    private Vector3 lastCameraPos;

    private void Start()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (cameraTransform != null)
        {
            lastCameraPos = cameraTransform.position;
        }
    }

    private void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 camDelta = cameraTransform.position - lastCameraPos;

        // Move cloud layer by a fraction of camera movement + gentle wind
        float moveX = (camDelta.x * horizontalParallaxFactor) + (windSpeedX * Time.deltaTime);
        float moveY = camDelta.y * verticalParallaxFactor;

        transform.position += new Vector3(moveX, moveY, 0f);
        lastCameraPos = cameraTransform.position;

        // Keep clouds recycling around the camera as you climb higher
        if (wrapVertically && verticalWrapSpan > 0f)
        {
            float diffY = cameraTransform.position.y - transform.position.y;
            if (Mathf.Abs(diffY) > verticalWrapSpan * 0.5f)
            {
                float offsetY = Mathf.Sign(diffY) * verticalWrapSpan;
                transform.position += new Vector3(0f, offsetY, 0f);
            }
        }

        if (wrapHorizontally && horizontalWrapSpan > 0f)
        {
            float diffX = cameraTransform.position.x - transform.position.x;
            if (Mathf.Abs(diffX) > horizontalWrapSpan * 0.5f)
            {
                float offsetX = Mathf.Sign(diffX) * horizontalWrapSpan;
                transform.position += new Vector3(offsetX, 0f, 0f);
            }
        }
    }
}