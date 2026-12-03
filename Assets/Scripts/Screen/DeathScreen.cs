using System.Collections;
using UnityEngine;

// ============================================================
// DeathScreen (tela de morte)
// ------------------------------------------------------------
// O QUE FAZ:
//   Mostra o painel da tela de morte quando o player morre.
//
// COMO USAR:
//   1. Põe este script num objeto que fique SEMPRE ATIVO (ex: o Canvas).
//      Se o puseres no próprio painel, ele desativa-se com o painel
//      e deixa de ouvir o evento.
//   2. Arrasta o painel da tela de morte para o campo "Panel".
//   3. Deixa o painel DESATIVADO no início.
// ============================================================
namespace Assets.Scripts.Misc
{
    public class DeathScreen : MonoBehaviour
    {
        [SerializeField] private GameObject panel;   // painel da tela de morte

        // Subscreve ao evento quando o objeto é ativado.
        private void OnEnable() => Death.OnPlayerDied += Show;

        // Cancela a subscrição quando é desativado/destruído.
        private void OnDisable() => Death.OnPlayerDied -= Show;

        // Chamado quando o player morre: mostra o painel.
        private void Show()
        {
            panel.SetActive(true);
        }
    }
}