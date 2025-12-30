using UnityEngine;

public class InputSystem : MonoBehaviour
{
    [SerializeField] Rigidbody RigidBody;
    private Vector2 TouchDirection;

    private void Update()
    {
        if(Input.touchCount > 0)
        {
            TouchDirection = Input.GetTouch(0).deltaPosition;
            Vector3 movementDirection = new (TouchDirection.x, 0, TouchDirection.y);
            RigidBody.AddForce(movementDirection);
        }
    }
}
