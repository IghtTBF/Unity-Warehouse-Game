using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{
    [SerializeField] private PlayerInputActions _inputActions;

    [SerializeField] private Transform camTransform;
    [SerializeField] private Vector3 localOffset = new Vector3(0.3f, -0.2f, 0.5f);
    [SerializeField] private Vector3 rotationOffset = Vector3.zero;
    [SerializeField] private float rotSpeed = 10f;

    [SerializeField] AudioClip button;
    [SerializeField] AudioSource audioSource;
    public Light fLight;
    private bool lightToggled = false;
    private Coroutine lightRoutine;

    void Awake()
    {
        _inputActions = new PlayerInputActions();
    }

    void OnEnable()
    {
        _inputActions.Enable();
        _inputActions.Player.Flashlight.performed += ToggleLight;
        _inputActions.Player.Flashlight.canceled += ToggleLight;
    }

    void OnDisable()
    {
        _inputActions.Player.Flashlight.performed -= ToggleLight;
        _inputActions.Player.Flashlight.canceled -= ToggleLight;
        _inputActions.Disable();
    }

    IEnumerator ToggleLightRoutine()
    {
        float duration = 0.15f;
        float time = 0f;

        float start = fLight.intensity;
        float target = lightToggled ? 0f : 100f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            fLight.intensity = Mathf.Lerp(start, target, t);

            yield return null;
        }

        fLight.intensity = target;

        lightToggled = !lightToggled;
    }

    void ToggleLight(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            if (!ctx.performed) return;

            if (lightRoutine != null)
                StopCoroutine(lightRoutine);
            
            lightRoutine = StartCoroutine(ToggleLightRoutine());

            // fLight.enabled = !fLight.enabled;
            audioSource.PlayOneShot(button, 0.1f); 
        }
    }

    void LateUpdate()
    {
        Vector3 worldOffset = camTransform.TransformDirection(localOffset);

        transform.position = camTransform.position + worldOffset;

        Quaternion targetRotation = camTransform.rotation * Quaternion.Euler(rotationOffset);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotSpeed * Time.fixedDeltaTime);
    }
}