using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class StaminaScript : MonoBehaviour
{

    [SerializeField] private PlayerInputActions _inputActions;
    private PlayerMovement playerMovementScript;
    private bool sprinting;

    public Slider staminaSlider;
    public float maxStamina = 100f;
    public float currentStamina;

    public float drainRate = 20f;
    public float regenRate = 15f;

    public float exhaustedThreshold = 25f;
    public bool isExhausted = false;
    private bool isCurrentlyCrouching;

    [SerializeField] private AudioClip panting;
    [SerializeField] private AudioSource audioSource;

    #region Input Callbacks
    void Awake()
    {
        _inputActions = new PlayerInputActions();
    }

    void OnEnable()
    {
        _inputActions.Enable();
        _inputActions.Player.Sprint.performed += OnSprint;
        _inputActions.Player.Sprint.canceled += OnSprint;
    }

    void OnDisable()
    {
        _inputActions.Player.Sprint.performed -= OnSprint;
        _inputActions.Player.Sprint.canceled -= OnSprint;
        _inputActions.Disable();
    }


    void OnSprint(InputAction.CallbackContext ctx)
    {
        sprinting = ctx.ReadValueAsButton();
    }
    #endregion

    void Start()
    {
        playerMovementScript = GetComponent<PlayerMovement>();

        currentStamina = maxStamina;
        staminaSlider.maxValue = maxStamina;

        // audioSource.volume = 5f;
    }

    void Update()
    {
        if (isExhausted && currentStamina >= exhaustedThreshold && !sprinting)
        {
            isExhausted = false;
        }

        if (sprinting && currentStamina > 0 && !isExhausted && !playerMovementScript.isCrouching)
        {
            ConsumeStamina(drainRate * Time.deltaTime);
        }
        else if (currentStamina < maxStamina)
        {
            RegenerateStamina(regenRate * Time.deltaTime);
        }

        staminaSlider.value = currentStamina;
    }

    void ConsumeStamina(float amount)
    {
        currentStamina -= amount;
        if (currentStamina < 0)
        {
            currentStamina = 0;
            isExhausted = true;

            audioSource.PlayOneShot(panting, 1f);
        }
    }

    void RegenerateStamina(float amount)
    {
        currentStamina += amount;
        if (currentStamina > maxStamina)
        {
            currentStamina = maxStamina;
        }
    }
}
