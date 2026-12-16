using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using static UnityEditor.Progress;

public class Assemble_Burger : MonoBehaviour
{
    public List<GameObject> addedParts = new List<GameObject>();

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pickupable"))
        {
            if (collision.gameObject.name.Contains("ORDER_"))
            {
                addedParts.Add(collision.gameObject); // Bottom bun
                collision.gameObject.transform.parent = this.transform;
            }
            else if (collision.gameObject.name.Contains("TOP") && addedParts.Count >= 1)
            {
                addedParts.Add(collision.gameObject); // Top bun
                CompleteAssemble();
            }
            else
            {
                if (addedParts[0] == null) return;
                AddIngredient(collision.gameObject);
            }
        }
    }

    private void AddIngredient(GameObject ingredient)
    {
        if (addedParts[0].name.Contains("ORDER_"))
        {
            addedParts[0].name = addedParts[0].name + ingredient.name;
            ingredient.transform.parent = addedParts[0].transform;
            ingredient.GetComponent<Pickup>().enabled = false;
            ingredient.GetComponent<Rigidbody>().isKinematic = true;
        }
    }

    private void CompleteAssemble()
    {
        Debug.Log("Burger assembled!");
    }


}
