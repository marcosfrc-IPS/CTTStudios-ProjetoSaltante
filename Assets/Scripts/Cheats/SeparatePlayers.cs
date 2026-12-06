using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// ============================================================
// SeparatePlayers
// ------------------------------------------------------------
// O QUE FAZ:
//   Separa o controlo dos dois players. Quando ativo, o Player2 deixa de usar
//   o input partilhado e passa a andar com as SETAS (PlayerMovementArrows e
//   PlayerJumpArrows), e o Player1 continua com o input normal.
//   O cheat "elden" liga e desliga isto (ver CheatCodes).
//
// COMO USAR (só no Player2):
//   1. Põe neste objeto: SeparatePlayers, PlayerMovementArrows, PlayerJumpArrows.
//      (Os scripts PlayerMovement e PlayerJump já lá estão.)
//   2. Este script encontra os 4 scripts sozinho: não arrastas nada para eles.
//   3. Preenche só "Any Player Action": escolhe a action Move (basta uma).
//   4. Nas actions Move e Jump, tira as setas dos bindings.
// ============================================================
public class SeparatePlayers : MonoBehaviour
{
    [Header("Basta escolher UMA action (ex: Move)")]
    [SerializeField] private InputActionReference anyPlayerAction;

    // Fica guardado entre níveis: separados até escreveres o código outra vez
    public static bool Separated { get; private set; }

    private static readonly List<SeparatePlayers> all = new List<SeparatePlayers>();

    private Possessable possessable;
    private PlayerMovement normalMovement;
    private PlayerJump normalJump;
    private PlayerMovementArrows arrowMovement;
    private PlayerJumpArrows arrowJump;

    private bool IsControlled => possessable == null || possessable.IsPossessed;

    private void Awake()
    {
        possessable = GetComponent<Possessable>();
        normalMovement = GetComponent<PlayerMovement>();
        normalJump = GetComponent<PlayerJump>();
        arrowMovement = GetComponent<PlayerMovementArrows>();
        arrowJump = GetComponent<PlayerJumpArrows>();

        if (normalMovement == null || normalJump == null || arrowMovement == null || arrowJump == null)
        {
            Debug.LogWarning("[SeparatePlayers] Falta um destes scripts neste objeto: " +
                             "PlayerMovement, PlayerJump, PlayerMovementArrows, PlayerJumpArrows", this);
        }
    }

    private void OnEnable()
    {
        all.Add(this);
    }

    private void OnDisable()
    {
        all.Remove(this);
    }

    private void Start()
    {
        // Se os players já estavam separados no nível anterior, mantém
        if (Separated) Apply();
    }

    // Liga/desliga a separação (chamado pelo CheatCodes)
    public static void ToggleSeparated()
    {
        Separated = !Separated;

        foreach (SeparatePlayers s in new List<SeparatePlayers>(all))
        {
            s.Apply();
        }
    }

    private void Apply()
    {
        if (arrowMovement != null) arrowMovement.enabled = Separated;
        if (arrowJump != null) arrowJump.enabled = Separated;

        if (Separated)
        {
            DisableNormal();
        }
        else
        {
            if (normalMovement != null) normalMovement.enabled = IsControlled;
            if (normalJump != null) normalJump.enabled = IsControlled;
        }

        KeepActionsOn();
    }

    private void Update()
    {
        if (!Separated) return;

        // O Possessable pode voltar a ligar os scripts normais (ex: ao devolver o controlo)
        DisableNormal();
        KeepActionsOn();
    }

    private void DisableNormal()
    {
        if (normalMovement != null)
        {
            normalMovement.enabled = false;
            normalMovement.moveInput = 0f;   // o CreateMagicObject lê isto: não pode ficar com um valor antigo
        }

        if (normalJump != null) normalJump.enabled = false;
    }

    // Quando o PlayerMovement/PlayerJump do Player2 se desligam, desligam as actions
    // partilhadas com o Player1. Aqui voltamos a ligar tudo.
    private void KeepActionsOn()
    {
        if (anyPlayerAction != null && anyPlayerAction.asset != null)
        {
            anyPlayerAction.asset.Enable();
        }
    }
}
