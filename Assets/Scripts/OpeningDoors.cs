using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpeningDoors : MonoBehaviour
{
    private GameManager gameManager;
    private Animator Animator;
    private static readonly int Open = Animator.StringToHash("Open");

    private void Start()
    {
        Animator = GetComponent<Animator>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out gameManager))
        {
            if (gameManager.KeyCount <= 0)
                return;
            else
            {
                Animator.SetTrigger(Open);
                gameManager.DeleteKey();
            }
            
        }
    }
}
