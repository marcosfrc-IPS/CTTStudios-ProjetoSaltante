using System.Collections.Generic;
using UnityEngine;

public class Possessable : MonoBehaviour
{
    [Header("Scripts a ligar quando controlado")]
    [SerializeField] private MonoBehaviour[] scripts;

    [Header("Estado inicial")]
    [SerializeField] private bool startPossessed = false;   // marca nos 2 players

    // Lista de todos os seres que estão a ser controlados neste momento.
    // É static: partilhada por todos os Possessable.
    private static readonly List<Possessable> active = new List<Possessable>();

    // O ser possuído mais recentemente com Possess() (ex: o morcego).
    // Fica null enquanto só os players estão ativos.
    public static Possessable Current { get; private set; }

    // O último ser possuído com Possess() (o morcego).
    // Não é limpo ao sair, para podermos voltar a possuí-lo.
    public static Possessable Last { get; private set; }

    public bool IsPossessed { get; private set; }

    // Quem estava ativo antes de eu ser possuído (para poder voltar).
    private List<Possessable> previousGroup = new List<Possessable>();

    private Rigidbody2D body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        if (startPossessed)
        {
            Activate();
        }
        else
        {
            SetScripts(false);   // começa "adormecido"
        }
    }

    // Se este objeto for destruído, tira-o da lista para não ficar lixo lá.
    private void OnDestroy()
    {
        active.Remove(this);
        if (Current == this) Current = null;
        if (Last == this) Last = null;
    }

    // Se há um ser possuído, sai dele. Se não, volta a possuir o último.
    public static void ToggleLastPossession()
    {
        if (Current != null)
        {
            Current.ReturnToPrevious();
        }
        else if (Last != null)
        {
            Last.Possess();
        }
    }

    // Possuir este ser: larga TODOS os que estavam ativos e passa a ser este.
    public void Possess()
    {
        if (Current == this) return;   // já está possuído: não apagar o previousGroup

        previousGroup = new List<Possessable>(active);
        previousGroup.Remove(this);

        foreach (Possessable p in previousGroup)
        {
            p.Release();
        }

        Current = this;
        Last = this;
        Activate();
    }

    // Larga este ser e volta a ativar os que estavam antes (os players).
    public void ReturnToPrevious()
    {
        if (previousGroup.Count == 0) return;

        List<Possessable> group = new List<Possessable>(previousGroup);
        previousGroup.Clear();

        Release();
        Current = null;

        foreach (Possessable p in group)
        {
            p.Activate();
        }
    }

    // Liga os scripts deste ser e regista-o como ativo.
    private void Activate()
    {
        if (!active.Contains(this))
        {
            active.Add(this);
        }

        IsPossessed = true;
        SetScripts(true);
    }

    // Desliga os scripts deste ser: deixa de responder ao input.
    public void Release()
    {
        active.Remove(this);
        IsPossessed = false;
        SetScripts(false);

        // Pára só na horizontal; na vertical a gravidade continua a atuar.
        if (body != null)
        {
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
        }
    }

    private void SetScripts(bool value)
    {
        foreach (MonoBehaviour script in scripts)
        {
            if (script != null)
            {
                script.enabled = value;
            }
        }
    }
}