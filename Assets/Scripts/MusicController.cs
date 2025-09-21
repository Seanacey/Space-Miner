using UnityEngine;

public class MusicController : MonoBehaviour
{
    public AudioClip[] music;
    public AudioSource musicPlayer;
    public bool musicStart;
    private int i = 0;
    void Start()
    {
        musicPlayer.clip = music[Random.Range(0, music.Length)];
        musicPlayer.Play();
        musicStart = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(musicPlayer.volume <= 0.655f)
        {
            musicPlayer.volume += Time.deltaTime;
        }

        if(musicPlayer.volume >= 0.655f )
        {
            musicPlayer.volume = 0.655f;
        }

        if(!musicPlayer.isPlaying && Application.isFocused)
        {
            musicPlayer.volume = 0;
            PlayNextTrack();
        }
    }

    void PlayNextTrack()
    {
        i = (i + 1) % music.Length;
        musicPlayer.clip = music[i];
        musicPlayer.Play();
    }
}
