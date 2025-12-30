using Cinemachine.Utility;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BonusInput : MonoBehaviour
{
    [SerializeField] float RotationLimit;
    [SerializeField] float Force;
    private Rigidbody MazeRB;
    private Vector2 RotateDirection;
    private float AngleZ;
    private float AngleX;
    
    private void Start()
    {
        MazeRB = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        AngleZ = transform.rotation.eulerAngles.z;
        Debug.Log(AngleZ);
        AngleX = transform.eulerAngles.x;
        if(AngleZ > 180)
        {
            AngleZ -= 360;
        }
        if(AngleX > 180)
        {
            AngleX -= 360;
        }
        if(Mathf.Abs(AngleZ) >= RotationLimit)
        {
            //MazeRB.angularVelocity = Vector3.zero;
            AngleZ = RotationLimit;
        }
        if (Mathf.Abs(AngleX) >= RotationLimit)
        {
            //MazeRB.angularVelocity = Vector3.zero;
        }

    }
    private void FixedUpdate()
    {
        if (Input.touchCount > 0)
        {
            RotateDirection = Input.GetTouch(0).deltaPosition;
            MazeRB.constraints &= ~(RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ); // Разморозить
            MazeRB.AddTorque(-RotateDirection.y*Force, 0, -RotateDirection.x*Force);
        }
        else
            // Через некоторое время или когда скорость упадет:
            MazeRB.constraints |= RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezeRotationX;
    }
}
