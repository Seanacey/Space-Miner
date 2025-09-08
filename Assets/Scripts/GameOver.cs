using UnityEngine;

public class GameOver : MonoBehaviour
{
    private GameObject player;
    public GameObject gameOverScreen;

    private void Start()
    {
        player = GameObject.Find("Player");
    }

    private void Update()
    {
        if(player.GetComponent<PlayerController>().gameOver)
        {
            gameOverScreen.SetActive(true);
        }
    }
}
