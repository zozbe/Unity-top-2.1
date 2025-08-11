using UnityEngine;
using TMPro; 

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText; 
    private int score = 0; 

    
    public void IncreaseScore(int amount)
    {
        score += amount;  
        Debug.Log("Puan Artýþý: " + score);  
        UpdateScoreUI();  
    }

    
    void UpdateScoreUI()
    {
        scoreText.text = "Puan: " + score.ToString();
    }
}
