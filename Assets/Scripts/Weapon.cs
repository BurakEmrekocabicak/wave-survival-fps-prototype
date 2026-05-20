using UnityEngine;
using System.Collections;

public class Weapon : MonoBehaviour
{
    [SerializeField] ParticleSystem muzzleFlash;
    [SerializeField] private Animator armAnimator;
    public HitFXDataSO hitFXDatabase;
    Animator animator;

    private int currentMagAmmo;
    private int currentTotalAmmo;
    private bool isReloading = false;
    private bool isInitialized = false;
    private WeaponSO currentWeaponData;

    private Camera mainCam;

    [Header("Raycast Ayarlarý")]
    public LayerMask hitLayerMask = Physics.DefaultRaycastLayers;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        mainCam = Camera.main;
    }
    private void OnEnable()
    {
        if (isInitialized)
        {
            EventManager.Player.OnMermiDegisti?.Invoke(currentMagAmmo, currentTotalAmmo);
        }
        if (animator != null)
        {
            animator.Play("Idle", 0, 0f);
        }
    }
    private void OnDisable()
    {
        isReloading = false;

        if (animator != null)
        {
            animator.Rebind();
            animator.ResetTrigger("Reload");
            animator.ResetTrigger("AtesEt");
        }
    }

    public void InitializeWeaponData(WeaponSO weaponData)
    {
        currentWeaponData = weaponData;
        currentMagAmmo = weaponData.magCapacity;
        currentTotalAmmo = weaponData.maxTotalAmmo;
        isInitialized = true;
    }

    public void TryReload()
    {
        if (isReloading || !isInitialized) return;

        if (currentMagAmmo < currentWeaponData.magCapacity && currentTotalAmmo > 0)
        {
            if (animator != null) animator.SetTrigger("Reload");
            StartCoroutine(ReloadRoutine());
        }
        else if (currentMagAmmo == currentWeaponData.magCapacity)
        {
            Debug.Log("Þarjör zaten dolu!");
        }
    }
    public void Shoot()
    {
        if (isReloading || !isInitialized) return;

        if (currentMagAmmo <= 0)
        {
            Debug.Log("Mermi bitti, R'ye basmalýsýn!");
            return;
        }

        currentMagAmmo--;
        EventManager.Player.OnMermiDegisti?.Invoke(currentMagAmmo, currentTotalAmmo);

        if (muzzleFlash != null) muzzleFlash.Play();

        if (animator != null)
        {

            if (armAnimator != null)
            {
                armAnimator.ResetTrigger("Shooting");
                armAnimator.SetTrigger("Shooting");
            }


            animator.ResetTrigger("AtesEt");
            animator.SetTrigger("AtesEt");
        }

        EventManager.Player.OnAtesEdildi?.Invoke();
        AudioManager.Instance.Cal2D(currentWeaponData.SilahSesi);

        RaycastHit hit;

        Debug.DrawLine(
            mainCam.transform.position,
            mainCam.transform.position + mainCam.transform.forward * 100f,
            Color.green,
            5f
        );

        if (Physics.Raycast(mainCam.transform.position, mainCam.transform.forward, out hit, Mathf.Infinity, hitLayerMask))
        {
            Debug.Log("Vurulan Obje: " + hit.collider.name + " | Layer: " + LayerMask.LayerToName(hit.collider.gameObject.layer));

            if (hitFXDatabase != null)
            {
                var surfaceMaterial = hit.collider.sharedMaterial;
                GameObject fxToSpawn = hitFXDatabase.GetVFXBySurface(surfaceMaterial);

                if (fxToSpawn != null)
                    Instantiate(fxToSpawn, hit.point, Quaternion.LookRotation(hit.normal));
            }
            else if (currentWeaponData.hitVFX != null)
            {
                Instantiate(currentWeaponData.hitVFX, hit.point, Quaternion.identity);
            }

            Kalkan kalkan = hit.collider.GetComponent<Kalkan>();

            if (kalkan != null)
            {
                kalkan.KalkanHasarAl(currentWeaponData.damage, mainCam.transform.forward);
            }
            else
            {
                Debug.Log("Hit edilen collider: " + hit.collider.name);
                Debug.Log("Root obje: " + hit.collider.transform.root.name);

                // ESKÝ:
                // ZombieHitbox hitbox = hit.collider.GetComponent<ZombieHitbox>();

                // YENÝ:
                ZombieHitbox hitbox = hit.collider.GetComponentInParent<ZombieHitbox>();

                if (hitbox == null)
                {
                    Debug.Log("ZombieHitbox BULUNAMADI!");
                }
                else
                {
                    Debug.Log("ZombieHitbox BULUNDU!");

                    EventManager.Combat.OnHitMarkerCagir?.Invoke();

                    float calculatedDamage = currentWeaponData.damage;

                    switch (hitbox.bodyPart)
                    {
                        case ZombieHitbox.BodyPart.Head:
                            calculatedDamage *= currentWeaponData.headMultiplier;
                            break;

                        case ZombieHitbox.BodyPart.Body:
                            calculatedDamage *= currentWeaponData.bodyMultiplier;
                            break;

                        case ZombieHitbox.BodyPart.Limb:
                            calculatedDamage *= currentWeaponData.limbMultiplier;
                            break;
                    }

                    hitbox.HasarIlet(calculatedDamage);
                    EventManager.Combat.OnDusmanVuruldu?.Invoke();
                }
            }
        }
    }
    public IEnumerator ReloadRoutine()
    {
        isReloading = true;
        EventManager.Player.OnReloadBasladi?.Invoke();

        yield return new WaitForSeconds(currentWeaponData.reloadTime);

        int mermiIhtiyaci = currentWeaponData.magCapacity - currentMagAmmo;

        if (currentTotalAmmo >= mermiIhtiyaci)
        {
            currentMagAmmo += mermiIhtiyaci;
            currentTotalAmmo -= mermiIhtiyaci;
        }
        else
        {
            currentMagAmmo += currentTotalAmmo;
            currentTotalAmmo = 0;
        }

        isReloading = false;
        EventManager.Player.OnMermiDegisti?.Invoke(currentMagAmmo, currentTotalAmmo);
    }
}