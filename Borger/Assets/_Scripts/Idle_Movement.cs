using UnityEngine;
public class Object_Movement : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] private bool Rotation;
    [SerializeField] private Vector3 RotationVector;
    [Header("Movement Bools")]
    [SerializeField] private bool TakeParentPos;
    [SerializeField] private bool MovingVerticle;
    [SerializeField] private bool MovingHorizontal;
    [SerializeField] private bool MovingDepth;
    [Header("Movement Weights")]
    [SerializeField] private float VerMovementWeight = 2;
    [SerializeField] private float HorzMovementWeight = 2;
    [SerializeField] private float DeptMovementWeight = 2;
    [Header("Movement Speeds")]
    [SerializeField] private float HorzSpeed = 0;
    [SerializeField] private float VertSpeed = 0;
    [SerializeField] private float DepthSpeed = 0;
    Vector3 pos;

    private void Awake()
    {
        pos.x = transform.position.x;
        pos.y = transform.position.y;
        pos.z = transform.position.z;
    }
    private void Update()
    {
        // Rotation
        if (Rotation == true) { transform.Rotate(RotationVector); }
        //Movement
        if (MovingVerticle == true) { MovingObjectVert(); }
        if (MovingHorizontal) { MovingObjectHori(); }
        if (MovingDepth == true) { MovingObjectDepth(); }
    }
    void MovingObjectVert()
    {
        if (TakeParentPos == true) { pos = transform.parent.position; }
        transform.position = new Vector3(pos.x, pos.y + Mathf.Cos(Time.time * VertSpeed) * VerMovementWeight, pos.z);
    }

    void MovingObjectHori()
    {
        if (TakeParentPos == true) { pos = transform.parent.position; }
        transform.position = new Vector3(pos.x + Mathf.Cos(Time.time * HorzSpeed) * HorzMovementWeight, pos.y, pos.z);
    }

    void MovingObjectDepth()
    {
        if (TakeParentPos == true) { pos = transform.parent.position; }
        transform.position = new Vector3(pos.x, pos.y, pos.z + Mathf.Cos(Time.time * DepthSpeed) * DeptMovementWeight);
    }
}