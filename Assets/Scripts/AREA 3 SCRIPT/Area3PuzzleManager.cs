using UnityEngine;
using UnityEngine.Events;

public class Area3PuzzleManager : MonoBehaviour
{
    public int totalLeversRequired = 3;
    public UnityEvent onAllMonitorsGreen;

    private int activatedCount = 0;
    private bool isCompleted = false;

    public void NotifyLeverActivated()
    {
        if (isCompleted) return;

        activatedCount++;
        if (activatedCount >= totalLeversRequired)
        {
            isCompleted = true;
            onAllMonitorsGreen?.Invoke();
        }
    }
}