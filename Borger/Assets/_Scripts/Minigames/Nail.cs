using UnityEngine;

public class Nail : MonoBehaviour
{
    [Header("Instellingen")]
    [SerializeField] private GameObject nailPiecePrefab; // het stukje dat valt
    [SerializeField] private GameObject nailVisual;      // optioneel: het zichtbare stukje nagel dat verdwijnt
    [SerializeField] private float popForce = 0.5f;      // kleine sprong bij het knippen

    private bool isClipped = false;

    public void Clip()
    {
        // Een nagel kan maar één keer geknipt worden
        if (isClipped) return;
        isClipped = true;

        // Maak een nagelstukje op de plek van de nagel
        GameObject piece = Instantiate(nailPiecePrefab, transform.position, transform.rotation);

        // Geef het stukje een kleine duw omhoog en opzij
        Rigidbody rb = piece.GetComponent<Rigidbody>();
        Vector3 randomDirection = new Vector3(Random.Range(-1f, 1f), 1f, Random.Range(-1f, 1f));
        rb.AddForce(randomDirection * popForce, ForceMode.Impulse);

        // Verberg het stuk nagel op de hand (als je dat hebt ingevuld)
        if (nailVisual != null)
        {
            nailVisual.SetActive(false);
        }

        // Zet de collider uit
        GetComponent<Collider>().enabled = false;
    }
}