using UnityEngine;

public class SFX : MonoBehaviour
{
    [Header("SFX")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip audioClip;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Bat"))
        {
            if (audioSource != null && audioClip != null)
            {
                audioSource.transform.SetParent(null);
                DontDestroyOnLoad(audioSource.gameObject);
                audioSource.PlayOneShot(audioClip);
            }
        }
    }
}
