using UnityEngine;
using UnityEngine.InputSystem;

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

