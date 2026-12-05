using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Death : MonoBehaviour
{
    private bool resetting;   // evita recarregar várias vezes se tocarem dois ao mesmo tempo

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (resetting) return;

        // Só reage a seres controláveis (players, morcego...)
        if (collision.TryGetComponent<Possessable>(out _))
        {
            resetting = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}