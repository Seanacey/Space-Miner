using UnityEngine;

public class Enemy : MonoBehaviour
{
    private GameObject player;

    private Rigidbody rb;

    public AudioSource enemyAudio;
    public AudioClip[] enemySounds;
    public ParticleSystem enemyDeath;
    public AudioClip playerImpact;

    public float health = 1.5f;

    public float speed;

    public float pushStrength;

    public bool audioReady;

    private float audioCountdown = 3;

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
            Instantiate(enemyDeath, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }

        audioCountdown -= Time.deltaTime;

        if(audioCountdown < 0)
        {
            audioCountdown = 3;
            enemyAudio.PlayOneShot(enemySounds[Random.Range(0, enemySounds.Length)]);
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
            enemyAudio.PlayOneShot(playerImpact);
            Vector3 hitDir = (transform.position - player.transform.position).normalized;
            rb.AddForce(hitDir * pushStrength, ForceMode.Impulse);
        }
    }


}
