using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class LeverInteractable : MonoBehaviour
{
    [Header("components")]
    public SpriteRenderer spriteRenderer;

    [Header("sprites")]
    public Sprite leverOnSprite;
    public Sprite leverOffSprite;

    [Header("settings")]
    public bool isActivated = false;
    public KeyCode ineractKey = KeyCode.E;
    [Tooltip("If true, lever stays on once pulled so the monitor stays green")]
    public bool stayActivatedOncePulled = true;

    [Header("Top Control Room Monitor")]
    [Tooltip("Drag the corresponding black screen SpriteRenderer from the top room here")]
    public SpriteRenderer targetMonitorRenderer;
    [Tooltip("Optional: Assign a green screen sprite, or leave empty to tint green")]
    public Sprite greenMonitorSprite;
    public Color activeScreenColor = new Color(0.15f, 0.95f, 0.35f, 1f);
    public Color inactiveScreenColor = new Color(0.1f, 0.1f, 0.1f, 1f);

    [Header("Optional Puzzle Manager & Events")]
    public Area3PuzzleManager puzzleManager;
    public UnityEvent onLeverActivated;

    private bool isPlayerInRange = false;
    private Vector3 originalScale;

    private void Start()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        originalScale = transform.localScale;
        UpdateSprite();
        UpdateMonitor();
    }

    private void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(ineractKey))
        {
            ToggleLever();
        }
    }

    public void ToggleLever()
    {
        if (stayActivatedOncePulled && isActivated) return;

        isActivated = !isActivated;
        UpdateSprite();
        UpdateMonitor();

        StopAllCoroutines();
        StartCoroutine(PunchScaleEffect());

        if (isActivated)
        {
            Debug.Log("Lever activated!");
            if (puzzleManager != null) puzzleManager.NotifyLeverActivated();
            if (QuestObjectiveTracker.Instance != null) QuestObjectiveTracker.Instance.RegisterLeverActivated();
            onLeverActivated?.Invoke();
        }
        else
        {
            Debug.Log("Lever deactivated!");
        }
    }

    private void UpdateSprite()
    {
        if (spriteRenderer == null) return;
        spriteRenderer.flipX = isActivated;
    }

    private void UpdateMonitor()
    {
        if (targetMonitorRenderer == null) return;

        if (isActivated)
        {
            if (greenMonitorSprite != null)
            {
                targetMonitorRenderer.sprite = greenMonitorSprite;
                targetMonitorRenderer.color = Color.white;
            }
            else
            {
                targetMonitorRenderer.color = activeScreenColor;
            }
        }
        else
        {
            targetMonitorRenderer.color = inactiveScreenColor;
        }
    }

    private IEnumerator PunchScaleEffect()
    {
        Vector3 squishedScale = new Vector3(originalScale.x * 1.15f, originalScale.y * 0.85f, originalScale.z);
        transform.localScale = squishedScale;
        float elapsedTime = 0f;
        float duration = 0.1f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            transform.localScale = Vector3.Lerp(squishedScale, originalScale, elapsedTime / duration);
            yield return null;
        }

        transform.localScale = originalScale;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
            Debug.Log("Player in range of lever.");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            Debug.Log("Player left range of lever.");
        }
    }
}