using UnityEngine;

// ============================================================
// ExitDoor
// ------------------------------------------------------------
// O QUE FAZ:
//   Diz se alguém está dentro desta porta de saída.
//   Funciona como a PressurePlate, mas para as portas do fim do nível.
//   Quem decide o que fazer com isso é o LevelExit.
//
// COMO USAR:
//   1. Põe este script em cada porta de saída.
//   2. O collider da porta tem de ter "Is Trigger" LIGADO quando os
//      jogadores a atravessam. Se for a mesma porta que as placas abrem,
//      isto acontece sozinho quando o DoorController a abre.
//   3. Quem entra precisa de Rigidbody2D e do script Possessable.
//   4. Lê porta.IsOccupied de outro script.
// ============================================================
public class ExitDoor : MonoBehaviour
{
    // true enquanto houver pelo menos 1 ser dentro da porta.
    public bool IsOccupied => contacts > 0;

    // Quantos seres estão dentro da porta agora.
    [SerializeField] private int contacts;

    // Alguém entrou na porta.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Só conta seres controláveis (player, morcego...).
        if (collision.TryGetComponent<Possessable>(out _))
        {
            contacts++;
        }
    }

    // Alguém saiu da porta.
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Possessable>(out _))
        {
            contacts = Mathf.Max(0, contacts - 1);
        }
    }
}