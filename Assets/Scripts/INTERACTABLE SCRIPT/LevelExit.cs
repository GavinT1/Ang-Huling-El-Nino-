using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [Header("Scene Transition")]
    public string nextSceneName = "Area2";
    public string nextAreaTitle = "AREA 2";
    public string nextAreaSubtitle = "Deeper Into the Wasteland";

    [Header("Visual Feedback (Optional)")]
    public SpriteRenderer exitSprite;
    public Color lockedColor = new Color(0.4f, 0.4f, 0.4f, 0.6f);
    public Color unlockedColor = new Color(0.4f, 1f, 0.95f, 1f);
    public GameObject unlockedVFX;

    private bool isUnlocked = false;
    private bool isTransitioning = false;

    public void SetUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (exitSprite != null)
            exitSprite.color = isUnlocked ? unlockedColor : lockedColor;

        if (unlockedVFX != null)
            unlockedVFX.SetActive(isUnlocked);

        if (isUnlocked)
        {
            Debug.Log("EXIT UNLOCKED! Ready for " + nextSceneName + ".");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isTransitioning || !other.CompareTag("Player")) return;

        if (isUnlocked)
        {
            if (Application.CanStreamedLevelBeLoaded(nextSceneName))
            {
                isTransitioning = true;

                if (SceneTransitionManager.Instance != null)
                {
                    SceneTransitionManager.Instance.TransitionToScene(nextSceneName, nextAreaTitle, nextAreaSubtitle);
                }
                else
                {
                    SceneManager.LoadScene(nextSceneName);
                }
            }
            else
            {
                Debug.LogWarning("Exit unlocked, but '" + nextSceneName + "' is not added to File > Build Profiles (Scenes in Build) yet!");
            }
        }
        else if (JarGoalManager.Instance != null)
        {
            int remaining = JarGoalManager.Instance.requiredJars - JarGoalManager.Instance.collectedJars;
            Debug.Log("Exit locked! Collect " + remaining + " more water jars.");
        }
    }
}