using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using EzySlice;
using UnityEngine.InputSystem;

public class SliceObject : MonoBehaviour
{
    [Header("THIS SCRIPT ONLY WORKS WHEN THE OBJECT ISNT PARENTED")]
    public Transform planeDebug;
    public GameObject target;
    public Material CrossSectionMaterial;
    public float cutForce = 2000;
    

    void Start()
    {

    }
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Slice(target);
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Slice(target);
        }
    }

    public void Slice(GameObject target)
    {
        SlicedHull hull = target.Slice(planeDebug.position, planeDebug.up);

        if (hull != null)
        {
            GameObject upperHull = hull.CreateUpperHull(target, CrossSectionMaterial);
            SetupSlicedComponent(upperHull);

            GameObject lowerHull = hull.CreateLowerHull(target, CrossSectionMaterial);
            SetupSlicedComponent(lowerHull);

            Destroy(target);
        }
    }

    public void SetupSlicedComponent(GameObject slicedObject)
    {
        Rigidbody rigidBody = slicedObject.AddComponent<Rigidbody>();
        Rigidbody rigidbody = slicedObject.GetComponent<Rigidbody>();
        rigidbody.useGravity = false;
        MeshCollider collider = slicedObject.AddComponent<MeshCollider>();
        slicedObject.AddComponent<Pickup>();
        slicedObject.tag = "Pickupable";
        collider.convex = true;
        rigidBody.AddExplosionForce(cutForce, slicedObject.transform.position, 1);
    }
}