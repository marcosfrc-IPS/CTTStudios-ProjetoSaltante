using UnityEngine;

// ============================================================
// DeathAnimation
// ------------------------------------------------------------
// O QUE FAZ:
//   Toca a animação de morte quando o evento Death.OnPlayerDied dispara.
//
// COMO USAR:
//   1. Põe este script no objeto que tem o Animator (normalmente o player).
//   2. Arrasta o Animator para o campo "Animator" no Inspector.
//   3. No Animator, cria um parâmetro do tipo TRIGGER chamado "Die"
//      (exatamente assim, com D maiúsculo) e uma transição para a
//      animação de morte que use esse trigger.
// ============================================================
public class DeathAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;

    // OnEnable corre quando o objeto é ativado: subscreve ao evento (+=).
    private void OnEnable() => Death.OnPlayerDied += PlayDeath;

    // OnDisable corre quando é desativado ou destruído: cancela a subscrição (-=).
    // É importante! Sem isto ficam subscrições "fantasma" e dá erros ao recarregar a cena.
    private void OnDisable() => Death.OnPlayerDied -= PlayDeath;

    // Este método é chamado automaticamente quando o player morre.
    private void PlayDeath()
    {
        animator.SetTrigger("Die");   // ativa o trigger "Die" no Animator
    }
}