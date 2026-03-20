using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] ParticleSystem muzzleFlash;
    Animator animator;

    private void Awake() 
    {
        animator = GetComponent<Animator>();
    }

    public void Shoot(WeaponSO weaponSO)
    {
        if (muzzleFlash != null) muzzleFlash.Play();


        if (animator != null)
        {
            
            animator.ResetTrigger("AtesEt");
            animator.SetTrigger("AtesEt");
        }

        RaycastHit hit;
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, Mathf.Infinity))
        {
            EnemyHealth enemy = hit.collider.GetComponent<EnemyHealth>();
            if (weaponSO.hitVFX != null)
                Instantiate(weaponSO.hitVFX, hit.point, Quaternion.identity);

            enemy?.TakeDamage(weaponSO.damage);
        }
    }
}