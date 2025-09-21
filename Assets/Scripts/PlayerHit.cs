using System;
using System.Collections;
using UnityEngine;

public class PlayerHit : MonoBehaviour
{

    public float tiltAngle = 15f;
    public float tiltDuration = 0.1f;
    public float returnDuration = 0.3f;
    private bool canReact = true;
    public float hitCooldown = 0.5f;

    private Quaternion playerRotation;
    private Coroutine reactionRoutine;

    // Update is called once per frame
    void Update()
    {
        playerRotation = transform.rotation;
    }

    private void OnCollisionEnter(Collision collision)
    {

        if (!canReact)
        {
            return;
        }

        Vector3 hitDir = (collision.contacts[0].point - transform.position).normalized;

        if(reactionRoutine != null)
        {
            StopCoroutine(reactionRoutine);
        }

        if(!gameObject.GetComponent<PlayerController>().gameOver && gameObject.GetComponent<PlayerController>().health > 1)
        {
            reactionRoutine = StartCoroutine(HitReaction(hitDir));
            StartCoroutine(ReactionCooldown());
        }
        
    }

    private IEnumerator HitReaction(Vector3 hitDir)
    {
        hitDir.y = 0f;
        hitDir.Normalize();

        Vector3 localHit = transform.InverseTransformDirection(hitDir);

        Vector3 tiltEuler = new Vector3(-localHit.z, 0f, localHit.x) * tiltAngle;

        Quaternion startRot = transform.localRotation;
        Quaternion tiltRot = Quaternion.Euler(tiltEuler) * Quaternion.Euler(0f, transform.localEulerAngles.y, 0f);

        float elapsed = 0f;
        while(elapsed < tiltDuration)
        {
            float t = elapsed / tiltDuration;
            ApplyXZRotation(tiltEuler, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        elapsed = 0f;
        while(elapsed < returnDuration)
        {
            float t = elapsed / returnDuration;
            ApplyXZRotation(tiltEuler, 1f - t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        ApplyXZRotation(Vector3.zero, 1f);
    }

    private void ApplyXZRotation(Vector3 tiltEuler, float t)
    {
        float yRot = transform.eulerAngles.y;
        Quaternion tilt = Quaternion.Euler(Vector3.Lerp(Vector3.zero, tiltEuler, t));
        transform.rotation = Quaternion.Euler(tilt.eulerAngles.x, yRot, tilt.eulerAngles.z);
    }

    private IEnumerator ReactionCooldown()
    {
        canReact = false;
        yield return new WaitForSeconds(hitCooldown);
        canReact = true;
    }
}
