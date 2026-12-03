using UnityEngine;

public class Possessable : MonoBehaviour
{
    [Header("Scripts a ligar quando controlado")]
    [SerializeField] private MonoBehaviour[] scripts;

    [Header("Estado inicial")]
    [SerializeField] private bool startPossessed = false;

    public static Possessable Current { get; private set; }
    public bool IsPossessed { get; private set; }

    private Rigidbody2D body;

    private Possessable previous;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        if (startPossessed)
        {
            Possess();
        }
        else
        {
            SetScripts(false);
        }
    }

    public void Possess()
    {
        if (Current != null && Current != this)
        {
            previous = Current;
            Current.Release();
        }

        Current = this;
        IsPossessed = true;
        SetScripts(true);
    }

    public void Release()
    {
        IsPossessed = false;
        SetScripts(false);

        if (body != null)
            body.linearVelocity = Vector2.zero;
    }

    private void SetScripts(bool value)
    {
        foreach (var script in scripts)
        {
            script.enabled = value;
        }
    }

    public void ReturnToPrevious()
    {
        if (previous != null)
        {
            previous.Possess();
        }
    }
}
