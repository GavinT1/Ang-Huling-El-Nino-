using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsPanelUI : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject settingsPanel;
    public GameObject pausePanel; // Optional: assign Pause Panel if opened from Pause menu

    [Header("Quick Theme Styling (Optional)")]
    public bool applyWastelandThemeOnStart = true;
    public Color labelColor = new Color(0.96f, 0.90f, 0.78f, 1f);     // Warm parchment cream
    public Color sliderFillColor = new Color(0.85f, 0.54f, 0.24f, 1f); // Amber/ochre
    public Color sliderBgColor = new Color(0.16f, 0.12f, 0.09f, 1f);   // Dark earth brown
    public Color handleColor = new Color(0.96f, 0.90f, 0.78f, 1f);     // Cream handle

    private void Start()
    {
        if (settingsPanel == null) settingsPanel = gameObject;

        if (applyWastelandThemeOnStart)
        {
            ApplyThemeColors();
        }
    }

    private void Update()
    {
        if (settingsPanel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseSettings();
        }
    }

    public void OpenSettings()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    [ContextMenu("Apply Wasteland Theme Now")]
    public void ApplyThemeColors()
    {
        foreach (TMP_Text txt in settingsPanel.GetComponentsInChildren<TMP_Text>(true))
        {
            txt.color = labelColor;
        }

        foreach (Slider slider in settingsPanel.GetComponentsInChildren<Slider>(true))
        {
            Image bg = slider.GetComponentInChildren<Image>();
            if (bg != null) bg.color = sliderBgColor;

            if (slider.fillRect != null)
            {
                Image fillImg = slider.fillRect.GetComponent<Image>();
                if (fillImg != null) fillImg.color = sliderFillColor;
            }

            if (slider.handleRect != null)
            {
                Image handleImg = slider.handleRect.GetComponent<Image>();
                if (handleImg != null) handleImg.color = handleColor;
            }
        }
    }
}