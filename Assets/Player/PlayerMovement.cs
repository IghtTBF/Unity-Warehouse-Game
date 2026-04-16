using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    #region Fields
    [Header("Movement Variables")]
    [SerializeField] private StaminaScript staminaScript;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float sprintSpeed = 15f;
    [SerializeField] private float crouchSpeed = 2.5f;
    [SerializeField] private float lookSpeed = 0.1f;
    [SerializeField] private float jumpHeight = 15f;
    [SerializeField] private float gravity = -9.81f;
    private float targetMoveSpeed = 0f;
    private bool isExhausted;

    [Header("Accel & Decel")]
    [SerializeField] float acceleration = 10f;
    [SerializeField] float deceleration = 15f;
    private Vector3 targetVelocity;

    [Header("Camera Properties")]
    [SerializeField] private Transform camTransform;
    [SerializeField] private Camera playerCam;
    private Vector3 offset = new Vector3(0,0.75f,0);
    private float _verticalRotation = 0f;
    private float _horizontalRotation = 0f;
    private float walkFOV;
    private float sprintFOV = 110.0f;
    private float crouchFOV = 45f;

    [Header("Audio")]
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private AudioClip[] jumpClips;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private float stepRate = 0.5f;
    [SerializeField] private float walkStepRate = 0.0f;
    [SerializeField] private float sprintStepRate = 0.3f;
    [SerializeField] private float crouchStepRate = 0.7f;
    [SerializeField] private float jumpRate = 0.5f;
    private float stepTimer = 0f;
    private float jumpTimer = 0f;

    [Header("Character Controller")]
    private CharacterController cc;
    private Vector3 velocity;
    private CapsuleCollider capCollider;
    private float startingHeight;
    public bool isCrouching;

    [Header("Input Actions")]
    private PlayerInputActions _inputActions;
    private bool _sprintInput;
    private bool _jumpInput;
    private bool _crouchInput;
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    #endregion

    #region Unity Callbacks
    private void Awake()
    {
        _inputActions = new PlayerInputActions();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        _inputActions.Enable();
        _inputActions.Player.Move.performed += OnMove;
        _inputActions.Player.Move.canceled += OnMove;
        _inputActions.Player.Look.performed += OnLook;
        _inputActions.Player.Look.canceled += OnLook;
        _inputActions.Player.Sprint.performed += OnSprint;
        _inputActions.Player.Sprint.canceled += OnSprint;
        _inputActions.Player.Jump.performed += OnJump;
        _inputActions.Player.Jump.canceled += OnJump;
        _inputActions.Player.Crouch.performed += OnCrouch;
        _inputActions.Player.Crouch.canceled += OnCrouch;
    }

    private void OnDisable() 
    {
        _inputActions.Player.Move.performed -= OnMove;
        _inputActions.Player.Move.canceled -= OnMove;
        _inputActions.Player.Look.performed -= OnLook;
        _inputActions.Player.Look.canceled -= OnLook;
        _inputActions.Player.Sprint.performed -= OnSprint;
        _inputActions.Player.Sprint.canceled -= OnSprint;
        _inputActions.Player.Jump.performed -= OnJump;
        _inputActions.Player.Jump.canceled -= OnJump;
        _inputActions.Player.Crouch.performed -= OnCrouch;
        _inputActions.Player.Crouch.canceled -= OnCrouch;
        _inputActions.Disable();
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        _moveInput = ctx.ReadValue<Vector2>();
    }

    private void OnLook(InputAction.CallbackContext ctx)
    {
        _lookInput = ctx.ReadValue<Vector2>();
    }

    private void OnSprint(InputAction.CallbackContext ctx)
    {
        _sprintInput = ctx.ReadValueAsButton();
    }

    private void OnJump(InputAction.CallbackContext ctx)
    {
        _jumpInput = ctx.ReadValueAsButton();
    }

    private void OnCrouch(InputAction.CallbackContext ctx)
    {
        _crouchInput = ctx.ReadValueAsButton();
    }
    
    private void Start() 
    {
        cc = GetComponent<CharacterController>();
        capCollider = GetComponent<CapsuleCollider>();

        targetMoveSpeed = moveSpeed;
        walkFOV = playerCam.fieldOfView;
        walkStepRate = stepRate;
        startingHeight = capCollider.height;
    }

    private void FootstepHandling()
    {
        if (cc.velocity.magnitude < 1f) return;

        stepTimer -= Time.deltaTime;
        if (stepTimer <= 0f)
        {
            PlayRandomFootstep();
            stepTimer = walkStepRate;
        }
    }

    private void LateUpdate()
    {
        if (_moveInput.sqrMagnitude > 0f && !isCrouching)
        {
            float targetFOV = (_sprintInput && !staminaScript.isExhausted) ? sprintFOV : walkFOV;
            playerCam.fieldOfView = Mathf.Lerp(playerCam.fieldOfView, targetFOV, 5f * Time.deltaTime);
        }
        else
        {
            playerCam.fieldOfView = Mathf.Lerp(playerCam.fieldOfView, walkFOV, 5f * Time.deltaTime);
        }

        _horizontalRotation += _lookInput.x * lookSpeed;
        _verticalRotation -= _lookInput.y * lookSpeed;
        _verticalRotation = Mathf.Clamp(_verticalRotation, -90f, 90f);
        camTransform.rotation = Quaternion.Euler(_verticalRotation, _horizontalRotation, 0f);
        camTransform.position = Vector3.Lerp(camTransform.position, transform.position + offset, 10f * Time.deltaTime);
    }

    private void Update() 
    {
        if (cc.isGrounded && _jumpInput)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            jumpTimer -= Time.deltaTime;
            if (jumpTimer <= 0f)
            {
                PlayRandomJump();
                jumpTimer = jumpRate;
            }
        }

        if (cc.isGrounded && velocity.y < 0)
        {
            velocity.y = -0.1f;
        }
        velocity.y += gravity * Time.deltaTime;

        if (_crouchInput)
        {
            isCrouching = true;
            moveSpeed = crouchSpeed;
            walkStepRate = crouchStepRate;
            playerCam.fieldOfView = Mathf.Lerp(playerCam.fieldOfView, crouchFOV, acceleration * Time.deltaTime);
            capCollider.height = Mathf.Lerp(capCollider.height, 1f, 15f * Time.deltaTime);
            cc.height = Mathf.Lerp(cc.height, 1f, 15f * Time.deltaTime);
        }
        else if (_sprintInput && !staminaScript.isExhausted)
        {
            isCrouching = false;
            moveSpeed = sprintSpeed;
            walkStepRate = sprintStepRate;
            capCollider.height = Mathf.Lerp(capCollider.height, startingHeight, 15f * Time.deltaTime);
            cc.height = Mathf.Lerp(cc.height, startingHeight, 15f * Time.deltaTime);
        }
        else
        {
            isCrouching = false;
            moveSpeed = targetMoveSpeed;
            walkStepRate = stepRate;
            capCollider.height = Mathf.Lerp(capCollider.height, startingHeight, 15f * Time.deltaTime);
            cc.height = Mathf.Lerp(cc.height, startingHeight, 15f * Time.deltaTime);
        }

        Vector3 camForward = new Vector3(camTransform.forward.x, 0f, camTransform.forward.z).normalized;
        Vector3 camRight = new Vector3(camTransform.right.x, 0f, camTransform.right.z).normalized;

        Vector3 movement = camRight * _moveInput.x + velocity + camForward * _moveInput.y;
        Vector3 currentVelocity = movement * moveSpeed;

        float rate = (currentVelocity == Vector3.zero) ? deceleration : acceleration;
        targetVelocity = Vector3.Lerp(targetVelocity, currentVelocity, rate * Time.deltaTime);

        cc.Move(targetVelocity * Time.deltaTime);

        FootstepHandling();
    }

    private void PlayRandomJump()
    {
        if (jumpClips.Length == 0) return;
            AudioClip clip = jumpClips[Random.Range(0, jumpClips.Length)];
            audioSource.PlayOneShot(clip);
    }

    private void PlayRandomFootstep()
    {
        if (footstepClips.Length == 0) return;
        AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
        audioSource.PlayOneShot(clip, 0.25f);
    }
    #endregion
}
