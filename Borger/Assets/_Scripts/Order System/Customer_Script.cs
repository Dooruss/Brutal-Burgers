using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Customer_Script : MonoBehaviour, IPointerClickHandler
{
    [Header("The Image stuff")]
    [SerializeField] private GameObject Order_Block;
    public Order_Spawner Instance;
    [SerializeField] private List<Sprite> Buns = new();
    [Tooltip("Any ingredient for the burger here (sprites)")]
    [SerializeField] private Sprite[] Ingredients;
    public List<Image> Current_Orders = new();
    [SerializeField] private GameObject OrderParent;

    [Header("Loadbar / Time Stuff")]
    [SerializeField] private Image Loadbar;
    [Tooltip("Time u can take to complete the order")]
    [SerializeField] private float Base_OrderTime;
    private float OrderTime;
    [SerializeField] private int OrderValue;

    void Start()
    {
        if (OrderParent == null) { Destroy(gameObject); }
        OrderTime = Base_OrderTime;
        GetOrder();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Clicked on customer");
        Instance.PickOrder(gameObject);
    }


    #region Order Generation

    void GetOrder()
    {
        for (int i = 0; i < OrderParent.transform.childCount; i++)
        {
            if (OrderParent.transform.GetChild(i).gameObject.activeSelf == true)
            {
                Current_Orders.Add(OrderParent.transform.GetChild(i).gameObject.GetComponent<Image>());
            }
        }
        foreach (Image CurrentOrder in Current_Orders)
        {
            // Top bun
            int Max = Buns.Count;
            Current_Orders[0].sprite = Buns[1];
            Current_Orders[0].gameObject.name = Buns[0].name;
            //Toppings
            for (int i = 1; i < Current_Orders.Count - 1; i++)
            {
                int RandomTopping = UnityEngine.Random.Range(0, Ingredients.Length);
                Current_Orders[i].sprite = Ingredients[RandomTopping];
                Current_Orders[i].gameObject.name = Ingredients[RandomTopping].name;
            }
            Current_Orders[Current_Orders.Count - 1].sprite = Buns[0];
            Current_Orders[Current_Orders.Count - 1].gameObject.name = Buns[1].name;
        }
        for (int i = 0; i < Current_Orders.Count; i++)
        {
            if (Current_Orders[0] && !gameObject.name.Contains("ORDER_"))
            {
                gameObject.name = "ORDER_" + Current_Orders[i].gameObject.name;
            }
            else
            {
                gameObject.name = gameObject.name + Current_Orders[i].gameObject.name;
            }
        }
    }
    #endregion

    #region Loadbar
    void Update()
    {
        Loadbar_Updater();
    }

    void Loadbar_Updater()
    {
        OrderTime -= Time.deltaTime;
        Loadbar.fillAmount = OrderTime / Base_OrderTime;
        if (OrderTime <= 0) { LeavingCustomer(); }
    }
    #endregion

    #region Ending Order
    void LeavingCustomer()
    {
        DestroyOrder(false, null);
    }

    public void DestroyOrder(bool isServed, GameObject DestroyThis)
    {
        if (isServed)
        {
            Shifts_System Instance = FindObjectOfType<Shifts_System>();
            Instance.CurrentValue += OrderValue;
            print("YOU SERVED");
            Destroy(DestroyThis);
        }
        Destroy(Order_Block);
    }
    #endregion

}