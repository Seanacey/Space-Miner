using UnityEngine;

public class Enemy : MonoBehaviour
{
    private GameObject player;

    private Rigidbody rb;

    

    public float health = 1.5f;

    public float speed;

    public float pushStrength;

    public void Start()
    {
        player = GameObject.Find("Player");

        rb = GetComponent<Rigidbody>();

        
    }


    private void FixedUpdate()
    {

        Vector3 direction = (player.transform.position - transform.position).normalized;
        Vector3 targetPos = transform.position + direction * speed * Time.deltaTime;

        rb.MovePosition(targetPos);


        transform.LookAt(player.transform.position);
    }

    void Update()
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

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            Vector3 hitDir = (transform.position - player.transform.position).normalized;
            rb.AddForce(hitDir * pushStrength, ForceMode.Impulse);
        }
    }


}
