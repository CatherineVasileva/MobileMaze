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
    private float torqueZ;
    private float torqueX;
    
    private void Start()
    {
        MazeRB = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        AngleZ = NormalizeAngle(transform.eulerAngles.z);
        AngleX = NormalizeAngle(transform.eulerAngles.x);

        torqueZ = -RotateDirection.x * Force;
        torqueX = RotateDirection.y * Force;

        
        if (Input.touchCount > 0)
        {
            RotateDirection = Input.GetTouch(0).deltaPosition;
            MazeRB.constraints &= ~(RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ); // Разморозить

            if (AngleZ >= RotationLimit && torqueZ >= 0 || AngleZ <= -RotationLimit && torqueZ <= 0)
            {
                MazeRB.angularVelocity = Vector3.zero;
            }

            if (AngleX >= RotationLimit && torqueX >=0 || AngleX <= -RotationLimit && torqueX <=0)
            {
                MazeRB.angularVelocity = Vector3.zero;
            }

            MazeRB.AddTorque(torqueX, 0, torqueZ);
        }
        else
            // Заморозить
            MazeRB.constraints |= RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezeRotationX;
    }

    private float NormalizeAngle(float angle)
    {
        if(angle > 180)
        {
            angle -= 360;
        }
        return angle;
    }
}
