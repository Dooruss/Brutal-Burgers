using UnityEngine;
using System.Collections.Generic;

public class TeethPopcorn : MonoBehaviour
{
    [Header("Tooth Spawning")]
    [SerializeField] private GameObject ToothPrefab;
    [SerializeField] private Transform ToothSpawnPoint;
    [SerializeField] private float toothRemoveDelay = 1f;
    private readonly List<GameObject> spawnedTeeth = new List<GameObject>();
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float shakeThreshold = 1f;
    [SerializeField] private Camera mainCamera;
    private bool isDragging;
    private Vector3 mouseOffset;
    private float dragDepth;
    private Vector3 previousPosition;
    private Vector3 previousMovement;
    private float shakeAmount;

    [Header("Minigame specific")]
    public int toothfallamount;
    [SerializeField] private GameObject WinScreen;

    private void Update()
    {
        if (!isDragging || mainCamera == null) return;

        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = dragDepth;

        Vector3 targetPosition = mainCamera.ScreenToWorldPoint(mousePosition) + mouseOffset;
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        Vector3 movement = transform.position - previousPosition;

        if (movement.sqrMagnitude > 0.000001f)
        {
            if (previousMovement.sqrMagnitude > 0.000001f && Vector3.Dot(movement, previousMovement) < 0f)
            {
                shakeAmount += movement.magnitude;
            }

            previousMovement = movement;
        }

        if (shakeAmount >= shakeThreshold)
        {
            LetToothFall();
            shakeAmount = 0f;
        }

        previousPosition = transform.position;
        if (toothfallamount >= 5) { WinScreen.SetActive(true); }
        else { WinScreen.SetActive(false); }
    }

    void LetToothFall()
    {
        if (toothfallamount >= 5) return; // minigame is done, no more teeth
        if (ToothPrefab == null || ToothSpawnPoint == null) return;

        GameObject tooth = Instantiate(ToothPrefab, ToothSpawnPoint.position, Quaternion.identity);
        spawnedTeeth.Add(tooth);
        toothfallamount++;

        if (toothfallamount >= 5) RemoveTeeth();
    }

    private void RemoveTeeth()
    {
        foreach (GameObject tooth in spawnedTeeth)
        {
            if (tooth != null) Destroy(tooth, toothRemoveDelay);
        }

        spawnedTeeth.Clear();
    }

    private void OnMouseDown()
    {
        if (mainCamera == null) return;
        if (toothfallamount < 5) WinScreen.SetActive(false);
        isDragging = true;
        shakeAmount = 0f;
        previousMovement = Vector3.zero;
        previousPosition = transform.position;

        Vector3 mousePosition = Input.mousePosition;
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(transform.position);
        dragDepth = screenPosition.z;
        mousePosition.z = dragDepth;

        mouseOffset = transform.position - mainCamera.ScreenToWorldPoint(mousePosition);
    }

    private void OnMouseUp()
    {
        isDragging = false;
        shakeAmount = 0f;
        //previousMovement = Vector3.zero;
    }
}
