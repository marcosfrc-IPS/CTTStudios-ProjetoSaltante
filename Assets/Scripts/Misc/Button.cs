using UnityEngine;

public class Button : MonoBehaviour
{
    [SerializeField] private GameObject[] wall;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Bat"))
        {
            foreach (GameObject obj in wall)
            {
                Destroy(obj);
                if (Possessable.Current != null)
                {
                    Possessable.Current.ReturnToPrevious();
                }
            }
        }
    }
}
