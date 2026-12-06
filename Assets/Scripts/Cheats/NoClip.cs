using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// ============================================================
// NoClip
// ------------------------------------------------------------
// O QUE FAZ:
//   Liga/desliga um modo em que o player atravessa paredes e voa
//   livremente em todas as direções, sem gravidade.
//   O cheat "vava" liga e desliga isto nos dois players (ver CheatCodes).
//
// COMO USAR:
//   1. Põe este script em CADA player.
//   2. Em "Move Action" arrasta a mesma action Move que o PlayerMovement usa
//      (tem de dar um Vector2, com cima/baixo além de esquerda/direita).
//   3. Em "Scripts To Disable" arrasta os scripts de controlo do player
//      (PlayerMovement, PlayerMovementFly, PlayerJump, Gravity, PlayerGrab...).
//      No Player2, junta também PlayerMovementArrows e PlayerJumpArrows.
//      Ficam desligados enquanto voas e voltam ao estado que tinham ao sair.
//   4. No Player2, liga "Use Arrows When Separated": com os players separados
//      (cheat "elden") ele voa com as setas em vez do input normal.
//   Dica: desliga o noclip antes de separar/juntar os players.
// ============================================================
[RequireComponent(typeof(Rigidbody2D))]
public class NoClip : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private bool useArrowsWhenSeparated = false;   // ligar no Player2

    [Header("Voo")]
    [SerializeField] private float flySpeed = 10f;
    [SerializeField] private float acceleration = 60f;

    [Header("Scripts a desligar enquanto voas")]
    [SerializeField] private MonoBehaviour[] scriptsToDisable;

    public bool IsActive { get; private set; }

    // Todos os NoClip da cena
    private static readonly List<NoClip> all = new List<NoClip>();

    private Rigidbody2D body;
    private Possessable possessable;
    private Collider2D[] colliders;
    private bool[] colliderWasTrigger;
    private bool[] scriptWasEnabled;
    private float originalGravity;
    private Vector2 input;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        possessable = GetComponent<Possessable>();
        colliders = GetComponentsInChildren<Collider2D>(true);
    }

    private void OnEnable()
    {
        all.Add(this);
    }

    private void OnDisable()
    {
        all.Remove(this);
    }

    // Liga/desliga o modo só neste player
    public void Toggle()
    {
        SetNoClip(!IsActive);
    }

    // Liga/desliga em TODOS os players (instância, para ligar no Inspector)
    public void ToggleAll()
    {
        ToggleEveryone();
    }

    // Liga/desliga em TODOS os players (estático, usado pelo CheatCodes em qualquer cena)
    public static void ToggleEveryone()
    {
        bool anyActive = false;
        foreach (NoClip n in all)
        {
            if (n.IsActive) anyActive = true;
        }

        foreach (NoClip n in new List<NoClip>(all))
        {
            n.SetNoClip(!anyActive);
        }
    }

    public void SetNoClip(bool value)
    {
        if (value == IsActive) return;
        IsActive = value;

        if (value)
        {
            originalGravity = body.gravityScale;

            // Guarda os scripts que estavam ligados e desliga-os
            scriptWasEnabled = new bool[scriptsToDisable.Length];
            for (int i = 0; i < scriptsToDisable.Length; i++)
            {
                scriptWasEnabled[i] = scriptsToDisable[i] != null && scriptsToDisable[i].enabled;
            }
            DisableScripts();

            // Colliders passam a trigger: deixam de bater nas paredes,
            // mas continuam a detetar portas, placas, etc.
            colliderWasTrigger = new bool[colliders.Length];
            for (int i = 0; i < colliders.Length; i++)
            {
                colliderWasTrigger[i] = colliders[i].isTrigger;
                colliders[i].isTrigger = true;
            }

            body.gravityScale = 0f;
            body.linearVelocity = Vector2.zero;
        }
        else
        {
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].isTrigger = colliderWasTrigger[i];
            }

            for (int i = 0; i < scriptsToDisable.Length; i++)
            {
                if (scriptsToDisable[i] != null)
                    scriptsToDisable[i].enabled = scriptWasEnabled[i];
            }

            body.gravityScale = originalGravity;
            body.linearVelocity = Vector2.zero;
        }
    }

    private void DisableScripts()
    {
        foreach (MonoBehaviour s in scriptsToDisable)
        {
            if (s != null) s.enabled = false;
        }
    }

    private void Update()
    {
        if (!IsActive) return;

        // O Possessable pode voltar a ligar scripts (ex: ao devolver o controlo): mantém-nos desligados
        DisableScripts();

        if (useArrowsWhenSeparated && SeparatePlayers.Separated)
        {
            // Players separados: este voa com as setas
            Keyboard keyboard = Keyboard.current;
            Vector2 arrows = Vector2.zero;

            if (keyboard != null)
            {
                if (keyboard.leftArrowKey.isPressed) arrows.x -= 1f;
                if (keyboard.rightArrowKey.isPressed) arrows.x += 1f;
                if (keyboard.downArrowKey.isPressed) arrows.y -= 1f;
                if (keyboard.upArrowKey.isPressed) arrows.y += 1f;
            }

            input = arrows;
        }
        else if (moveAction != null && moveAction.action != null)
        {
            // Ao desligar o PlayerMovement, o OnDisable dele desliga a action. Voltamos a ligá-la.
            if (!moveAction.action.enabled)
            {
                moveAction.action.Enable();
            }

            input = moveAction.action.ReadValue<Vector2>();
        }
        else
        {
            input = Vector2.zero;
        }
    }

    private void FixedUpdate()
    {
        if (!IsActive) return;
        if (body.bodyType != RigidbodyType2D.Dynamic) return;   // ex: agarrado ao morcego

        body.gravityScale = 0f;

        // Só se mexe se este player estiver a ser controlado
        if (possessable != null && !possessable.IsPossessed)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 target = Vector2.ClampMagnitude(input, 1f) * flySpeed;
        body.linearVelocity = Vector2.MoveTowards(body.linearVelocity, target, acceleration * Time.fixedDeltaTime);
    }
}
