using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] ParticleSystem muzzleFlash;

    [Header("Görsel Efekt Kütüphanesi")]
    public HitFXDataSO hitFXDatabase;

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
        EventManager.OnAtesEdildi?.Invoke();

        RaycastHit hit;
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, Mathf.Infinity))
        {
            EnemyHealth enemy = hit.collider.GetComponent<EnemyHealth>();

            if (hitFXDatabase != null)
            {
                var surfaceMaterial = hit.collider.sharedMaterial;

                GameObject fxToSpawn = hitFXDatabase.GetVFXBySurface(surfaceMaterial);

                if (fxToSpawn != null)
                {
                    //yüzeyden dýþarý doðru fýþkýracak
                    Instantiate(fxToSpawn, hit.point, Quaternion.LookRotation(hit.normal));
                }
            }
            else if (weaponSO.hitVFX != null)
            {
                Instantiate(weaponSO.hitVFX, hit.point, Quaternion.identity);
            }

            if (enemy != null)
            {
                enemy.TakeDamage(weaponSO.damage);
             
                EventManager.OnDusmanVuruldu?.Invoke();
            }
        }
    }
}