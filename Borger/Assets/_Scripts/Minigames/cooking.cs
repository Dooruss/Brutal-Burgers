using System;
using UnityEngine;
using UnityEngine.UI;
public class cooking : MonoBehaviour
{
    [SerializeField] private bool isCooked = false;
    [SerializeField] float current = 0;
    [SerializeField] float target = 5;
    float progress => current / target;

    [SerializeField] Image progressBar;
    GameObject Player;

    private void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Stove") && !isCooked)
        {
            current += Time.deltaTime;
            if (current >= target)
            {
                Debug.Log(current);
                isCooked = true;
                gameObject.name = "_Meat";
                Debug.Log("Cooked!");
            }
        }

    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Stove") && !isCooked)
        {
            float progress = current / target;
            progressBar.fillAmount = progress;
            current += Time.deltaTime;
            if (current >= target)
            {
                Debug.Log(current);
                isCooked = true;
                gameObject.name = "Meat_";
                Debug.Log("Cooked!");
            }
        }
    }
    private void Update()
    {
        progressBar.gameObject.transform.parent.LookAt(Player.transform);
    }

    private void OnTriggerExit(Collider other)
    {
        if (isCooked)
        {
            progressBar.transform.parent.gameObject.SetActive(false);
        }
    }
}