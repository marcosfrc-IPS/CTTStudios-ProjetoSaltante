using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// ============================================================
// CheatCodes
// ------------------------------------------------------------
// O QUE FAZ:
//   Deteta códigos escritos no teclado e executa uma ação quando o código
//   é completo. Não precisas de carregar em nenhum botão especial.
//
// CÓDIGOS INCLUÍDOS (podes mudá-los no Inspector):
//   vava  -> liga/desliga o modo de voo que atravessa paredes (NoClip)
//   lol   -> reinicia o nível
//   elden -> separa/junta o controlo dos dois players (SeparatePlayers)
//   Estes três funcionam em qualquer cena sem ligares nada.
//
// COMO USAR:
//   1. Põe este script num objeto vazio (ex: "CheatCodes").
//   2. Para códigos extra, usa a lista "Cheats": escreve o código e liga a
//      ação em On Activated (só serve para objetos que existam na mesma cena).
// ============================================================
public class CheatCodes : MonoBehaviour
{
    [Serializable]
    public class Cheat
    {
        public string code = "LOL";
        public UnityEvent onActivated;
    }

    [Header("Cheats incluídos")]
    [SerializeField] private string noClipCode = "vava";
    [SerializeField] private string resetCode = "lol";
    [SerializeField] private string separateCode = "elden";

    [Header("Cheats extra")]
    [SerializeField] private Cheat[] cheats;

    [SerializeField] private bool persistAcrossScenes = true;

    // Se ligado, os cheats só funcionam no editor e em builds de desenvolvimento.
    [SerializeField] private bool onlyInDevelopmentBuilds = true;

    // Outros scripts podem ler isto (ex: ResetOnContact ignora a morte se for true).
    public static bool Invincible { get; private set; }

    private static CheatCodes instance;
    private string buffer = "";
    private int maxLength;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        if (persistAcrossScenes)
        {
            DontDestroyOnLoad(gameObject);
        }

        if (onlyInDevelopmentBuilds && !Debug.isDebugBuild)
        {
            enabled = false;
            return;
        }

        // O buffer só precisa de guardar tantas letras como o código mais comprido
        UpdateMaxLength(noClipCode);
        UpdateMaxLength(resetCode);
        UpdateMaxLength(separateCode);

        if (cheats != null)
        {
            foreach (Cheat cheat in cheats)
            {
                UpdateMaxLength(cheat.code);
            }
        }
    }

    private void UpdateMaxLength(string code)
    {
        if (!string.IsNullOrEmpty(code))
            maxLength = Mathf.Max(maxLength, code.Length);
    }

    private void OnEnable()
    {
        if (Keyboard.current != null)
        {
            Keyboard.current.onTextInput += OnTextInput;
        }
    }

    private void OnDisable()
    {
        if (Keyboard.current != null)
        {
            Keyboard.current.onTextInput -= OnTextInput;
        }
    }

    private bool Matches(string code)
    {
        return !string.IsNullOrEmpty(code) && buffer.EndsWith(code, StringComparison.OrdinalIgnoreCase);
    }

    // Chamado por cada letra escrita
    private void OnTextInput(char character)
    {
        buffer += character;

        if (buffer.Length > maxLength)
        {
            buffer = buffer.Substring(buffer.Length - maxLength);
        }

        // Cheats incluídos
        if (Matches(noClipCode))
        {
            Activated(noClipCode);
            NoClip.ToggleEveryone();
            return;
        }

        if (Matches(resetCode))
        {
            Activated(resetCode);
            RestartLevel();
            return;
        }

        if (Matches(separateCode))
        {
            Activated(separateCode);
            SeparatePlayers.ToggleSeparated();
            return;
        }

        // Cheats extra da lista
        if (cheats == null) return;

        foreach (Cheat cheat in cheats)
        {
            if (Matches(cheat.code))
            {
                Activated(cheat.code);
                cheat.onActivated.Invoke();
                return;
            }
        }
    }

    private void Activated(string code)
    {
        buffer = "";   // limpa para não disparar duas vezes
        Debug.Log("[Cheat] " + code.ToUpper() + " ativado");
    }

    // ---------------- Ações prontas ----------------

    public void NextLevel()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;

        if (next < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(next);
        else
            Debug.LogWarning("[Cheat] Não há cena seguinte no Build.");
    }

    public void PreviousLevel()
    {
        int previous = SceneManager.GetActiveScene().buildIndex - 1;

        if (previous >= 0)
            SceneManager.LoadScene(previous);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Se o controlo ficar preso no morcego, devolve-o aos players
    public void ReturnControl()
    {
        if (Possessable.Current != null)
            Possessable.Current.ReturnToPrevious();
    }

    public void ToggleInvincible()
    {
        Invincible = !Invincible;
        Debug.Log("[Cheat] Invencível: " + Invincible);
    }

    public void TestMessage()
    {
        Debug.Log("[Cheat] Funciona!");
    }
}
