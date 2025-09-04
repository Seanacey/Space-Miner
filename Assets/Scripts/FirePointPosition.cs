using UnityEngine;

public class FirePointPosition : MonoBehaviour
{
    public GameObject player;

    private void FixedUpdate()
    {
        transform.position = player.transform.position;
        transform.rotation = player.transform.rotation;
    }
}
