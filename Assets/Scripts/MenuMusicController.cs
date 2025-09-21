using UnityEngine;

public class MenuMusicController : MonoBehaviour
{
    public AudioSource menuMusic;
    public bool gameStarting;
    public float decreaseTime;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(menuMusic.volume < 1 && !gameStarting)
        {
            menuMusic.volume += Time.deltaTime;
        }
    }

    public void GameStart()
    {
        gameStarting = true;
        menuMusic.volume -= decreaseTime * Time.deltaTime;
    }
}
