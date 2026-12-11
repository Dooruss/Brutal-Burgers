using UnityEngine;
using UnityEngine.InputSystem;

public class Grab_Bun : MonoBehaviour
{
    [SerializeField] private GameObject ItemToGrab;
    [SerializeField] private Transform GrabPoint;
    private int GrabCooldown = 0;

    private void Update()
    {
        if (GrabCooldown > 0)
        {
            GrabCooldown--;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && GrabCooldown <= 0)
        {
            Debug.Log("Player collided with bun. Spawning new bun.");
            GrabCooldown = 60; // Set cooldown to 60 frames (1 second at 60 FPS)
            SpawnBun();
        }
    }

    private void SpawnBun()
    {
        Instantiate(ItemToGrab, GrabPoint.position , ItemToGrab.transform.rotation);
    }

}