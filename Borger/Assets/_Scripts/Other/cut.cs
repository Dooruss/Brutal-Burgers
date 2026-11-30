using UnityEngine;
using UnityEngine.Animations;

public class cut : MonoBehaviour
{
    private bool canCut = false;
    [SerializeField] private GameObject RB;
    public bool isCut = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("CuttingBoard"))
        {
            canCut = true;
        }
    }

    void Cut()
    {
        transform.DetachChildren();
        isCut = true;
    }

    private void OnMouseDown()
    {
        if (canCut)
        {
            Cut();
        }

    }
}
