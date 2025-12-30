using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] float MaxTime;
    [SerializeField] Text TimerText;
    [SerializeField] GameObject LosePanel;
    [SerializeField] Text ScoreText;
    [SerializeField] Text KeyText;
    [SerializeField] bool BonusLevel;
    private int CurrentScore;
    public int KeyCount { get; private set; } = 0;

    
    public void CountScore(int score)
    {
        CurrentScore += score;
    }
    private void Update()
    {
        if (BonusLevel)
        {
            TimerText.text = "Bonus";
        }
        else
        {
            MaxTime -= Time.deltaTime;
            TimerText.text = MaxTime.ToString("F1");
            if (MaxTime <= 0)
            {
                LosePanel.SetActive(true);
            }
        }
    }
    public void DisplayScore()
    {
        ScoreText.text = "Score:" + " " + CurrentScore.ToString();
    }
    public void AddKey()
    {
        KeyCount++;
        KeyText.text = KeyCount.ToString();
    }
    public void DeleteKey()
    {
        KeyCount--;
        KeyText.text = KeyCount.ToString();
    }
    public IEnumerator LoseGame()
    {
        yield return new WaitForSeconds(2);
        LosePanel.SetActive(true);
    }

}
