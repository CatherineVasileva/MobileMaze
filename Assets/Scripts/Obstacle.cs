using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{

    [SerializeField] float TimeBetweenFires;
    [SerializeField] AudioClip FireSound;
    private ParticleSystem ConnectedFire;
    private bool isActive;
    private GameManager gameManager;
    [SerializeField] GameObject PlayerFire;
    private Collider Trigger;
    private void Start()
    {
        ConnectedFire = transform.GetChild(0).GetComponent<ParticleSystem>();
        Trigger = GetComponent<Collider>();
    }

    private void Update()
    {
        if (!isActive)
        {
            StartCoroutine(StartFire());
        }
        if (ConnectedFire.isPlaying)
        {
            Trigger.enabled = true;
        }
        else
            Trigger.enabled = false;
    }
    
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out gameManager))
        {
            AudioSource.PlayClipAtPoint(FireSound, transform.position);
            StartCoroutine(gameManager.LoseGame());
            var PlayerInFire = Instantiate(PlayerFire, other.transform.position, Quaternion.identity);
            PlayerInFire.transform.SetParent(other.transform, true);
        }
    }
    
    IEnumerator StartFire()
    {
        isActive = true;
        ConnectedFire.Play(); 
        yield return new WaitForSeconds(TimeBetweenFires);
        isActive = false;
    }
}
