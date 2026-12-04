using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class ConsoleSceneInteractable : MonoBehaviour
{
    [Header("Destination Scene")]
    [Tooltip("Exact scene name in Build Settings / Build Profiles (e.g., Area4)")]
    public string nextSceneName = "Area4";

    [Header("Interaction Settings")]
    public KeyCode interactKey = KeyCode.E;
    [Tooltip("If true, player can only use this console after all levers are switched on")]
    public bool requireAllLeversActivated = true;
    [Tooltip("Drag your 2 LeverInteractable objects here so the console checks them directly")]
    public LeverInteractable[] requiredLevers;

    [Header("Floating Prompt (Same as Checkpoint / Notice Board)")]
    public GameObject interactPrompt;
    public InspectPrompt inspectPromptAnim;
    public TMP_Text promptText;
    public string readyMessage = "Press E to access terminal";
    public string lockedMessage = "Turn on both levers first";

    [Header("Audio (Optional)")]
    public AudioSource audioSource;
    public AudioClip activateClip;

    private bool isPlayerInRange = false;
    private bool hasTriggered = false;
    private GameObject playerObject;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void Start()
    {
        if (interactPrompt != null && inspectPromptAnim == null)
        {
            inspectPromptAnim = interactPrompt.GetComponentInChildren<InspectPrompt>(true);
        }

        if (inspectPromptAnim != null)
        {
            interactPrompt.SetActive(true);
            inspectPromptAnim.HidePrompt();
        }
        else if (interactPrompt != null)
        {
            interactPrompt.SetActive(false);
        }
    }

    private void Update()
    {
        if (!isPlayerInRange || hasTriggered) return;

        UpdatePromptText();

        if (Input.GetKeyDown(interactKey))
        {
            if (CanInteract())
            {
                Debug.Log("Console activated! Loading scene: " + nextSceneName);
                ActivateConsoleAndLoadScene();
            }
            else
            {
                Debug.Log("Console locked: activate all levers first.");
            }
        }
    }

    private bool CanInteract()
    {
        if (!requireAllLeversActivated) return true;

        if (requiredLevers != null && requiredLevers.Length > 0)
        {
            foreach (LeverInteractable lever in requiredLevers)
            {
                if (lever != null && !lever.isActivated)
                    return false;
            }
            return true;
        }

        if (QuestObjectiveTracker.Instance != null)
        {
            return QuestObjectiveTracker.Instance.currentStage == QuestObjectiveTracker.QuestStage.GoToExit;
        }

        return true;
    }

    private void UpdatePromptText()
    {
        if (promptText == null) return;
        promptText.text = CanInteract() ? readyMessage : lockedMessage;
    }

    private void ActivateConsoleAndLoadScene()
    {
        hasTriggered = true;

        if (inspectPromptAnim != null) inspectPromptAnim.HidePrompt();
        else if (interactPrompt != null) interactPrompt.SetActive(false);

        if (audioSource != null && activateClip != null)
        {
            audioSource.PlayOneShot(activateClip);
        }

        if (playerObject != null)
        {
            Rigidbody2D rb = playerObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }

            foreach (MonoBehaviour script in playerObject.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (script != null) script.enabled = false;
            }
        }

        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.TransitionToScene(nextSceneName);
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered || !other.CompareTag("Player")) return;

        isPlayerInRange = true;
        playerObject = other.gameObject;
        UpdatePromptText();

        if (inspectPromptAnim != null) inspectPromptAnim.ShowPrompt();
        else if (interactPrompt != null) interactPrompt.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInRange = false;

        if (inspectPromptAnim != null) inspectPromptAnim.HidePrompt();
        else if (interactPrompt != null) interactPrompt.SetActive(false);
    }
}