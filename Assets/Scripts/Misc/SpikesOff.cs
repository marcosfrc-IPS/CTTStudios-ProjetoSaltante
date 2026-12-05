using UnityEngine;

public class SpikesOff : MonoBehaviour
{
    [SerializeField] private Transform objectToMove;   // o objeto que se vai mexer
    [SerializeField] private Transform pointB;         // para onde vai
    [SerializeField] private float speed = 3f;         // unidades por segundo

    private bool moving;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (moving) return;

        // Só reage a seres controláveis (player, morcego...)
        if (collision.TryGetComponent<Possessable>(out _))
        {
            moving = true;
        }
    }

    private void Update()
    {
        if (!moving) return;

        objectToMove.position = Vector3.MoveTowards(objectToMove.position, pointB.position, speed * Time.deltaTime);

        // Chegou ao destino: pára
        if (objectToMove.position == pointB.position)
        {
            moving = false;
        }
    }
}