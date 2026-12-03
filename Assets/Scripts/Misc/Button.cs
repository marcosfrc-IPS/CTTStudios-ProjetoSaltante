using UnityEngine;

public class Button : MonoBehaviour
{
    [SerializeField] private GameObject wall;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (Possessable.Current != null && collision.gameObject == Possessable.Current.gameObject)
        {
            Destroy(wall);
            Possessable.Current.ReturnToPrevious();
        }
    }
}
