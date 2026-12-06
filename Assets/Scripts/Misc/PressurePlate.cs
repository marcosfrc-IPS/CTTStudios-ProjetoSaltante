using System.Collections;
using UnityEngine;

// ============================================================
// PressurePlate
// ------------------------------------------------------------
// O QUE FAZ:
//   Diz se alguém está em cima da placa. Não abre nada: só informa.
//   Quem decide o que fazer com isso é o DoorController.
//
// COMO USAR:
//   1. Põe este script em cada placa.
//   2. A placa precisa de um Collider2D com "Is Trigger" LIGADO.
//   3. Quem pisa precisa de Rigidbody2D e do script Possessable.
//   4. Lê placa.IsPressed de outro script para saber se está pisada.
// ============================================================
namespace Assets.Scripts.Misc
{
    public class PressurePlate : MonoBehaviour
    {
        [SerializeField] private Animator animator;

        [Header("SFX")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip plateSfx;

        // true enquanto houver pelo menos 1 ser em cima da placa.
        // "=>" é uma propriedade só de leitura: calcula o valor sempre que é lida.
        public bool IsPressed => contacts > 0;

        // Quantos seres estão em cima da placa agora.
        // Usa-se um contador (e não um bool) para não falhar quando
        // um ser tem vários colliders ou quando dois seres pisam a mesma placa.
        [SerializeField] private int contacts;

        // Alguém entrou na placa.
        private void OnTriggerEnter2D(Collider2D collision)
        {
            // Só conta seres controláveis (player, morcego...).
            // Paredes, projéteis e outras coisas são ignorados.
            if (collision.TryGetComponent<Possessable>(out _))
            {
                contacts++;

                // Só toca quando alguém pisa a placa vazia
                if (contacts == 1 && audioSource != null && plateSfx != null)
                {
                    audioSource.PlayOneShot(plateSfx);
                }
            }
        }

        // Alguém saiu da placa.
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.TryGetComponent<Possessable>(out _))
            {
                // Mathf.Max impede que o contador fique negativo
                contacts = Mathf.Max(0, contacts - 1);
            }
        }

        public void SetActiveVisual(bool active)
        {
            if (animator != null)
            {
                animator.SetBool("Ativo", active);
            }
        }
    }
}
