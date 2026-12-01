using System;
using UnityEngine;

public class EnableOrderPickup : MonoBehaviour
{
    [SerializeField] private Camera PlayerCamera;
    [SerializeField] private GameObject OrderObject;

    private void Update()
    {
        if (PlayerCamera.enabled == false ) { OrderObject.SetActive(true); Cursor.visible = true; } 
        else if (PlayerCamera.enabled == true) { OrderObject.SetActive(false); Cursor.visible = false; }
    }
}
