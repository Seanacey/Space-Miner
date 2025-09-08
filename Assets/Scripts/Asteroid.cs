using UnityEngine;

public class Asteroid : MonoBehaviour
{
    private Rigidbody rb;
    private float speed;

    public float health = 10;

    private GameObject player;
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        speed = Random.Range(10f, 15f);

        player = GameObject.Find("Player");

        float offset = Random.Range(0, 0.3f);

        Vector3 lookDir = (player.transform.position - transform.position).normalized - new Vector3(offset, offset, offset);

        rb.AddForce(lookDir * speed, ForceMode.Impulse);
    }

    private void Update()
    {
        if(health <= 0)
        {
            Destroy(gameObject);
        }
    }
    public void Damage(float damage)
    {
        health -= damage * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Border"))
        {
            Destroy(gameObject);
        }
    }
}
