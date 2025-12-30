using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    [SerializeField] GameObject DeathPartSystem;
    [SerializeField] AudioClip CollectKeySound;
    private GameManager gameManager;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out gameManager))
        {
            gameManager.AddKey();
            Instantiate(DeathPartSystem, transform.position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(CollectKeySound, transform.position);
            Destroy(gameObject);
        }
    }

}
