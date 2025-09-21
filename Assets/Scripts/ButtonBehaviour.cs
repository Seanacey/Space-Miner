using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonBehaviour : MonoBehaviour
{

    public CanvasGroup fade;
    public bool startFade;
    private GameObject dataManager;

    private void Update()
    {
        if(startFade)
        {
            fade.alpha += Time.deltaTime;
        }
    }

    public void StartGame()
    {
        StartCoroutine(FadeOutStart());
        startFade = true;
    }

    IEnumerator FadeOutStart()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("MainGame");
    }

    IEnumerator FadeOutRestart()
    {
        yield return new WaitForSeconds(1f);

        dataManager = GameObject.Find("DataManager");
        dataManager.GetComponent<DataManager>().score = 0;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    IEnumerator FadeOutMainMenu()
    {
        yield return new WaitForSeconds(1f);

        dataManager = GameObject.Find("DataManager");
        dataManager.GetComponent<DataManager>().score = 0;

        SceneManager.LoadScene("MainMenu");
    }

    public void RestartGame()
    {
        StartCoroutine(FadeOutRestart());
        startFade = true;
    }

    public void ReturnToMenu()
    {
        StartCoroutine(FadeOutMainMenu());
        startFade = true;
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
