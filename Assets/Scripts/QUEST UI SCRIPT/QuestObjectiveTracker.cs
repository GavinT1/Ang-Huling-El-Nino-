using UnityEngine;
using TMPro;

public class QuestObjectiveTracker : MonoBehaviour
{
    public static QuestObjectiveTracker Instance;

    public enum AreaMode
    {
        Area1,
        Area2,
        Area3
    }

    public enum QuestStage
    {
        ReadBoard,
        CollectJars,      // Area 1: Collect jars | Area 2: Climb to top exit | Area 3: Activate 2 levers
        GoToExit
    }

    [Header("Area Selection")]
    public AreaMode areaMode = AreaMode.Area1;

    public QuestStage currentStage { get; private set; } = QuestStage.ReadBoard;

    [Header("HUD Elements (Genshin Style)")]
    public TextMeshProUGUI objectiveTitleText;
    public TextMeshProUGUI objectiveSubText;

    [Header("World Targets for Distance Tracking")]
    public Transform playerTransform;
    public Transform noticeBoardTarget;
    public Transform exitTarget;

    [Header("Area 3 Lever Tracking")]
    public int requiredLevers = 2;
    private int activatedLevers = 0;

    [Header("Optional World Waypoint Marker")]
    public Transform waypointDiamond;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        SetStage(QuestStage.ReadBoard);
    }

    void Update()
    {
        UpdateSubText();
        UpdateWaypointMarker();
    }

    // Call this from your Notice Board when the player finishes reading it
    public void OnNoticeBoardRead()
    {
        if (currentStage != QuestStage.ReadBoard) return;

        if (areaMode == AreaMode.Area2)
        {
            // Area 2 skips jar collection and goes straight to climbing to the top exit
            SetStage(QuestStage.GoToExit);
        }
        else
        {
            // Area 1 -> CollectJars | Area 3 -> Activate 2 Levers
            SetStage(QuestStage.CollectJars);
        }
    }

    public void SetStage(QuestStage newStage)
    {
        currentStage = newStage;

        switch (currentStage)
        {
            case QuestStage.ReadBoard:
                if (objectiveTitleText != null)
                    objectiveTitleText.text = "Inspect the notice board";
                break;

            case QuestStage.CollectJars:
                if (areaMode == AreaMode.Area1)
                {
                    int current = JarGoalManager.Instance != null ? JarGoalManager.Instance.collectedJars : 0;
                    int req = JarGoalManager.Instance != null ? JarGoalManager.Instance.requiredJars : 10;
                    if (objectiveTitleText != null)
                        objectiveTitleText.text = "Collect water jars (" + current + "/" + req + ")";
                }
                else if (areaMode == AreaMode.Area2)
                {
                    if (objectiveTitleText != null)
                        objectiveTitleText.text = "Escape the rising water — climb to the top exit";
                }
                else if (areaMode == AreaMode.Area3)
                {
                    if (objectiveTitleText != null)
                        objectiveTitleText.text = "Switch on the levers to turn the monitors green (" + activatedLevers + "/" + requiredLevers + ")";
                }
                break;

            case QuestStage.GoToExit:
                if (objectiveTitleText != null)
                {
                    if (areaMode == AreaMode.Area1)
                        objectiveTitleText.text = "Proceed to the Area 2 exit";
                    else if (areaMode == AreaMode.Area2)
                        objectiveTitleText.text = "Climb to the top exit";
                    else
                        objectiveTitleText.text = "Proceed to the exit";
                }
                break;
        }

        UpdateSubText();
    }

    // Area 1: Called by JarGoalManager
    public void RefreshJarCount(int current, int required)
    {
        if (areaMode != AreaMode.Area1 || currentStage != QuestStage.CollectJars) return;

        if (objectiveTitleText != null)
            objectiveTitleText.text = "Collect water jars (" + current + "/" + required + ")";
    }

    // Area 3: Called automatically when a LeverInteractable is switched on
    public void RegisterLeverActivated()
    {
        if (areaMode != AreaMode.Area3) return;

        activatedLevers = Mathf.Clamp(activatedLevers + 1, 0, requiredLevers);

        if (currentStage == QuestStage.CollectJars && objectiveTitleText != null)
        {
            objectiveTitleText.text = "Switch on the levers to turn the monitors green (" + activatedLevers + "/" + requiredLevers + ")";
        }

        if (activatedLevers >= requiredLevers)
        {
            SetStage(QuestStage.GoToExit);
        }
    }

    private void UpdateSubText()
    {
        if (objectiveSubText == null || playerTransform == null) return;

        Transform activeTarget = GetActiveTarget();
        if (activeTarget != null)
        {
            float dist = Vector2.Distance(playerTransform.position, activeTarget.position);
            float heightDiff = activeTarget.position.y - playerTransform.position.y;

            string dirArrow = "";
            if (heightDiff > 2.5f) dirArrow = "▲ Up ";
            else if (heightDiff < -2.5f) dirArrow = "▼ Down ";

            objectiveSubText.text = dirArrow + Mathf.RoundToInt(dist) + "m";
        }
        else if (currentStage == QuestStage.CollectJars)
        {
            if (areaMode == AreaMode.Area1 && JarGoalManager.Instance != null)
            {
                int remaining = JarGoalManager.Instance.requiredJars - JarGoalManager.Instance.collectedJars;
                objectiveSubText.text = remaining + " jars remaining in Area 1";
            }
            else if (areaMode == AreaMode.Area3)
            {
                int remaining = Mathf.Max(0, requiredLevers - activatedLevers);
                objectiveSubText.text = remaining + (remaining == 1 ? " lever remaining" : " levers remaining");
            }
        }
    }

    private Transform GetActiveTarget()
    {
        if (currentStage == QuestStage.ReadBoard) return noticeBoardTarget;
        if (currentStage == QuestStage.GoToExit) return exitTarget;
        return null; // Scattered targets during CollectJars / Lever hunt
    }

    private void UpdateWaypointMarker()
    {
        if (waypointDiamond == null) return;

        Transform target = GetActiveTarget();
        if (target != null)
        {
            waypointDiamond.gameObject.SetActive(true);
            float bob = Mathf.Sin(Time.time * 3f) * 0.1f;
            waypointDiamond.position = target.position + new Vector3(0f, 1.4f + bob, 0f);
        }
        else
        {
            waypointDiamond.gameObject.SetActive(false);
        }
    }
}