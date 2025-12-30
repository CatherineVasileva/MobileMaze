using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bonus : MonoBehaviour
{
    [SerializeField] private BonusData BonusData;
    private GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out gameManager))
        {
            gameManager.CountScore(BonusData.ScoreCount);
            Instantiate(BonusData.DeathPartSystem, transform.position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(BonusData.CollectSound, transform.position);
            Destroy(gameObject);
        }
    }
}
