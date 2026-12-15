using UnityEngine;

[CreateAssetMenu(fileName = "DialogueText", menuName = "Scriptable Objects/DialogueText")]
public class DialogueText : ScriptableObject
{
    public string[] DialogueLines;
    public string[] CharachterName;
    public Sprite[] CustomerSprite;
    public Sprite[] NamePlateSprite;
    public Sprite[] CharachterPaperSprite;
}