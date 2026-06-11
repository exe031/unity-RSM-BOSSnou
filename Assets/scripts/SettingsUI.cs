using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class SettingsUI : MonoBehaviour
{
    public GameObject settingsPanel;
    public Slider volumeSlider;
    private CanvasGroup canvasGroup;
    private VolumeManager volumeManager;

    void Start()
    {
        canvasGroup = settingsPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = settingsPanel.AddComponent<CanvasGroup>();

        volumeManager = FindObjectOfType<VolumeManager>();

        // sincronizeaza slider cu volumul curent
        if (volumeManager != null)
            volumeSlider.value = volumeManager.GetVolume();

        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        settingsPanel.SetActive(false);
    }

    void OnVolumeChanged(float value)
    {
        if (volumeManager != null)
            volumeManager.SetVolume(value);
    }

    public void OpenPanel()
    {
        settingsPanel.SetActive(true);
        Time.timeScale = 0f;

        canvasGroup.alpha = 0f;
        settingsPanel.transform.localScale = Vector3.one * 0.8f;
        canvasGroup.DOFade(1f, 0.3f).SetUpdate(true);
        settingsPanel.transform.DOScale(1f, 0.3f)
            .SetEase(Ease.OutBack)
            .SetUpdate(true);
    }

    public void ClosePanel()
    {
        canvasGroup.DOFade(0f, 0.2f).SetUpdate(true);
        settingsPanel.transform.DOScale(0.8f, 0.2f)
            .SetUpdate(true)
            .OnComplete(() => {
                settingsPanel.SetActive(false);
                Time.timeScale = 1f;
            });
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}