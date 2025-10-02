using Unity.VisualScripting;
using UnityEngine;

public class Asteroid : MonoBehaviour
{
    private Rigidbody rb;
    private float speed;
    public ParticleSystem explosion;
    public float health = 10;
    public int score;
    private GameObject player;
    private GameObject dataManager;
    public bool isEnemy;
    public GameObject enemy;
    private float randomRotationx;
    private float randomRotationy;
    private float randomRotationz;
    private float rotationValue = 20f;
    private bool ylock = false;
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        speed = Random.Range(10f, 15f);

        player = GameObject.Find("Player");

        dataManager = GameObject.Find("DataManager");

        float offset = Random.Range(0, 0.3f);

        Vector3 lookDir = (player.transform.position - transform.position).normalized - new Vector3(offset, offset, offset);

        rb.AddForce(lookDir * speed, ForceMode.Impulse);

        randomRotationx = Random.Range(-rotationValue, rotationValue);
        randomRotationy = Random.Range(-rotationValue, rotationValue);
        randomRotationz = Random.Range(-rotationValue, rotationValue);

        ylock = Random.value < 0.6f;

        if(ylock)
        {
            rb.constraints |= RigidbodyConstraints.FreezePositionY;
        }
    }

    private void Update()
    {
        if(health <= 0)
        {
            Instantiate(explosion, gameObject.transform.position, Quaternion.identity);

            if(isEnemy)
            {
                Instantiate(enemy, gameObject.transform.position, Quaternion.identity);
            }

            Destroy(gameObject);

            if(dataManager != null)
            {
                dataManager.GetComponent<DataManager>().IncreaseScore(score);
            }
            

        }

        transform.Rotate(randomRotationx * Time.deltaTime, randomRotationy * Time.deltaTime, randomRotationz * Time.deltaTime);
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

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            Instantiate(explosion, gameObject.transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
