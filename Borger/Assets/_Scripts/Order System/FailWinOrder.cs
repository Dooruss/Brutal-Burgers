using UnityEngine;

public class FailWinOrder : MonoBehaviour
{
    [SerializeField] private GameObject MainCanvas;
    GameObject[] CurrentOrders;
    private string NameOfObject;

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
        NameOfObject = ObjectSentIn.name;

        // if item name is same to order name than IndeedNeeded() else return 
        for (int i = 0; i < CurrentOrders.Length; i++)
        {
            if (NameOfObject == CurrentOrders[i].name) {
                Customer_Script CustomerOrder = CurrentOrders[i].GetComponent<Customer_Script>();
                IndeedNeeded(CustomerOrder , ObjectSentIn); 
            }
        }
    }


    private void IndeedNeeded(Customer_Script CustomerOrder, GameObject ObjectSentIn)
    {
        CustomerOrder.DestroyOrder(true, ObjectSentIn);
        Debug.Log("Object is in succesfully served");
        return;
    }

}
