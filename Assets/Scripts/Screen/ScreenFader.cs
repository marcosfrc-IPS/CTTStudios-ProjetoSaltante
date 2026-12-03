using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class ScreenFader : MonoBehaviour
{
    public static bool fadeInNextScene = false; // set by the loading screen

    [SerializeField] float fadeInTime = 1.5f;
    CanvasGroup group;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();

        if (fadeInNextScene)
        {
            group.alpha = 1f;
            group.blocksRaycasts = true;
        }
        else
        {
            group.alpha = 0f;
            group.blocksRaycasts = false;
        }
    }

    void Start()
    {
        if (fadeInNextScene)
        {
            fadeInNextScene = false; // reset so it only happens once
            StartCoroutine(FadeIn());
        }
    }

    IEnumerator FadeIn()
    {
        float t = 0f;
        while (t < fadeInTime)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = 1f - Mathf.Clamp01(t / fadeInTime);
            yield return null;
        }
        group.alpha = 0f;
        group.blocksRaycasts = false;
    }
}