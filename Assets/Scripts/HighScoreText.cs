using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HighScoreText : MonoBehaviour
{
    public static HighScoreText instance;

    public RectTransform highScoreText;

    private GameObject player;

    public CanvasGroup alpha;

    public float x;
    public float y;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name == "MainGame")
        {
            highScoreText.anchoredPosition = new Vector2(0, -198);
            player = GameObject.Find("Player");
            if(!player.GetComponent<PlayerController>().gameOver)
            {
                alpha.alpha = 0;
            }
            else
            {
                alpha.alpha = 1;
            }
        }

        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            highScoreText.anchoredPosition = new Vector2(-511, -406);
        }
    }
}
