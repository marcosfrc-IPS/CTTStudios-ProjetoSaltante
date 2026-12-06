using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PanelSequence : MonoBehaviour
{
    [SerializeField] private GameObject[] panels;       // pela ordem de aparição
    [SerializeField] private float timePerPanel = 4f;   // segundos que cada painel fica visível
    [SerializeField] private float delayBeforeFirst = 0f;
    [SerializeField] private bool hidePrevious = true;  // desliga o painel anterior quando aparece o seguinte
    [SerializeField] private string menuScene;

    private IEnumerator Start()
    {
        // Garante que todos começam desligados
        foreach (GameObject p in panels)
        {
            if (p != null) p.SetActive(false);
        }

        // WaitForSecondsRealtime não depende do Time.timeScale
        if (delayBeforeFirst > 0f)
            yield return new WaitForSecondsRealtime(delayBeforeFirst);

        for (int i = 0; i < panels.Length; i++)
        {
            if (hidePrevious && i > 0 && panels[i - 1] != null)
                panels[i - 1].SetActive(false);

            if (panels[i] != null)
                panels[i].SetActive(true);

            yield return new WaitForSecondsRealtime(timePerPanel);
        }

        SceneManager.LoadScene(menuScene);
    }
}
