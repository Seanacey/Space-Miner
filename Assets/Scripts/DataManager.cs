using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }

    public int HighScore {  get; private set; }

    private string filePath;

    public int score;

    public GameObject scoreCounter;

    public GameObject highScoreCounter;
    private class HighScoreData
    {
        public int highScore;
    }

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            filePath = Path.Combine(Application.persistentDataPath, "highscore.json");
            LoadHighScore();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        highScoreCounter = GameObject.Find("HighScoreCounter");
        highScoreCounter.GetComponent<TextMeshProUGUI>().text = ("HighScore: " + HighScore).ToString();
    }

    private void Update()
    {
        if(SceneManager.GetActiveScene().name == "MainGame")
        {
            scoreCounter = GameObject.Find("ScoreCounter");
        }
    }

    public void LoadHighScore()
    {
        if(File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            HighScoreData data = JsonUtility.FromJson<HighScoreData>(json);
            HighScore = (data != null) ? data.highScore : 0;
        }
        else
        {
            HighScore = 0;
        }
    }

    public void IncreaseScore(int scoreAdd)
    {
        score += scoreAdd;
        SetHighScore();
        scoreCounter.GetComponent<TextMeshProUGUI>().text = score.ToString();
    }

    public void SetHighScore()
    {
        if(score > HighScore)
        {
            HighScore = score;
            highScoreCounter.GetComponent<TextMeshProUGUI>().text = ("HighScore: " + HighScore).ToString();
            SaveHighScore();
        }
    }

    public void SaveHighScore()
    {
        HighScoreData data = new HighScoreData { highScore = HighScore };
        try
        {
            string json = JsonUtility.ToJson(data);
            File.WriteAllText(filePath, json);
        }
        catch(System.Exception e)
        {
            Debug.LogWarning($"Failed to save high score: {e.Message}");
        }
    }

    public void ResetHighScore()
    {
        HighScore = 0;
        SaveHighScore();
    }
}
