using UnityEngine;
using UnityEngine.InputSystem;

// Script TEMPORÁRIO de diagnóstico. Põe-no em cada player, corre o nível 6,
// carrega em A/D (ou nas teclas de andar) e copia o que aparece na Console.
// Apaga-o depois de resolver o problema.
public class PlayerDebug : MonoBehaviour
{
    private Rigidbody2D rb;
    private Possessable possessable;
    private float timer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        possessable = GetComponent<Possessable>();
    }

    private void Update()
    {
        timer += Time.unscaledDeltaTime;
        if (timer < 1f) return;   // escreve 1 vez por segundo
        timer = 0f;

        string s = "[DEBUG " + name + "]\n";
        s += "timeScale=" + Time.timeScale;
        s += " | ativo=" + gameObject.activeInHierarchy;
        s += " | pai=" + (transform.parent != null ? transform.parent.name : "nenhum");
        s += " | posicao=" + transform.position + "\n";

        if (rb != null)
        {
            s += "Rigidbody2D: tipo=" + rb.bodyType + " | simulated=" + rb.simulated +
                 " | velocidade=" + rb.linearVelocity + " | gravityScale=" + rb.gravityScale +
                 " | constraints=" + rb.constraints + "\n";
        }
        else
        {
            s += "SEM Rigidbody2D\n";
        }

        if (possessable != null)
            s += "Possessable.IsPossessed=" + possessable.IsPossessed + "\n";

        Keyboard k = Keyboard.current;
        if (k != null)
        {
            s += "Teclas: A=" + k.aKey.isPressed + " D=" + k.dKey.isPressed +
                 " Esq=" + k.leftArrowKey.isPressed + " Dir=" + k.rightArrowKey.isPressed + "\n";
        }

        s += "Scripts:";
        foreach (MonoBehaviour mb in GetComponents<MonoBehaviour>())
        {
            if (mb == null) { s += "\n  (script em falta)"; continue; }
            s += "\n  " + mb.GetType().Name + " ligado=" + mb.enabled;
        }

        Debug.Log(s, this);
    }
}
