using System;
using UnityEngine;

public class EnableOrderPickup : MonoBehaviour
{
    [SerializeField] private Camera PlayerCamera;
    [SerializeField] private Camera CounterCamera;
    [SerializeField] private GameObject OrderObject;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.name.Contains("Player"))
        {
            if (PlayerCamera.enabled == false && CounterCamera.enabled == true) { OrderObject.SetActive(true); Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            else if (PlayerCamera.enabled == true && CounterCamera.enabled == false) { OrderObject.SetActive(false); Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        }
        else
        {
            if (PlayerCamera.enabled == false && CounterCamera.enabled == true) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            else if (PlayerCamera.enabled == true && CounterCamera.enabled == false) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }

        }
    }
}
