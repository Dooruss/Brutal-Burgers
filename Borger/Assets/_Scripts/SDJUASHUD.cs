using UnityEngine;

public class SDJUASHUD : MonoBehaviour
{
    public GameObject apelasd;
    public GameObject WINSCREEN;
    private void Update()
    {
        if (apelasd == null)
        {
            WINSCREEN.SetActive(true);
        }
    }
}
