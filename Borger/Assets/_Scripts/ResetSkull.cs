using UnityEngine;

public class ResetSkull : MonoBehaviour
{
    [SerializeField]private GameObject skull;
    [SerializeField] private GameObject[] TurntheseOff;

    void Update()
    {
        if (!skull.activeSelf)
        {
         for (int i = 0; i < TurntheseOff.Length; i++)
            {
                TurntheseOff[i].SetActive(false);
            }
         skull.GetComponent<TeethPopcorn>().toothfallamount = 0;
        }
    }
}
