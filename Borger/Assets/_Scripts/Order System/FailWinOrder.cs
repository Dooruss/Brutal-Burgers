using UnityEngine;

public class FailWinOrder : MonoBehaviour
{
    [SerializeField] private GameObject MainCanvas;
    GameObject[] CurrentOrders;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pickupable"))
        {
            Debug.Log("Pickupable collided with the order");
            CheckIfInOrder(collision.gameObject);
        }
    }

    private void CheckIfInOrder(GameObject ObjectSentIn)
    {
        CurrentOrders = GameObject.FindGameObjectsWithTag("Order");
        // check if there even are orders
        if (CurrentOrders.Length == 0) { Debug.Log("No orders on screen"); return; }
        if (ObjectSentIn == null) { Debug.LogError("ObjectSentIn is null"); return; }
        string NameOfObject = ObjectSentIn.name;

        // if item name is same to order name than IndeedNeeded() else return 
        for (int i = 0; i < CurrentOrders.Length; i++)
        {
            if (NameOfObject == CurrentOrders[i].name) { IndeedNeeded(NameOfObject); }
        }
        

    }


    private void IndeedNeeded(string NameOfObject)
    {
        for (int i = 0; i < CurrentOrders.Length; i++)
        {
            if (CurrentOrders[i].name == NameOfObject)
            {
                Customer_Script CustomerOrder = CurrentOrders[i].GetComponent<Customer_Script>();
                CustomerOrder.DestroyOrder(true);
                Debug.Log("Object is in the order");
                return;
            }
        }
    }

}
