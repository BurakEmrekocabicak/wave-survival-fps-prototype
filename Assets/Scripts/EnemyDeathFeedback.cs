using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class EnemyDeathFeedback : MonoBehaviour
{
    [Header("Gore (Kafa Uçurma)")]
    [SerializeField] private Transform headBone;
    [SerializeField] private GameObject headPropPrefab;
    [SerializeField] private GameObject headExplosionVFX;
    [SerializeField] private float headGibFlyForce = 50f;

    [Header("Ölüm Fizik Ayarları")]
    [SerializeField] private bool usePhysicsDeath = true;
    [SerializeField] private float bodyImpulseForce = 7.5f;
    [SerializeField] private float headImpulseForce = 10f;
    [SerializeField] private float deathDrag = 5f;

    [Header("Animasyon Kontrastı")]
    [SerializeField] private float normalAnimSpeed = 1.0f;
    [SerializeField] private float headshotAnimSpeed = 1.4f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    public void PlayHitFlash()
    {
    }

    public void PlayDeath(ZombieHitbox.BodyPart bodyPart, Vector3 hitDirection, Animator animator)
    {
        bool isHeadshot = (bodyPart == ZombieHitbox.BodyPart.Head);

        if (animator != null)
        {
            animator.speed = isHeadshot ? headshotAnimSpeed : normalAnimSpeed;
            animator.applyRootMotion = false;
        }

      
        float randomAngle = Random.Range(-15f, 15f);
        Vector3 variedDirection = Quaternion.Euler(0f, randomAngle, 0f) * hitDirection.normalized;

      
        if (isHeadshot && headBone != null)
        {
            if (headExplosionVFX != null) Instantiate(headExplosionVFX, headBone.position, Quaternion.identity);

            if (headPropPrefab != null)
            {
                GameObject flewHead = Instantiate(headPropPrefab, headBone.position, headBone.rotation);
                Rigidbody headRb = flewHead.GetComponent<Rigidbody>();
                if (headRb != null)
                {
                    headRb.AddForce((variedDirection + Vector3.up * 0.5f).normalized * headGibFlyForce, ForceMode.Impulse);
                    headRb.AddTorque(Random.insideUnitSphere * 20f, ForceMode.Impulse);
                }
            }
            headBone.localScale = Vector3.zero;
        }

        if (!usePhysicsDeath || rb == null) return;

        float force = isHeadshot ? headImpulseForce : bodyImpulseForce;
        Vector3 finalImpulse = (variedDirection + Vector3.up * 0.1f).normalized * force;

        StartCoroutine(DelayedRagdoll(finalImpulse));
    }

    private IEnumerator DelayedRagdoll(Vector3 impulse)
    {
        yield return new WaitForSeconds(0.2f);

        rb.isKinematic = false;
        rb.useGravity = true;
        rb.linearDamping = deathDrag;
        rb.AddForce(impulse, ForceMode.Impulse);
    }

    public void ResetDeathState(Animator animator)
    {
        if (headBone != null) headBone.localScale = Vector3.one;

        if (rb != null)
        {
            if (!rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            rb.isKinematic = true;
            rb.useGravity = false;
            rb.linearDamping = 0f;
        }

        if (animator != null)
        {
            animator.speed = normalAnimSpeed;
            animator.applyRootMotion = true;
        }
    }
}