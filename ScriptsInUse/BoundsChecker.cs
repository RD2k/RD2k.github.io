using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class BoundsChecker : MonoBehaviour
{
    public SpriteRenderer bounds;
    public SpriteRenderer[] hazards;
    public CanvasGroup fadeCanvasGroup;
    public float fadeDuration = 1f;
    public float startDelay = 1f;

    private bool triggered = false;

    void Start()
    {
        StartCoroutine(StartupFade());
    }

    void Update()
    {
        if (triggered || bounds == null) return;

        Bounds b = bounds.bounds;
        Vector3 pos = transform.position;

        bool inside = pos.x >= b.min.x && pos.x <= b.max.x &&
                      pos.y >= b.min.y && pos.y <= b.max.y;

        if (!inside)
        {
            triggered = true;
            StartCoroutine(PauseFadeRestart());
            return;
        }

        if (hazards != null)
        {
            foreach (var hazard in hazards)
            {
                if (hazard == null) continue;

                Bounds hb = hazard.bounds;
                bool touching = pos.x >= hb.min.x && pos.x <= hb.max.x &&
                                 pos.y >= hb.min.y && pos.y <= hb.max.y;

                if (touching)
                {
                    triggered = true;
                    StartCoroutine(PauseFadeRestart());
                    return;
                }
            }
        }
    }

    IEnumerator StartupFade()
    {
        Time.timeScale = 0f;

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.gameObject.SetActive(true);
            fadeCanvasGroup.alpha = 1f;
        }

        float delayElapsed = 0f;
        while (delayElapsed < startDelay)
        {
            delayElapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        if (fadeCanvasGroup != null)
        {
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeCanvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
                yield return null;
            }
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.gameObject.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    IEnumerator PauseFadeRestart()
    {
        Time.timeScale = 0f;

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.gameObject.SetActive(true);
            fadeCanvasGroup.alpha = 0f;

            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeCanvasGroup.alpha = Mathf.Clamp01(elapsed / fadeDuration);
                yield return null;
            }
            fadeCanvasGroup.alpha = 1f;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}