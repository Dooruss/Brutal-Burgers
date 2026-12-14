using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dialogue_System : MonoBehaviour
{
    public DialogueText AllDialogue;
    public TextMeshProUGUI DialogueText;
    public TextMeshProUGUI CharachterNameText;
    private string[] DialogueLines;
    public float textSpeed;
    private int index;
    //sprites
    private bool HasCustomerImage = false;
    [Header("Customer Images (PICK ONE)")]
    [SerializeField] private Image CustomerImage;
    [SerializeField] private SpriteRenderer CustomerImageSprite;


    private void Start()
    {
        for (int i = 0; i < AllDialogue.DialogueLines.Length; i++)
        {
            DialogueLines = AllDialogue.DialogueLines;
        }
        if (CustomerImage != null) { HasCustomerImage = true; CustomerImage.sprite = CustomerImageSprite.sprite; }
        else if (CustomerImageSprite != null) { HasCustomerImage = true; CustomerImageSprite.sprite = CustomerImageSprite.sprite; }
        StartDialogue();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && gameObject.activeSelf)
        {
            if (DialogueText.text == DialogueLines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                DialogueText.text = DialogueLines[index];
            }
        }
    }

    void StartDialogue()
    {
        index = 0;
        DialogueText.text = string.Empty;
        CharachterNameText.text = AllDialogue.CharachterName[index];
        if (HasCustomerImage) { CustomerSpriteChange(); }
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        foreach (char c in DialogueLines[index].ToCharArray())
        {
            DialogueText.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < DialogueLines.Length - 1)
        {
            index++;
            DialogueText.text = string.Empty;
            CharachterNameText.text = AllDialogue.CharachterName[index];
            CustomerSpriteChange();
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private void CustomerSpriteChange()
    {
        if (!CharachterNameText.text.Contains("MC"))
        {
            CustomerImageSprite.sprite = AllDialogue.CustomerSprite[index];
        }
    }
}
