using UnityEngine;

public class WallOnOff : MonoBehaviour
{
    [SerializeField] private GameObject[] wall;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Possessable>(out _))
        {
            SetWalls(false);   // alguém entrou: a parede desaparece
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Possessable>(out _))
        {
            SetWalls(true);    // alguém saiu: a parede volta
        }
    }

    private void SetWalls(bool active)
    {
        foreach (GameObject w in wall)
        {
            if (w != null)
            {
                w.SetActive(active);
            }
        }
    }
}
