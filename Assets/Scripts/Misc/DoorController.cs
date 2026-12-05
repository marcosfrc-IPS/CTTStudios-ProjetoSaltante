using Assets.Scripts.Misc;
using UnityEngine;

// ============================================================
// DoorController
// ------------------------------------------------------------
// O QUE FAZ:
//   Abre as portas quando as DUAS placas estão pisadas ao mesmo tempo
//   e fecha-as assim que uma delas deixa de estar.
//   "Abrir" = ligar o Is Trigger do collider da porta (fica atravessável).
//   "Fechar" = desligar o Is Trigger (fica sólida).
//
// COMO USAR:
//   1. Põe este script num objeto vazio (ex: "PuzzleManager").
//   2. Arrasta as duas placas para "Plate A" e "Plate B".
//   3. Em "Doors" define o tamanho e arrasta o Collider2D de cada porta.
//   4. As portas começam fechadas (Is Trigger desligado).
//   5. Como "isTrigger" não muda o aspeto, convém trocar também o sprite
//      ou a cor da porta em SetDoors para o jogador perceber que abriu.
// ============================================================
public class DoorController : MonoBehaviour
{
    [SerializeField] private PressurePlate plateA;    // primeira placa
    [SerializeField] private PressurePlate plateB;    // segunda placa
    [SerializeField] private Collider2D[] doors;      // colliders das portas a abrir

    [SerializeField] private bool stayOpen = true; // depois de abrir, não volta a fechar

    private bool doorsOpen;   // estado atual, para só mudar quando há alteração

    // Garante que o jogo começa com as portas fechadas.
    private void Start()
    {
        SetDoors(false);
    }

    // A cada frame verifica se as duas placas estão pisadas.
    private void Update()
    {
        if (stayOpen && doorsOpen) return;

        bool bothPressed = plateA.IsPressed && plateB.IsPressed;

        // Só mexe nos colliders quando o estado muda (e não a cada frame).
        if (bothPressed != doorsOpen)
        {
            SetDoors(bothPressed);
        }
    }

    // open = true  -> portas atravessáveis (isTrigger ligado)
    // open = false -> portas sólidas (isTrigger desligado)
    private void SetDoors(bool open)
    {
        doorsOpen = open;

        // Anima as duas placas ao mesmo tempo, só quando as duas estão pisadas
        if (plateA != null) plateA.SetActiveVisual(open);
        if (plateB != null) plateB.SetActiveVisual(open);

        foreach (Collider2D door in doors)
        {
            door.isTrigger = open;
        }
    }
}