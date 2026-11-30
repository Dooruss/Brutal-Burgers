using System;
using System.Collections.Generic;
using UnityEngine;

public class Order_Spawner : MonoBehaviour
{
    [Header("Spawning Information")]
    [SerializeField] private List<GameObject> CustomerModels = new List<GameObject>();
    public List<GameObject> CurrentCustomers = new List<GameObject>();
    [SerializeField] private GameObject Canvas;

    [Header("Cooldowns & max")]
    [SerializeField] private int MaxCustomers = 3;
    [SerializeField] public float baseCooldown = 20;
    private float SpawnCooldown = 1f;
    private float CooldownMultiplier = 1;
    Order_Spawner Instance;

    [Header("Current Order on Screen")]
    [SerializeField] private GameObject MainCanvas;
    [SerializeField] private GameObject[] OrderOptions;

    private void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Update()
    {
        SpawnCooldown -= Time.deltaTime;
        if (SpawnCooldown <= 0 && CurrentCustomers.Count != MaxCustomers) { SpawnCustomer(); }
        RemoveExCustomers();
        checkOverlap();
    }

    #region Picking A order 

    public void PickOrder()
    {
        // If order clicked find the order and remove it from the list of orders on screen , figure out if it has 1 2 or 3 items and then 
        // use Orderoptions 0 to 2 (0 is 1 topping , 1 is 2 toppings etc) to put the order on the screen and then remove it from the list of orders on screen

        if (CurrentCustomers.Count > 0)
        {
            Cursor.visible = true;
            GameObject CurrentCustomer = CurrentCustomers[0];
            Customer_Script CustomerOrder = CurrentCustomer.GetComponent<Customer_Script>();
            int OrderSize = CustomerOrder.Current_Orders.Count;
            GameObject OrderToDisplay = OrderOptions[OrderSize - 1];
            OrderToDisplay.SetActive(true);
            // Remove the order from the list of orders on screen
            CurrentCustomers.RemoveAt(0);
            Destroy(CurrentCustomer);
        }
    }

    #endregion

    #region Spawning Customers
    void SpawnCustomer()
    {
        int TheCustomerIndex;
        TheCustomerIndex = UnityEngine.Random.Range(0, CustomerModels.Count);
        GameObject SpawningCustomer = Instantiate(CustomerModels[TheCustomerIndex], Canvas.transform);
        SpawnCooldown = baseCooldown * CooldownMultiplier;
        CurrentCustomers.Add(SpawningCustomer);
    }

    void checkOverlap()
    {
        for (var i = CurrentCustomers.Count - 1; i > -1; i--)
        {
            if (i > 0)
            {
                CurrentCustomers[i].transform.position = new Vector3(CurrentCustomers[0].transform.position.x - 1000 * i,
                    Canvas.transform.position.y - Canvas.transform.lossyScale.y / 2, 0);
            }
            else
            {
                CurrentCustomers[i].transform.position = new Vector3(transform.position.x + Canvas.transform.lossyScale.x / 2,
                    Canvas.transform.position.y - Canvas.transform.lossyScale.y / 2, 0);
            }
        }
    }

    #endregion

    #region removing Customers
    //All customers
    public void ClearCustomers()
    {
        for (int i = 0; i < CurrentCustomers.Count; i++)
        {
            Destroy(CurrentCustomers[i]);
        }
    }
    // Removes null customers from the list
    void RemoveExCustomers()
    {
        for (var i = CurrentCustomers.Count - 1; i > -1; i--)
        {
            if (CurrentCustomers[i] == null) { CurrentCustomers.RemoveAt(i); }
            ;
        }
    }

    #endregion
}