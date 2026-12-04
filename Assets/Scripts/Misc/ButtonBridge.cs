using System.Collections;
using UnityEngine;

public class ButtonBridge : MonoBehaviour
{
    [SerializeField] private GameObject moveObject;
    [SerializeField] private float moveSpeed = 2f;   // unidades por segundo
    [SerializeField] private float moveDistance = 3f;

    private bool moving;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!moving && collision.CompareTag("Player1"))
        {
            Move();
        }
    }

    private IEnumerator Move()
    {
        moving = true;

        Vector3 start = moveObject.transform.position;
        Vector3 target = start + new Vector3(moveDistance, 0f, 0f);

        while (moveObject.transform.position != target)
        {
            moveObject.transform.position = Vector3.MoveTowards(
                moveObject.transform.position, target, moveSpeed * Time.deltaTime);
            yield return null;   // espera pelo próximo frame
        }

        moving = false;
    }
}
