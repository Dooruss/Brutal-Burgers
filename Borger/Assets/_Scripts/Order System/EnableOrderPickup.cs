using System;
using UnityEngine;

public class EnableOrderPickup : MonoBehaviour
{
    [SerializeField] private Camera PlayerCamera;
    [SerializeField] private Camera CounterCamera;
    [SerializeField] private GameObject OrderObject;

    private void Update()
    {
        if (PlayerCamera.enabled == false && CounterCamera.enabled == true) { OrderObject.SetActive(true); Cursor.visible = true; } 
        else if (PlayerCamera.enabled == true && CounterCamera.enabled == false) { OrderObject.SetActive(false); Cursor.visible = false; }
    }
}
