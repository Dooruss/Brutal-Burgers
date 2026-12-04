using TMPro;
using TMPro.Examples;
using UnityEngine;
using static UnityEditor.Progress;

public class Crafting_Simple : MonoBehaviour
{
    public string AddedItemName;
    public TextMeshProUGUI ItemNameText;


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pickupable"))
        {
            CheckIfOrder(collision.gameObject);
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
        TESTING(Item);
    }

    private void TESTING(GameObject Item)
    {
        ItemNameText.text = Item.name;
        if (Item.name.Contains("TOP"))
        {
            Destroy(ItemNameText.gameObject);
        }
    }
}
