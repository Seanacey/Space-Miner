using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HighScoreText : MonoBehaviour
{
    public static HighScoreText instance;

    public GameObject highScoreText;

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
            highScoreText.transform.position = new Vector3(635, 230, 0);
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
            highScoreText.transform.position = new Vector3(305, 100, 0);
        }
    }
}
