using UnityEngine;
using UnityEngine.InputSystem;

public class Teleport : MonoBehaviour
{
    [SerializeField] private Teleport linkedPoint;   // o ponto do outro lado

    [Header("Input")]
    [SerializeField] private InputActionReference inputTP;

    [Header("SFX")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip teleportSfx;

    // Quem está dentro deste ponto agora (null = ninguém).
    public Rigidbody2D Occupant { get; private set; }

    // Frame em que ocorreu a última troca. Como os dois pontos têm este script
    // e ambos leem a tecla F, sem isto a troca corria duas vezes no mesmo frame
    // e voltava tudo para o sítio original. Não é um tempo de espera.
    private static int lastSwapFrame = -1;

    private void OnEnable()
    {
        inputTP.action.Enable();
    }

    private void OnDisable()
    {
        inputTP.action.Disable();
    }

    // Alguém entrou no ponto: só regista quem é. Não troca.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Possessable>(out _))
        {
            Occupant = other.attachedRigidbody;
        }
    }

    // Alguém saiu do ponto: limpa o registo.
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.attachedRigidbody == Occupant)
        {
            Occupant = null;
        }
    }

    // Lê o botão a cada frame. WasPressedThisFrame é true só no frame em que carregas.
    private void Update()
    {
        if (inputTP.action.WasPressedThisFrame())
        {
            TrySwap();
        }
    }

    private void TrySwap()
    {
        if (lastSwapFrame == Time.frameCount) return;   // o outro ponto já trocou neste frame
        if (Occupant == null || linkedPoint == null || linkedPoint.Occupant == null) return;

        Rigidbody2D a = Occupant;
        Rigidbody2D b = linkedPoint.Occupant;

        Vector2 posA = a.position;
        Vector2 posB = b.position;

        a.position = posB;
        b.position = posA;

        a.linearVelocity = Vector2.zero;
        b.linearVelocity = Vector2.zero;

        if (audioSource != null && teleportSfx != null)
        {
            audioSource.PlayOneShot(teleportSfx);
        }

        lastSwapFrame = Time.frameCount;
    }
}
