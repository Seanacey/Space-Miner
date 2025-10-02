using UnityEngine;

public class CrosshairController : MonoBehaviour
{
    public Canvas parentCanvas;
    private GameObject player;

    private void Start()
    {
        Cursor.visible = false;
        player = GameObject.Find("Player");
    }
    // Update is called once per frame
    void Update()
    {
        Vector2 movePos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parentCanvas.transform as RectTransform, Input.mousePosition, parentCanvas.worldCamera, out movePos);
        transform.position = parentCanvas.transform.TransformPoint(movePos);

        if(player.GetComponent<PlayerController>().gameOver)
        {
            Cursor.visible = true;
            gameObject.SetActive(false);
        }
    }
}
