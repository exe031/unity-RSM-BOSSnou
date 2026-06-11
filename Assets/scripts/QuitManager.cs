using UnityEngine;
using DG.Tweening;

public class QuitManager : MonoBehaviour
{
    public GameObject quitPopup;
    public GameObject mainMenuPanel;
    private CanvasGroup canvasGroup;
    private CanvasGroup menuCG;

    void Awake()
    {
        canvasGroup = quitPopup.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = quitPopup.AddComponent<CanvasGroup>();

        menuCG = mainMenuPanel.GetComponent<CanvasGroup>();
        if (menuCG == null)
            menuCG = mainMenuPanel.AddComponent<CanvasGroup>();
        menuCG.alpha = 1f;
        menuCG.interactable = true;
        menuCG.blocksRaycasts = true;

        quitPopup.SetActive(false);
    }

    public void ShowPopup()
    {
        menuCG.alpha = 0f;
        menuCG.interactable = false;
        menuCG.blocksRaycasts = false;
        quitPopup.SetActive(true);
        canvasGroup.alpha = 0f;
        quitPopup.transform.localScale = Vector3.one * 0.8f;

        canvasGroup.DOFade(1f, 0.3f).SetUpdate(true);
        quitPopup.transform.DOScale(1f, 0.3f)
            .SetEase(Ease.OutBack)
            .SetUpdate(true);
    }

    public void CancelQuit()
    {
        canvasGroup.DOFade(0f, 0.2f).SetUpdate(true);
        quitPopup.transform.DOScale(0.8f, 0.2f)
            .SetUpdate(true)
            .OnComplete(() => {
                quitPopup.SetActive(false);
                Time.timeScale = 1f;

                menuCG.interactable = true;
                menuCG.blocksRaycasts = true;
                mainMenuPanel.transform.localScale = Vector3.one * 0.8f;
                menuCG.DOFade(1f, 0.3f).SetUpdate(true);
                mainMenuPanel.transform.DOScale(1f, 0.3f)
                    .SetEase(Ease.OutBack)
                    .SetUpdate(true);
            });
    }

    public void ConfirmQuit()
    {
        Time.timeScale = 1f;
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}