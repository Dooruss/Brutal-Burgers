using UnityEngine;
using UnityEngine.Rendering;

public class Show_Keybind : MonoBehaviour
{
    [SerializeField] private GameObject KeybindUI;
    [SerializeField] private GameObject Player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            KeybindUI.SetActive(true);
            KeybindUI.transform.LookAt(Player.transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        KeybindUI.SetActive(false);
    }

    private void OnTriggerStay(Collider other)
    {
        KeybindUI.transform.LookAt(Player.transform);
        if (other.CompareTag("Player"))
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                KeybindUI.SetActive(false);
            }
        }
    }

}
