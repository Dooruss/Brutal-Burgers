using TMPro.Examples;
using UnityEngine;

public class Crafting_Simple : MonoBehaviour
{
    public string AddedItemName;


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pickupable"))
        {
            if (!collision.gameObject.name.Contains(AddedItemName))
            {
                CheckIfOrder(collision.gameObject);
            }
        }
    }

    private void CheckIfOrder(GameObject Item)
    {
        if (Item.name.Contains("ORDER_"))
        {
            Item.name = Item.name + AddedItemName;
        } else
        {
            Item.name = "ORDER_" + AddedItemName;
        }
    }
}
