using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using EzySlice;
using UnityEngine.InputSystem;

public class SliceObject : MonoBehaviour
{
    public Transform planeDebug;
    public GameObject target;

    void Start()
    {
    
    }
    void Update() 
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
        GameObject upperHull = hull.CreateUpperHull(target);
        GameObject lowerHull = hull.CreateLowerHull(target);
        }
    }
}