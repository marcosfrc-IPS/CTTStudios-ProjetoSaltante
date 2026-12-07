using UnityEngine;
using UnityEngine.InputSystem;

public class PossessionToggle : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference toggleAction;

    private void OnEnable()
    {
        if (toggleAction == null || toggleAction.action == null) return;

        toggleAction.action.Enable();
        toggleAction.action.performed += OnToggle;
    }

    private void OnDisable()
    {
        if (toggleAction == null || toggleAction.action == null) return;

        toggleAction.action.performed -= OnToggle;
        toggleAction.action.Disable();
    }

    private void OnToggle(InputAction.CallbackContext ctx)
    {
        Possessable.ToggleLastPossession();
    }
}