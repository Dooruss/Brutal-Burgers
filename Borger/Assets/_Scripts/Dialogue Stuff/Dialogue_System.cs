using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dialogue_System : MonoBehaviour
{
    public TextMeshProUGUI DialogueText;
    public TextMeshProUGUI CharachterNameText;

    public DialogueText AllDialogue;
    public string[] DialogueLines;
    public float textSpeed;
    private int index;
    //Sprites
    [SerializeField] private Image CustomerImage;
    private bool HasCustomerImage = false;


    private void Start()
    {
        for (int i = 0; i < AllDialogue.DialogueLines.Length; i++)
        {
            DialogueLines = AllDialogue.DialogueLines;
        }
        if (CustomerImage != null) { HasCustomerImage = true; }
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
            if (HasCustomerImage) { CustomerSpriteChange(); }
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
            CustomerImage.sprite = AllDialogue.CustomerSprite[index];
        }
    }
}
