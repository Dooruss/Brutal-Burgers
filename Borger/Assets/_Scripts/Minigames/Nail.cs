using UnityEngine;

public class Nail : MonoBehaviour
{
    [SerializeField] private GameObject longNailPart;
    [SerializeField] private GameObject piecePrefab;

    public void Clip()
    {
        Instantiate(piecePrefab, longNailPart.transform.position, longNailPart.transform.rotation);
        longNailPart.SetActive(false);
        GetComponent<Collider>().enabled = false;
    }
}