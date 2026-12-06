using UnityEngine;
using UnityEngine.InputSystem;

// ============================================================
// PlayerJumpArrows
// ------------------------------------------------------------
// Igual ao PlayerJump, mas salta com a seta para CIMA.
// Usa-se no Player2 junto com o PlayerMovementArrows.
//
// COMO USAR:
//   1. Põe no Player2, com o checkbox do script DESLIGADO (o SeparatePlayers liga-o).
//   2. Preenche só o Jump Speed (o MESMO número do PlayerJump).
//      O Ground Check é procurado sozinho.
//   3. NÃO o ponhas na lista "Scripts" do Possessable.
// ============================================================
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerJumpArrows : MonoBehaviour
{
    [Header("Jump")]
    [SerializeField] private float jumpSpeed = 12f;

    [Header("References")]
    [SerializeField] private PlayerGroundCheck groundCheck;

    [Header("SFX")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip jumpSfx;

    private Rigidbody2D body;
    private Possessable possessable;
    private bool jumpRequested;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        possessable = GetComponent<Possessable>();

        if (groundCheck == null) groundCheck = GetComponentInChildren<PlayerGroundCheck>();
    }

    private void OnDisable()
    {
        jumpRequested = false;
    }

    private void Update()
    {
        bool controlled = possessable == null || possessable.IsPossessed;
        Keyboard keyboard = Keyboard.current;

        if (controlled && keyboard != null && keyboard.upArrowKey.wasPressedThisFrame)
        {
            if (groundCheck != null && groundCheck.IsGrounded)
            {
                jumpRequested = true;
            }
        }
    }

    private void FixedUpdate()
    {
        if (jumpRequested)
        {
            jumpRequested = false;
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpSpeed);

            if (audioSource != null && jumpSfx != null)
            {
                audioSource.PlayOneShot(jumpSfx);
            }
        }
    }
}
