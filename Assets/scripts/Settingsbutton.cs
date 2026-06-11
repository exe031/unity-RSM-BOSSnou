using UnityEngine;
using DG.Tweening;

public class Settingsbutton : MonoBehaviour
{
    public GameObject settingsPanel;
    public GameObject mainMenuPanel;
    private CanvasGroup canvasGroup;
    private CanvasGroup menuCG;

    void Awake()
    {
        canvasGroup = settingsPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = settingsPanel.AddComponent<CanvasGroup>();

        menuCG = mainMenuPanel.GetComponent<CanvasGroup>();
        if (menuCG == null)
            menuCG = mainMenuPanel.AddComponent<CanvasGroup>();

        // asigura ca mainmenu e vizibil la start
        menuCG.alpha = 1f;
        menuCG.interactable = true;
        menuCG.blocksRaycasts = true;
    }

    public void OpenSettings()
    {
        // ascunde mainmenu fara setactive
        menuCG.alpha = 0f;
        menuCG.interactable = false;
        menuCG.blocksRaycasts = false;

        settingsPanel.SetActive(true);
        canvasGroup.alpha = 0f;
        settingsPanel.transform.localScale = Vector3.one * 0.8f;

        canvasGroup.DOFade(1f, 0.3f).SetUpdate(true);
        settingsPanel.transform.DOScale(1f, 0.3f)
            .SetEase(Ease.OutBack)
            .SetUpdate(true);
    }

    public void CloseSettings()
    {
        canvasGroup.DOFade(0f, 0.2f).SetUpdate(true);
        settingsPanel.transform.DOScale(0.8f, 0.2f)
            .SetUpdate(true)
            .OnComplete(() => {
                settingsPanel.SetActive(false);

                menuCG.interactable = true;
                menuCG.blocksRaycasts = true;
                mainMenuPanel.transform.localScale = Vector3.one * 0.8f;
                menuCG.DOFade(1f, 0.3f).SetUpdate(true);
                mainMenuPanel.transform.DOScale(1f, 0.3f)
                    .SetEase(Ease.OutBack)
                    .SetUpdate(true);
            });
    }
}