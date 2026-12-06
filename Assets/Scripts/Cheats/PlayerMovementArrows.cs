using UnityEngine;
using UnityEngine.InputSystem;

// ============================================================
// PlayerMovementArrows
// ------------------------------------------------------------
// Igual ao PlayerMovement, mas o input está fixo nas SETAS do teclado
// (esquerda/direita). Serve para o segundo player andar sozinho depois
// de os players serem separados (cheat "elden", ver SeparatePlayers).
//
// COMO USAR:
//   1. Põe no Player2, com o checkbox do script DESLIGADO (o SeparatePlayers liga-o).
//   2. Preenche só o Max Speed (o MESMO número do PlayerMovement).
//      Ground Check, Animator e Sprite Renderer são procurados sozinhos.
//      O Walk Source é opcional (o som de andar).
//   3. NÃO o ponhas na lista "Scripts" do Possessable.
//   Só mexe o player se ele estiver a ser controlado (Possessable.IsPossessed).
// ============================================================
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovementArrows : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] private float maxSpeed; //Usar o mesmo valor do PlayerMovement

    [Header("References")]
    [SerializeField] private PlayerGroundCheck groundCheck;
    [SerializeField] private Animator animator;
    [SerializeField] public SpriteRenderer spriteRenderer;

    [Header("SFX")]
    [SerializeField] private AudioSource walkSource; //AudioSource com o clip walk e Loop ligado

    private float groundAcceleration;
    private float groundDeceleration;
    private float airAcceleration;
    private float airDeceleration;

    private bool IsGrounded { get; set; }

    private Rigidbody2D body;
    private Possessable possessable;
    public float moveInput;

    private void Awake()
    {
        groundAcceleration = maxSpeed * 8.75f;
        groundDeceleration = maxSpeed * 11.25f;
        airAcceleration = maxSpeed * 5.625f;
        airDeceleration = maxSpeed * 3.125f;

        body = GetComponent<Rigidbody2D>();
        possessable = GetComponent<Possessable>();

        if (groundCheck == null) groundCheck = GetComponentInChildren<PlayerGroundCheck>();
        if (animator == null) animator = GetComponentInChildren<Animator>();

        if (body.freezeRotation != true)
        {
            body.freezeRotation = true;
        }
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void OnDisable()
    {
        moveInput = 0f;

        if (walkSource != null)
        {
            walkSource.Stop();
        }
    }

    private void Update()
    {
        // So le as setas se este player estiver a ser controlado
        bool controlled = possessable == null || possessable.IsPossessed;
        float input = 0f;
        Keyboard keyboard = Keyboard.current;

        if (controlled && keyboard != null)
        {
            if (keyboard.leftArrowKey.isPressed) input -= 1f;
            if (keyboard.rightArrowKey.isPressed) input += 1f;
        }

        moveInput = input;

        if (spriteRenderer != null)
        {
            if (moveInput > 0.01f)
            {
                spriteRenderer.flipX = false;
            }
            else if (moveInput < -0.01f)
            {
                spriteRenderer.flipX = true;
            }
        }

        if (animator != null)
        {
            animator.SetBool("isRunning", Mathf.Abs(moveInput) > 0.01f);
            animator.SetBool("Jumping", !IsGrounded);
        }

        if (groundCheck != null)
        {
            IsGrounded = groundCheck.IsGrounded;
        }

        HandleWalkSound();
    }

    private void HandleWalkSound()
    {
        if (walkSource == null) return;

        bool shouldPlay = IsGrounded && Mathf.Abs(moveInput) > 0.01f;

        if (shouldPlay && !walkSource.isPlaying)
        {
            walkSource.Play();
        }
        else if (!shouldPlay && walkSource.isPlaying)
        {
            walkSource.Stop();
        }
    }

    private void FixedUpdate()
    {
        float validInputValue = 0.01f;
        float targetSpeed = moveInput * maxSpeed;
        bool hasInput = Mathf.Abs(moveInput) > validInputValue;
        float acceleration;

        if (hasInput)
        {
            acceleration = IsGrounded ? groundAcceleration : airAcceleration;
        }
        else
        {
            acceleration = IsGrounded ? groundDeceleration : airDeceleration;
        }

        float currentHorizontalSpeed = body.linearVelocity.x;
        float currentVerticalSpeed = body.linearVelocity.y;
        float maxSpeedChange = acceleration * Time.fixedDeltaTime;
        float newX = Mathf.MoveTowards(currentHorizontalSpeed, targetSpeed, maxSpeedChange);
        body.linearVelocity = new Vector2(newX, currentVerticalSpeed);
    }
}
