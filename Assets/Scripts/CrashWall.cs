using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrashWall : MonoBehaviour
{
    [SerializeField] float SpeedMinimum;
    [SerializeField] GameObject BrokenWall;
    [SerializeField] Quaternion BrokenWallRotation;
    [SerializeField] AudioClip BrokenGlass;
    public float Force;

    

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.relativeVelocity.magnitude > SpeedMinimum)
        {
            AudioSource.PlayClipAtPoint(BrokenGlass, transform.position);
            GameObject thisWall = Instantiate(BrokenWall, transform.position, BrokenWallRotation);
            Destroy(gameObject);
            foreach(Transform Child in thisWall.transform)
            {
              Rigidbody ChildRB = Child.GetComponent<Rigidbody>();
                ChildRB.AddForce((Child.position - collision.transform.position) * Force);
                Debug.Log((Child.position - collision.transform.position) * Force);
            }
        }
    }
}
