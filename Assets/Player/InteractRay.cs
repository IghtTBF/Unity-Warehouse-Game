using UnityEngine;

public class InteractRay : MonoBehaviour
{
    public Ray camRay;
    public bool isHit;
    private LayerMask layerMask;

    void Awake()
    {
        layerMask = LayerMask.GetMask("Interactable");
    }

    void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, Mathf.Infinity, layerMask))
        {
            Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward), Color.yellow);
            isHit = true;
        }
        else
        {
            Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward), Color.white);
            isHit = false;
        }
    }
}
