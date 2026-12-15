using UnityEngine;

public class CameraSwitch : MonoBehaviour
{
    [SerializeField] private Camera cameraToActivate;
    [SerializeField] private Camera cameraToDeactivate;

    private bool playerInside;
    [Tooltip("Objects to enable when the camera is switched")]
    public GameObject[] EnablingObjects;
    public bool EnableCursor;

    void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("Camera Switch Triggered");

            if (cameraToActivate != null && cameraToDeactivate != null)
            {
                cameraToActivate.enabled = true;
                cameraToDeactivate.enabled = false;
                Enable_Objects(true);
            }
        }
        else if (playerInside && Input.GetKeyDown(KeyCode.G))
        {
            Debug.Log("Camera Switch Triggered");
            if (cameraToActivate != null && cameraToDeactivate != null)
            {
                Enable_Objects(false);
                cameraToActivate.enabled = false;
                cameraToDeactivate.enabled = true;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            Debug.Log("Well ur out");
        }

        Debug.Log("Camera Switch Triggered");
        if (cameraToActivate != null && cameraToDeactivate != null)
        {
            cameraToActivate.enabled = false;
            cameraToDeactivate.enabled = true;

        }
        Enable_Objects(false);
    }

    private void Enable_Objects(bool enable)
    {
        if (EnableCursor == true)
        {
            Cursor.lockState = enable ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = enable;
        } else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (EnablingObjects == null || EnablingObjects.Length == 0) { return; }
        for (int i = 0; i < EnablingObjects.Length; i++)
        {
            EnablingObjects[i].SetActive(enable);
        }
    }
}

