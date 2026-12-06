using UnityEngine;
using UnityEngine.InputSystem;

// Este script NÃO pode estar na lista "Scripts" do Possessable: tem de ficar sempre ligado.
public class PlayerGrab : MonoBehaviour
{
    [SerializeField] private PlayerMovement moveX;
    [SerializeField] private PlayerMovementFly moveY;
    [SerializeField] private Gravity gravity;
    [SerializeField] private InputActionReference grabAction;
    [SerializeField] private float contactGrace = 0.1f;
    [SerializeField] private Animator animator;

    [Header("SFX")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip climbSfx;

    public bool IsRiding => bat != null;   // lido pela placa de pressão

    private Possessable myPossessable;
    private Possessable batPossessable;
    private Collider2D myCollider;
    private Collider2D batCollider;

    private Rigidbody2D body;
    private Rigidbody2D bat;
    private Rigidbody2D batCandidate;
    private Vector2 offset;

    private bool isGrabbing;
    private bool canGrab = true;   // só agarra de novo depois de largares o botão
    private float wallTimer;
    private float batTimer;

    // true se ESTE player é um dos que estão a ser controlados agora
    private bool IsControlled => myPossessable != null && myPossessable.IsPossessed;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        myCollider = GetComponent<Collider2D>();
        myPossessable = GetComponent<Possessable>();
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;   // senão o OnCollisionStay2D deixa de disparar quando estás parado
        moveY.enabled = false;

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void OnEnable()
    {
        grabAction.action.Enable();
    }

    private void OnDisable()
    {
        grabAction.action.Disable();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        RegisterContact(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        RegisterContact(collision);
    }

    private void RegisterContact(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bat"))
        {
            batCandidate = collision.rigidbody;
            batTimer = contactGrace;
        }
        else if (collision.gameObject.CompareTag("GrabWall"))
        {
            wallTimer = contactGrace;
        }
    }

    private void Update()
    {
        wallTimer -= Time.deltaTime;
        batTimer -= Time.deltaTime;

        bool wantsToGrab = grabAction.action.IsPressed();

        if (!wantsToGrab)
        {
            canGrab = true;
        }

        // Agarrado ao morcego: larga se ele deixou de ser controlado (placa, espinhos) ou se soltei o botão.
        // Soltar o botão não tira o controlo do morcego.
        if (bat != null)
        {
            if (batPossessable == null || !batPossessable.IsPossessed || !wantsToGrab)
            {
                Detach();
            }
            return;
        }

        // Agarra o morcego: só se ele já estiver a ser controlado
        if (canGrab && wantsToGrab && batTimer > 0f && batCandidate != null &&
            batCandidate.TryGetComponent<Possessable>(out Possessable candidate) && candidate.IsPossessed)
        {
            Attach(batCandidate, candidate);
            return;
        }

        // Parede: só se este player estiver a ser controlado
        bool touchingWall = wallTimer > 0f;

        if (IsControlled && canGrab && touchingWall && wantsToGrab && !isGrabbing)
        {
            StartGrab();
        }
        else if (isGrabbing && (!wantsToGrab || !touchingWall))
        {
            StopGrab();
        }
    }

    private void FixedUpdate()
    {
        if (bat != null)
        {
            body.MovePosition(bat.position + offset);
        }
    }

    private void StartGrab()
    {
        isGrabbing = true;
        SetGrabAnim(true);

        if (audioSource != null && climbSfx != null)
        {
            audioSource.PlayOneShot(climbSfx);
        }

        moveX.enabled = false;
        moveY.enabled = true;
        gravity.enabled = false;

        body.gravityScale = 0f;
        body.linearVelocity = Vector2.zero;
    }

    private void StopGrab()
    {
        isGrabbing = false;
        SetGrabAnim(false);

        moveY.enabled = false;
        RestoreControl();
    }

    private void Attach(Rigidbody2D batBody, Possessable batPoss)
    {
        isGrabbing = false;
        SetGrabAnim(false);

        bat = batBody;
        batPossessable = batPoss;
        offset = body.position - bat.position;

        batCollider = bat.GetComponent<Collider2D>();

        // Os dois deixam de colidir um com o outro
        Physics2D.IgnoreCollision(myCollider, batCollider, true);

        moveX.enabled = false;
        moveY.enabled = false;
        gravity.enabled = false;

        body.linearVelocity = Vector2.zero;
        body.gravityScale = 0f;
        body.bodyType = RigidbodyType2D.Kinematic;
    }

    public void Detach()
    {
        if (bat == null) return;

        Physics2D.IgnoreCollision(myCollider, batCollider, false);

        bat = null;
        batPossessable = null;
        batCandidate = null;
        batTimer = 0f;
        canGrab = false;   // evita agarrar outra vez de imediato

        body.bodyType = RigidbodyType2D.Dynamic;
        RestoreControl();
    }

    // A gravidade volta sempre. O movimento só volta se este player estiver a ser controlado.
    private void RestoreControl()
    {
        gravity.enabled = true;
        moveX.enabled = IsControlled;
    }

    private void SetGrabAnim(bool value)
    {
        if (animator != null)
        {
            animator.SetBool("Grabbing", value);
        }
    }
}
