using UnityEngine;
using UnityEngine.InputSystem;

public class NailClipper : MonoBehaviour
{
    [SerializeField] private Transform tip;
    [SerializeField] private LayerMask nailLayer;
    [SerializeField] private float nailHeight;

    private void Update()
    {
        Camera cam = Camera.main;

        // Volg de muis
        Vector3 mouse = Mouse.current.position.ReadValue();
        mouse.z = cam.transform.position.y - nailHeight; // afstand tot de camera
        transform.position += cam.ScreenToWorldPoint(mouse) - tip.position;

        // Knip
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            foreach (Collider hit in Physics.OverlapSphere(tip.position, 0.1f, nailLayer))
                hit.GetComponent<Nail>().Clip();
        }
    }
}
