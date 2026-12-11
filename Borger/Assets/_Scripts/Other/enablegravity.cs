using UnityEngine;

public class enablegravity : MonoBehaviour
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Rigidbody>().useGravity = false;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (FindAnyObjectByType<cut>().isCut == true)
        {
            GetComponent<Rigidbody>().useGravity = true;
        }
    }
}
