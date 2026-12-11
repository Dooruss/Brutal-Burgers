using UnityEngine;
using UnityEngine.InputSystem;

public class NailClipper : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Transform tip;           // het punt waar de mesjes zitten
    [SerializeField] private LayerMask nailLayer;     // de layer "Nail"
    [SerializeField] private float clipperHeight = 1f; // hoogte van de knipper boven de grond
    [SerializeField] private float clipRadius = 0.05f; // hoe groot het knipgebied is

    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
        Cursor.visible = false; 
    }

    private void Update()
    {
        MoveToMouse();

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Clip();
        }
    }

    private void MoveToMouse()
    {
        // Lijn van de camera door de muis de wereld in
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());

        // Onzichtbaar vlak op de hoogte van de knipper
        Plane plane = new Plane(Vector3.up, new Vector3(0f, clipperHeight, 0f));

        // Waar raakt de lijn het vlak?
        if (plane.Raycast(ray, out float distance))
        {
            Vector3 target = ray.GetPoint(distance);

            // Verschuif de knipper zodat de Tip op die plek zit
            transform.position += target - tip.position;
        }
    }

    // Kijk of er een nagel in het knipgebied zit en knip die
    private void Clip()
    {
        Collider[] hits = Physics.OverlapSphere(
            tip.position,
            clipRadius,
            nailLayer,
            QueryTriggerInteraction.Collide); // Collide, want de nagel-colliders zijn triggers

        foreach (Collider hit in hits)
        {
            Nail nail = hit.GetComponent<Nail>();

            if (nail != null)
            {
                nail.Clip();
            }
        }
    }

    // Laat het knipgebied zien in de Scene view
    private void OnDrawGizmosSelected()
    {
        if (tip == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(tip.position, clipRadius);
    }
}