using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using Unity.Cinemachine; // Use 'using Cinemachine;' if using Cinemachine 2
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class Area3CutsceneController : MonoBehaviour
{
    [System.Serializable]
    public struct DialogueLine
    {
        public string speaker;
        [TextArea(2, 4)] public string text;
    }

    [Header("1. Intro Cutscene (Before Dialogue)")]
    public PlayableDirector timelineDirector;
    public CinemachineCamera npcCutsceneCam;   // Follows NPC during Intro Timeline (Priority 5 at rest)

    [Header("2. Dialogue Phase")]
    public CinemachineCamera dialogueCam;      // Fixed camera during dialogue (Priority 5 at rest)
    public GameObject dialoguePanel;
    public TMP_Text speakerText;
    public TMP_Text bodyText;
    public List<DialogueLine> dialogueLines = new List<DialogueLine>();

    [Header("3. Post-Dialogue Cutscene (They Run Away)")]
    [Tooltip("Drag your second Timeline (the running cutscene) here")]
    public PlayableDirector postDialogueTimeline;
    [Tooltip("Optional: Camera that follows them running (leave empty if the Timeline has its own Cinemachine Track)")]
    public CinemachineCamera runningCutsceneCam;

    [Header("4. Gameplay Camera & Player")]
    public CinemachineCamera playerCam;        // Priority 10 during normal gameplay
    public GameObject playerObject;
    public string speedAnimParam = "Speed";

    [Header("Typewriter Settings")]
    public float charactersPerSecond = 45f;
    public AudioSource typingAudioSource;
    public AudioClip typingSoundClip;
    [Range(0f, 1f)] public float typingVolume = 0.6f;
    [Min(1)] public int playEveryNCharacters = 2;
    public Vector2 pitchRange = new Vector2(0.95f, 1.05f);

    private bool hasTriggered = false;
    private bool isDialoguePlaying = false;
    private bool isTyping = false;
    private Queue<DialogueLine> lineQueue = new Queue<DialogueLine>();
    private Coroutine typingCoroutine;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void Start()
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        if (typingAudioSource == null && typingSoundClip != null)
        {
            typingAudioSource = gameObject.AddComponent<AudioSource>();
            typingAudioSource.playOnAwake = false;
        }

        if (timelineDirector != null)
        {
            timelineDirector.playOnAwake = false;
            timelineDirector.stopped += OnIntroTimelineFinished;
        }

        if (postDialogueTimeline != null)
        {
            postDialogueTimeline.playOnAwake = false;
            postDialogueTimeline.stopped += OnPostDialogueTimelineFinished;
        }
    }

    private void OnDestroy()
    {
        if (timelineDirector != null)
        {
            timelineDirector.stopped -= OnIntroTimelineFinished;
        }
        if (postDialogueTimeline != null)
        {
            postDialogueTimeline.stopped -= OnPostDialogueTimelineFinished;
        }
    }

    private void Update()
    {
        if (isDialoguePlaying && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)))
        {
            if (isTyping)
            {
                CompleteCurrentLine();
            }
            else
            {
                AdvanceDialogue();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered || !other.CompareTag("Player")) return;

        if (playerObject == null) playerObject = other.gameObject;
        StartCutscene();
    }

    public void StartCutscene()
    {
        hasTriggered = true;

        // 1. Freeze player completely (scripts + Rigidbody2D physics)
        SetPlayerControl(false);

        // 2. Switch camera to follow the NPC
        SetCameraPriorities(npc: 20, dialogue: 5, running: 5, player: 10);

        // 3. Play Intro Timeline
        if (timelineDirector != null)
        {
            timelineDirector.time = 0;
            timelineDirector.Play();
        }
        else
        {
            StartDialogue();
        }
    }

    public void EnterDialoguePhase()
    {
        if (timelineDirector != null && timelineDirector.state == PlayState.Playing)
        {
            timelineDirector.Pause();
        }
        StartDialogue();
    }

    private void OnIntroTimelineFinished(PlayableDirector director)
    {
        if (!isDialoguePlaying)
        {
            StartDialogue();
        }
    }

    private void StartDialogue()
    {
        // Lock onto the fixed Dialogue Camera
        SetCameraPriorities(npc: 5, dialogue: 20, running: 5, player: 10);

        if (dialogueLines == null || dialogueLines.Count == 0)
        {
            StartPostDialogueCutscene();
            return;
        }

        lineQueue.Clear();
        foreach (var line in dialogueLines)
        {
            lineQueue.Enqueue(line);
        }

        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        isDialoguePlaying = true;
        AdvanceDialogue();
    }

    public void AdvanceDialogue()
    {
        if (lineQueue.Count > 0)
        {
            DialogueLine next = lineQueue.Dequeue();
            if (speakerText != null) speakerText.text = next.speaker;

            StopTyping();
            typingCoroutine = StartCoroutine(TypeLineRoutine(next.text));
        }
        else
        {
            StopTyping();
            isDialoguePlaying = false;
            if (dialoguePanel != null) dialoguePanel.SetActive(false);

            // Dialogue ended -> immediately play the running cutscene while keeping player locked
            StartPostDialogueCutscene();
        }
    }

    private void StartPostDialogueCutscene()
    {
        if (timelineDirector != null)
        {
            timelineDirector.Stop();
        }

        if (postDialogueTimeline != null)
        {
            // Keep player locked while they run in the second Timeline
            SetPlayerControl(false);
            SetCameraPriorities(npc: 5, dialogue: 5, running: 20, player: 10);

            postDialogueTimeline.time = 0;
            postDialogueTimeline.Play();
        }
        else
        {
            EndCutsceneAndDialogue();
        }
    }

    private void OnPostDialogueTimelineFinished(PlayableDirector director)
    {
        EndCutsceneAndDialogue();
    }

    public void EndCutsceneAndDialogue()
    {
        // Return camera priority to the Player
        SetCameraPriorities(npc: 5, dialogue: 5, running: 5, player: 10);

        if (timelineDirector != null) timelineDirector.Stop();
        if (postDialogueTimeline != null) postDialogueTimeline.Stop();

        // Restore player movement & physics
        SetPlayerControl(true);
    }

    private void SetCameraPriorities(int npc, int dialogue, int running, int player)
    {
        if (npcCutsceneCam != null) npcCutsceneCam.Priority = npc;
        if (dialogueCam != null) dialogueCam.Priority = dialogue;
        if (runningCutsceneCam != null) runningCutsceneCam.Priority = running;
        if (playerCam != null) playerCam.Priority = player;
    }

    private void SetPlayerControl(bool canMove)
    {
        if (playerObject == null) return;

        Rigidbody2D rb = playerObject.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            if (!canMove) rb.linearVelocity = Vector2.zero;
            rb.simulated = canMove;
        }

        Animator anim = playerObject.GetComponent<Animator>();
        if (anim != null && !canMove && !string.IsNullOrEmpty(speedAnimParam))
        {
            anim.SetFloat(speedAnimParam, 0f);
        }

        foreach (MonoBehaviour script in playerObject.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (script != null) script.enabled = canMove;
        }
    }

    private IEnumerator TypeLineRoutine(string line)
    {
        isTyping = true;
        bodyText.text = line;
        bodyText.ForceMeshUpdate();

        int totalCharacters = bodyText.textInfo.characterCount;
        bodyText.maxVisibleCharacters = 0;

        float visibleCount = 0f;
        int lastSoundCharIndex = -playEveryNCharacters;
        float speed = Mathf.Max(1f, charactersPerSecond);

        while (visibleCount < totalCharacters)
        {
            visibleCount += Time.unscaledDeltaTime * speed;
            int currentVisible = Mathf.Min(totalCharacters, Mathf.FloorToInt(visibleCount));
            bodyText.maxVisibleCharacters = currentVisible;

            if (currentVisible > 0 && currentVisible - lastSoundCharIndex >= playEveryNCharacters)
            {
                char currentChar = bodyText.textInfo.characterInfo[currentVisible - 1].character;
                if (!char.IsWhiteSpace(currentChar))
                {
                    PlayTypingBlip();
                    lastSoundCharIndex = currentVisible;
                }
            }

            yield return null;
        }

        bodyText.maxVisibleCharacters = totalCharacters;
        isTyping = false;
        typingCoroutine = null;
    }

    private void PlayTypingBlip()
    {
        if (typingAudioSource == null || typingSoundClip == null) return;
        typingAudioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        typingAudioSource.PlayOneShot(typingSoundClip, typingVolume);
    }

    private void CompleteCurrentLine()
    {
        StopTyping();
        if (bodyText != null)
        {
            bodyText.ForceMeshUpdate();
            bodyText.maxVisibleCharacters = bodyText.textInfo.characterCount;
        }
    }

    private void StopTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }
        isTyping = false;
    }
}