using UnityEngine;
using UnityEngine.InputSystem;

public class PickUp : MonoBehaviour
{
    [SerializeField] private InteractRay interactRayScript;

    [SerializeField] private PlayerInputActions _inputActions;
    [SerializeField] private GameObject flashlight;
    private bool _interactInput; 

    #region Input Callbacks
    void Awake()
    {
        _inputActions = new PlayerInputActions();
    }

    void OnEnable()
    {
        _inputActions.Enable();
        _inputActions.Player.Interact.performed += OnInteract;
        _inputActions.Player.Interact.canceled += OnInteract;
    }

    void OnDisable()
    {
        _inputActions.Player.Interact.performed -= OnInteract;
        _inputActions.Player.Interact.canceled -= OnInteract;
        _inputActions.Disable();
    }

    void OnInteract(InputAction.CallbackContext ctx)
    {
        _interactInput = ctx.ReadValueAsButton();
    }

    #endregion

    void Update()
    {
        if (_interactInput && interactRayScript.isHit)
        {
            gameObject.SetActive(false);
            flashlight.SetActive(true);
        }
    }
}
