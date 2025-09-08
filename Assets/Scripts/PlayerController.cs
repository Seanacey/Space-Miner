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

    public int health = 7;

    public bool gameOver = false;

    public LineRenderer laser;
    public float maxDistance = 100f;
    public GameObject firePoint;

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

        if (Input.GetMouseButton(0) && !gameOver)
        {
            FireLaser();
            
            laser.enabled = true;
        }
        else
        {
            laser.enabled = false;
        }

        if(health <= 0)
        {
            gameOver = true;
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        if(!collision.gameObject.CompareTag("Ground"))
        {
            health -= 1;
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
        isDashing = true;
        Invoke("StopDash", dashDuration);
    }

    void StopDash()
    {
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

            laser.SetPosition(0, firePoint.transform.position);

            if (Physics.Raycast(firePoint.transform.position, firePoint.transform.forward, out RaycastHit hit, maxDistance))
            {
                laser.SetPosition(1, hit.point);
                if (hit.collider.CompareTag("Ore"))
                {
                    hit.collider.gameObject.GetComponent<Asteroid>().Damage(damage);
                    Debug.Log(hit.collider.gameObject.GetComponent<Asteroid>().health);
                }
            }
            else
            {
                laser.SetPosition(1, firePoint.transform.position + firePoint.transform.forward * maxDistance);
            }
        
    }
}
