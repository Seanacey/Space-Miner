using TMPro;
using UnityEngine;

public class ScoreCounter : MonoBehaviour
{
    public int score;
    public TextMeshProUGUI scoreText;


    public void Start()
    {
        scoreText.text = score.ToString();
    }
    public void IncreaseScore(int scoreAdd)
    {
        score += scoreAdd;
        scoreText.text = score.ToString();
    }
}
