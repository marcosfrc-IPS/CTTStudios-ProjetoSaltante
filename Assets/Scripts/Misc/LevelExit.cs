using UnityEngine;
using UnityEngine.Events;

// ============================================================
// LevelExit
// ------------------------------------------------------------
// O QUE FAZ:
//   Quando os DOIS jogadores estão cada um na sua porta de saída,
//   dispara uma ação (mudar de nível / chamar a loading screen).
//   Só dispara UMA vez.
//
// COMO USAR:
//   1. Põe este script num objeto vazio (ex: "LevelManager").
//   2. Arrasta as duas portas de saída (com ExitDoor) para "Door A" e "Door B".
//   3. Em "On Both In Doors ()" (aparece no Inspector como a lista de um
//      botão) clica no + , arrasta o objeto da tua loading screen e
//      escolhe o método dela que carrega a cena.
//
// ALTERNATIVA SEM UnityEvent:
//   Descomenta as linhas de loadingScreen e chama o método do teu
//   script diretamente. O nome do script e do método têm de ser os teus.
// ============================================================
public class LevelExit : MonoBehaviour
{
    [SerializeField] private ExitDoor doorA;   // primeira porta de saída
    [SerializeField] private ExitDoor doorB;   // segunda porta de saída

    // Lista de ações configurada no Inspector, executada quando os dois chegam.
    [SerializeField] private UnityEvent onBothInDoors;

    //[SerializeField] private LoadingScreen loadingScreen;

    private bool triggered;   // evita disparar mais do que uma vez

    private void Update()
    {
        if (triggered) return;   // já disparou: não faz mais nada

        // As duas portas têm de estar ocupadas ao mesmo tempo.
        if (doorA.IsOccupied && doorB.IsOccupied)
        {
            triggered = true;            // marca já, para não repetir
            onBothInDoors.Invoke();      // executa as ações ligadas no Inspector

            //loadingScreen.LoadScene(nextSceneName);
        }
    }
}