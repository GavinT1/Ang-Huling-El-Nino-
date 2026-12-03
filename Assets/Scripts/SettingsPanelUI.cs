using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsPanelUI : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject settingsPanel;
    public GameObject pausePanel;

    [Header("Quick Theme Styling (Optional)")]
    public bool applyWastelandThemeOnStart = true;
    public Color labelColor = new Color(0.96f, 0.90f, 0.78f, 1f);
    public Color sliderFillColor = new Color(0.85f, 0.54f, 0.24f, 1f);
    public Color sliderBgColor = new Color(0.16f, 0.12f, 0.09f, 1f);
    public Color handleColor = new Color(0.96f, 0.90f, 0.78f, 1f);

    private void Awake()
    {
        if (settingsPanel == null) settingsPanel = gameObject;
    }

    private void Start()
    {
        if (applyWastelandThemeOnStart && settingsPanel != null)
        {
            ApplyThemeColors();
        }
    }

    public void OpenSettings()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    [ContextMenu("Apply Wasteland Theme Now")]
    public void ApplyThemeColors()
    {
        if (settingsPanel == null) return;

        foreach (TMP_Text txt in settingsPanel.GetComponentsInChildren<TMP_Text>(true))
            txt.color = labelColor;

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