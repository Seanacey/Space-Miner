using UnityEditor.Rendering.LookDev;
using UnityEngine;

public class BorderAsteroids : MonoBehaviour
{
    public float speed = 70f;
    private Rigidbody rb;
    public ParticleSystem explosion;
    private void Update()
    {
        //rb = GetComponent<Rigidbody>();
        //rb.AddForce(Vector3.forward * speed, ForceMode.Impulse);

        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        //transform.Rotate(10, 15, 20);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("OuterBorder"))
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Instantiate(explosion, gameObject.transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
