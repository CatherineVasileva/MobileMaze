using UnityEngine;

[CreateAssetMenu(fileName = "New Bonus", menuName = "ScriptableObject/Bonuses")]
public class BonusData : ScriptableObject
{
    public int ScoreCount;
    public GameObject DeathPartSystem;
    public AudioClip CollectSound;
}
