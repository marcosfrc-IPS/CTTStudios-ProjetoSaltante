using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PersistentSettings : MonoBehaviour
{
    static PersistentSettings instance;

    [SerializeField] GameObject settingsPanel;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        settingsPanel.SetActive(false);
    }

    void Update()
    {
        string nomeCena = "MainMenu";
        if (SceneManager.GetActiveScene().name == nomeCena) return;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            settingsPanel.SetActive(!settingsPanel.activeSelf);
        }
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }
}

