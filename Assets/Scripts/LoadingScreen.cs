using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] GameObject loadingPanel, mainPanel;
    [SerializeField] Slider progressBar;
    [SerializeField] float minLoadTime = 3f; // seconds the loading screen stays visible

    public void LoadGame(string sceneName) => StartCoroutine(Load(sceneName));

    IEnumerator Load(string sceneName)
    {
        mainPanel.SetActive(false);
        loadingPanel.SetActive(true);
        progressBar.value = 0f;

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = false; // don't switch scenes yet

        float timer = 0f;
        while (timer < minLoadTime || op.progress < 0.9f)
        {
            timer += Time.unscaledDeltaTime;
            float realProgress = Mathf.Clamp01(op.progress / 0.9f);
            float timeProgress = Mathf.Clamp01(timer / minLoadTime);
            progressBar.value = Mathf.Min(realProgress, timeProgress);
            yield return null;
        }

        progressBar.value = 1f;
        yield return new WaitForSecondsRealtime(0.3f); // short pause at 100%
        ScreenFader.fadeInNextScene = true;            // tell the next scene to fade in
        op.allowSceneActivation = true;                // now switch to the game
    }
}