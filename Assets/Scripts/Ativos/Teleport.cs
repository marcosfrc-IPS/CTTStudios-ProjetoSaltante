using UnityEngine;

public class Teleport : MonoBehaviour
{
    [SerializeField] private Teleport linkedPoint;   // o ponto do outro lado

    public Rigidbody2D Occupant { get; private set; }

    private static float nextSwapTime;   // partilhado por todos os pontos

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Só conta criaturas controláveis (player, morcego...)
        if (other.TryGetComponent<Possessable>(out _))
        {
            Occupant = other.attachedRigidbody;
            TrySwap();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.attachedRigidbody == Occupant)
            Occupant = null;
    }
    
    private void TrySwap()
    {
        if (Time.time < nextSwapTime) return;
        if (Occupant == null || linkedPoint == null || linkedPoint.Occupant == null) return;

        Rigidbody2D a = Occupant;
        Rigidbody2D b = linkedPoint.Occupant;

        Vector2 posA = a.position;
        Vector2 posB = b.position;

        a.position = posB;
        b.position = posA;

        a.linearVelocity = Vector2.zero;
        b.linearVelocity = Vector2.zero;

        nextSwapTime = Time.time + 1f;   // cooldown de 1 segundo
    }
}
