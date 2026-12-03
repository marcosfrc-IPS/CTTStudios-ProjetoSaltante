using System;
using UnityEngine;

// ============================================================
// Death
// ------------------------------------------------------------
// O QUE FAZ:
//   Deteta quando o jogador toca em algo mortal (espinhos, vazio, etc.)
//   e AVISA todos os scripts interessados através de um evento.
//   Este script não mostra tela nem toca animação: só avisa.
//
// COMO USAR:
//   1. Põe este script no PLAYER (que precisa de Collider2D e Rigidbody2D).
//   2. Cria a tag "Death" (Inspector > Tag > Add Tag...) e põe-na nos
//      objetos mortais.
//   3. Os objetos mortais precisam de um Collider2D com "Is Trigger" LIGADO.
//   4. Quem quiser reagir à morte subscreve o evento (ver DeathScreen e
//      DeathAnimation).
//   5. Ao reiniciar o nível chama Death.ResetDeath().
// ============================================================
public class Death : MonoBehaviour
{
    // Evento: lista de métodos a chamar quando o player morre.
    // "static" = acedes de qualquer script com Death.OnPlayerDied,
    // sem precisares de uma referência ao objeto.
    public static event Action OnPlayerDied;

    // Diz se o player já morreu. Qualquer script pode LER, mas só este pode ESCREVER.
    // Atenção: como é static, NÃO se repõe sozinha ao recarregar a cena.
    public static bool playerDead { get; private set; }

    // Corre quando este objeto entra num trigger.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (playerDead) return;                 // já morreu: ignora (só morre uma vez)

        if (collision.CompareTag("Death"))      // tocou em algo com a tag "Death"?
        {
            playerDead = true;
            OnPlayerDied?.Invoke();             // chama todos os subscritores.
                                                // O "?." evita erro se ninguém estiver subscrito.
        }
    }

    // Chama isto ao reiniciar o nível (ou ao carregar uma cena nova),
    // senão o jogo continua a achar que o player está morto.
    public static void ResetDeath()
    {
        playerDead = false;
    }
}