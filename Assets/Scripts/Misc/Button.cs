using UnityEngine;

public class Button : MonoBehaviour
{
    [SerializeField] private GameObject[] wall;

    [Header("SFX")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip buttonSfx;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Bat"))
        {
            if (audioSource != null && buttonSfx != null)
            {
                audioSource.PlayOneShot(buttonSfx);
            }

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
