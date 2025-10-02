using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private float horizontalInput;
    private float verticalInput;
    public float speed;
    private bool isDashing = false;
    private Vector3 dashDirection;
    public float dashDuration = 0.1f;
    public float dashForce = 500f;
    public float damage = 3;
    public LayerMask ignoreLayers;
    public Mesh damage1;
    public Mesh damage2;
    public ParticleSystem dashTrail;

    public AudioSource laserSound;
    public AudioSource playerAudio;
    public AudioClip dashSound;
    public AudioClip damageSound;
    public AudioClip deathSound;

    public int health = 7;

    public bool gameOver = false;
    public bool deathSoundPlayed = false;

    public LineRenderer laser;
    public float maxDistance = 100f;
    public GameObject firePoint;
    public ParticleSystem sparks;

    private Vector3 dir;
    private Ray camray;
    private Plane groundPlane;
    private float rayLength;
    private Vector3 pointToLook;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        laser.enabled = false;
    }


    void Update()
    {
        if(!gameOver)
        {
            PlayerMovement();
        }
        
        if(!gameOver)
        {
            PlayerRotation();
        }

        if (Input.GetKeyDown(KeyCode.Space) && !isDashing && !gameOver)
        {
            StartDash();
        }

        if(health == 2)
        {
            gameObject.GetComponent<MeshFilter>().mesh = damage1;
        }

        if (health == 1)
        {
            gameObject.GetComponent<MeshFilter>().mesh = damage2;
        }

        if (Input.GetMouseButton(0) && !gameOver)
        {
            FireLaser();
            laserSound.enabled = true;
            laser.enabled = true;
            
        }
        else
        {
            laser.enabled = false;
            laserSound.enabled = false;
            sparks.gameObject.SetActive(false);
        }

        if(health <= 0)
        {
            if(!deathSoundPlayed)
            {
                playerAudio.PlayOneShot(deathSound);
                deathSoundPlayed = true;
            }
            gameOver = true;
        }

        if(gameOver)
        {
            rb.constraints = RigidbodyConstraints.None;
        }

        if(sparks != null)
        {
            sparks.gameObject.transform.LookAt(gameObject.transform);
        }

        if(!gameOver)
        {
            transform.position = new Vector3(transform.position.x, 0.5f, transform.position.z);
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        if(!collision.gameObject.CompareTag("Ground"))
        {
            playerAudio.PlayOneShot(damageSound);
            health -= 1;
        }

        if(collision.gameObject.CompareTag("BorderAsteroid"))
        {
            health -= 10;
        }
    }


    private void FixedUpdate()
    {
        if(isDashing)
        {
            DashPlayer();
        }
    }


    void StartDash()
    {
        playerAudio.PlayOneShot(dashSound);
        dashTrail.gameObject.SetActive(true);
        isDashing = true;
        Invoke("StopDash", dashDuration);
    }

    void StopDash()
    {
        dashTrail.gameObject.SetActive(false);
        isDashing = false;
    }

    void DashPlayer()
    {
        dashDirection = new Vector3(horizontalInput, 0, verticalInput).normalized;
        rb.AddForce(dashDirection * dashForce, ForceMode.Impulse);
    }

    void PlayerMovement()
    {
        
        
            horizontalInput = Input.GetAxis("Horizontal");
            verticalInput = Input.GetAxis("Vertical");

            Vector3 velocity = rb.linearVelocity;

            rb.AddForce(Vector3.forward * speed * verticalInput);
            rb.AddForce(Vector3.right * speed * horizontalInput);
        
    }

    void PlayerRotation()
    {

            camray = Camera.main.ScreenPointToRay(Input.mousePosition);

            groundPlane = new Plane(Vector3.up, Vector3.zero);

            if (groundPlane.Raycast(camray, out rayLength))
            {
                pointToLook = camray.GetPoint(rayLength);

                Vector3 lookDir = (pointToLook - transform.position);
                lookDir.y = 0;

                if (lookDir != Vector3.zero)
                {
                    transform.rotation = Quaternion.LookRotation(lookDir);
                }
            }
        

    }

    void FireLaser()
    {
            float radius = 1.5f;

            laser.SetPosition(0, firePoint.transform.position);
            

            if (Physics.SphereCast(firePoint.transform.position, radius, firePoint.transform.forward, out RaycastHit hit, maxDistance, ~ignoreLayers))
            {
                
                laser.SetPosition(1, hit.point);

                sparks.gameObject.SetActive(true);

                if (hit.collider.CompareTag("Ore"))
                {
                    hit.collider.gameObject.GetComponent<Asteroid>().Damage(damage);
                }

                if (hit.collider.CompareTag("Enemy"))
                {
                    hit.collider.gameObject.GetComponent<Enemy>().Damage(damage);
                }

            }
            else
            {
                laser.SetPosition(1, firePoint.transform.position + firePoint.transform.forward * maxDistance);
            }

            sparks.transform.position = laser.GetPosition(1);
    }
}
