using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGrab : MonoBehaviour
{
    [SerializeField] private PlayerMovement moveX;
    [SerializeField] private PlayerMovementFly moveY;
    [SerializeField] private Gravity gravity;
    [SerializeField] private InputActionReference grabAction;
    [SerializeField] private float contactGrace = 0.1f;

    private Possessable batPossessable;
    private Collider2D myCollider;
    private Collider2D batCollider;

    private Rigidbody2D body;
    private Rigidbody2D bat;
    private Vector2 offset;
    private bool isGrabbing;

    private float wallTimer;                
    private float batTimer;                 
    private Rigidbody2D batCandidate;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        myCollider = GetComponent<Collider2D>();
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;   // senão o OnCollisionStay2D deixa de disparar quando estás parado
        moveY.enabled = false;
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
    private void OnCollisionStay2D(Collision2D collision)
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

        // Agarrado ao morcego: larga quando soltas o botão
        if (bat != null)
        {
            if (!wantsToGrab)
            {
                Detach();
            }
            return;
        }

        // Agarra o morcego se segurares o botão enquanto o tocas
        if (wantsToGrab && batTimer > 0f && batCandidate != null)
        {
            Attach(batCandidate);
            return;
        }

        // Parede
        bool touchingWall = wallTimer > 0f;

        if (touchingWall && wantsToGrab && !isGrabbing)
        {
            StartGrab();
        }
        else if (isGrabbing && (!wantsToGrab || !touchingWall))
        {
            StopGrab();
        }
    }

    private void StartGrab()
    {
        isGrabbing = true;

        moveX.enabled = false;
        moveY.enabled = true;
        gravity.enabled = false;

        body.gravityScale = 0f;
        body.linearVelocity = Vector2.zero;
    }

    private void StopGrab()
    {
        isGrabbing = false;

        moveY.enabled = false;
        moveX.enabled = true;
        gravity.enabled = true;
    }

    private void Attach(Rigidbody2D batBody)
    {
        isGrabbing = false;
        bat = batBody;
        offset = body.position - bat.position;

        batCollider = bat.GetComponent<Collider2D>();
        batPossessable = bat.GetComponent<Possessable>();

        // Os dois deixam de colidir um com o outro
        Physics2D.IgnoreCollision(myCollider, batCollider, true);

        moveX.enabled = false;
        moveY.enabled = false;
        gravity.enabled = false;

        body.linearVelocity = Vector2.zero;
        body.gravityScale = 0f;
        body.bodyType = RigidbodyType2D.Kinematic;

        // Passa o controlo para o morcego
        if (batPossessable != null)
        {
            batPossessable.Possess();
        }
            
    }

    private void FixedUpdate()
    {
        if (bat != null)
        {
            body.MovePosition(bat.position + offset);
        }
    }

    public void Detach()
    {
        if (bat == null) return;

        Physics2D.IgnoreCollision(myCollider, batCollider, false);

        bat = null;
        batCandidate = null;
        batTimer = 0f;

        body.bodyType = RigidbodyType2D.Dynamic;
        gravity.enabled = true;
        moveX.enabled = true;

        // Devolve o controlo ao player (larga o morcego automaticamente)
        Possessable myPossessable = GetComponent<Possessable>();
        if (myPossessable != null)
        {
            myPossessable.Possess();
        }
    }
}
