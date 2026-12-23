using System.Collections.Generic;
using UnityEngine;

public class Assemble_Burger : MonoBehaviour
{
    public List<GameObject> addedParts = new List<GameObject>();
    public float gap = 0.01f;

    private readonly HashSet<GameObject> finishedBurgers = new HashSet<GameObject>();
    // Hashset is used to prevent duplicates, since the player can add the same burger to the list multiple times

    private void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody == null) return;

        GameObject part = other.attachedRigidbody.gameObject;
        if (!part.CompareTag("Pickupable")) return;
        if (addedParts.Contains(part) || finishedBurgers.Contains(part)) return;

        if (addedParts.Count == 0)
        {
            if (part.name.Contains("ORDER_")) AddBottomBun(part);
        }
        else if (!part.name.Contains("ORDER_"))
        {
            bool isTop = part.name.IndexOf("top", System.StringComparison.OrdinalIgnoreCase) >= 0;
            // OrdinalIgnoreCase is used to check for "top" in the name, regardless of case
            Debug.Log("Added " + part.name + ", is top bun: " + isTop);
            AddIngredient(part);
            if (isTop) CompleteAssemble();
        }
    }

    private void AddBottomBun(GameObject bun)
    {
        float oldBottom = GetBounds(bun).min.y;

        Freeze(bun);
        SetPickup(bun, false);
        Straighten(bun);
        bun.transform.position += Vector3.up * (oldBottom - GetBounds(bun).min.y);

        addedParts.Add(bun);
    }

    private void AddIngredient(GameObject ingredient)
    {
        GameObject bun = addedParts[0];
        float top = GetBounds(addedParts[addedParts.Count - 1]).max.y;
        Vector3 center = GetBounds(bun).center;

        Freeze(ingredient);
        SetPickup(ingredient, false);
        Straighten(ingredient);

        Bounds b = GetBounds(ingredient);
        Vector3 target = new Vector3(center.x, top + gap + b.extents.y, center.z);
        ingredient.transform.position += target - b.center;

        ingredient.transform.SetParent(bun.transform, true);
        bun.name += ingredient.name; // the bottom bun's name changes
        addedParts.Add(ingredient);

        Destroy(ingredient.GetComponent<Rigidbody>());
    }

    private void Freeze(GameObject part)
    {
        // Let go of it first if the player is holding it
        Pickup pickup = part.GetComponent<Pickup>();
        if (pickup != null) pickup.Release();

        Rigidbody rb = part.GetComponent<Rigidbody>();
        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        rb.isKinematic = true;
    }

    private void Straighten(GameObject part)
    {
        part.transform.rotation = Quaternion.Euler(-90f, part.transform.eulerAngles.y, 0f);
    }

    private void SetPickup(GameObject part, bool value)
    {
        Pickup pickup = part.GetComponent<Pickup>();
        if (pickup != null) pickup.enabled = value;
    }

    private Bounds GetBounds(GameObject part)
    {
        Renderer own = part.GetComponent<Renderer>();
        if (own != null) return own.bounds;
        return part.GetComponentInChildren<Renderer>().bounds;
    }

    private void MakeOneCollider(GameObject burger)
    {
        Bounds total = new Bounds();
        bool first = true;

        foreach (Renderer r in burger.GetComponentsInChildren<Renderer>())
        {
            Bounds local = r.localBounds;
            for (int i = 0; i < 8; i++)
            {
                Vector3 sign = new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1);
                Vector3 corner = local.center + Vector3.Scale(local.extents, sign);
                Vector3 point = burger.transform.InverseTransformPoint(r.transform.TransformPoint(corner));

                if (first) { total = new Bounds(point, Vector3.zero); first = false; }
                else total.Encapsulate(point);
            }
        }

        foreach (Collider c in burger.GetComponentsInChildren<Collider>()) c.enabled = false;

        BoxCollider box = burger.AddComponent<BoxCollider>();
        box.center = total.center;
        box.size = total.size;
    }
    // I used Claude to make MakeOneCollider since i couldn't figure it out how to do it myself. 
    // it works like this (if i understand everything correctly:
    // 1. It creates a new Bounds object called total to hold the combined bounds of all renderers in the burger.
    // 2. It loops through each renderer in the burger and calculates the local bounds of that renderer.
    // 3. For each renderer, it calculates the 8 corners of its local bounds and transforms them into world space, then back into the burger's local space.
    // 4. It expands the total bounds to include each of these transformed corner points. Making 1 big box

    private void CompleteAssemble()
    {
        GameObject burger = addedParts[0];
        MakeOneCollider(burger);

        Rigidbody rb = burger.GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.None;
        SetPickup(burger, true);

        finishedBurgers.Add(burger);
        addedParts.Clear();
        Debug.Log("Burger assembled!");
    }
}