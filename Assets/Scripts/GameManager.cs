using UnityEngine;

public class GameManager : MonoBehaviour
{
    public CanvasGroup fade;
    public bool fadeDone = false;
    void Update()
    {
        if(fade.alpha > 0 && !fadeDone)
        {
            fade.alpha -= Time.deltaTime;

            if(fade.alpha <= 0)
            {
                fadeDone = true;
            }
        }
    }
}
