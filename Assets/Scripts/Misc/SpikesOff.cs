using UnityEngine;

public class SpikesOff : MonoBehaviour
{
    [SerializeField] private Transform objectToMove;   // o objeto que se vai mexer
    [SerializeField] private Transform pointB;         // para onde vai
    [SerializeField] private float speed = 3f;         // unidades por segundo

    private bool moving;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (Possessable.Current != null)
        {
            Possessable.Current.ReturnToPrevious();
        }
        moving = true;   // os espinhos mexem-se com qualquer ser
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