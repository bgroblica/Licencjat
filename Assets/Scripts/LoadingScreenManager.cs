using System.Collections;
using UnityEngine;

public class LoadingScreenManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup blackOverlay;
    [SerializeField] private CanvasGroup loadingPanel;

    [Header("Fade Settings")]
    [SerializeField] private float blackFadeDuration = 0.5f;
    [SerializeField] private float loadingFadeDuration = 0.3f;

    private void Awake()
    {
        blackOverlay.alpha = 0f;
        loadingPanel.alpha = 0f;

        blackOverlay.blocksRaycasts = false;
        loadingPanel.blocksRaycasts = false;

        blackOverlay.interactable = false;
        loadingPanel.interactable = false;
    }

    public IEnumerator FadeToBlack()
    {
        blackOverlay.blocksRaycasts = true;

        yield return Fade(
            blackOverlay, 1f, blackFadeDuration);
    }

    public IEnumerator FadeFromBlack()
    {
        yield return Fade(
            blackOverlay, 0f, blackFadeDuration);

        blackOverlay.blocksRaycasts = false;
    }

    public IEnumerator ShowLoadingScreen()
    {
        yield return Fade(
            loadingPanel, 1f, loadingFadeDuration);
    }

    public IEnumerator HideLoadingScreen()
    {
        yield return Fade(
            loadingPanel, 0f, loadingFadeDuration);
    }

    private IEnumerator Fade(CanvasGroup group, float targetAlpha, float duration)
    {
        float startAlpha = group.alpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            group.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);

            yield return null;
        }

        group.alpha = targetAlpha;
    }
}