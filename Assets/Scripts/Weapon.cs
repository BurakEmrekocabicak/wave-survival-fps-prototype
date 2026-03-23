using UnityEngine;
using System.Collections;

public class Weapon : MonoBehaviour
{
    [SerializeField] ParticleSystem muzzleFlash;
    public HitFXDataSO hitFXDatabase;
    Animator animator;
    private int currentMagAmmo;
    private int currentTotalAmmo;
    private bool isReloading = false;
    private bool isInitialized = false;
    private WeaponSO currentWeaponData;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (isReloading || !isInitialized) return;
        
        if (Input.GetKeyDown(KeyCode.R))
        {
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
    }

    public void InitializeWeaponData(WeaponSO weaponData)
    {
        currentWeaponData = weaponData; 
        currentMagAmmo = weaponData.magCapacity;
        currentTotalAmmo = weaponData.maxTotalAmmo;
        isInitialized = true;

        EventManager.OnMermiDegisti?.Invoke(currentMagAmmo, currentTotalAmmo);
    }

    public void Shoot(WeaponSO weaponSO)
    {
        if (isReloading) return;

        if (!isInitialized || currentWeaponData != weaponSO)
            InitializeWeaponData(weaponSO);

        if (currentMagAmmo <= 0)
        {
            Debug.Log("Týk! Mermi bitti, R'ye basmalýsýn!");
            return;
        }

        currentMagAmmo--;
        EventManager.OnMermiDegisti?.Invoke(currentMagAmmo, currentTotalAmmo);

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
            // VFX OLUÞTURMA (Deðiþmedi)
            if (hitFXDatabase != null)
            {
                var surfaceMaterial = hit.collider.sharedMaterial;
                GameObject fxToSpawn = hitFXDatabase.GetVFXBySurface(surfaceMaterial);
                if (fxToSpawn != null) Instantiate(fxToSpawn, hit.point, Quaternion.LookRotation(hit.normal));
            }
            else if (weaponSO.hitVFX != null)
            {
                Instantiate(weaponSO.hitVFX, hit.point, Quaternion.identity);
            }
            Kalkan kalkan = hit.collider.GetComponent<Kalkan>();

            if (kalkan != null)
            {
                kalkan.KalkanHasarAl(weaponSO.damage, Camera.main.transform.forward);
                Debug.Log("Kalkana vuruldu!");
            }
            else
            {
                EnemyHealth enemy = hit.collider.GetComponent<EnemyHealth>();
                if (enemy != null)
                {
                    enemy.TakeDamage(weaponSO.damage);
                    EventManager.OnDusmanVuruldu?.Invoke();
                }
            }
        }
    }

    public IEnumerator ReloadRoutine()
    {
        if (isReloading || currentMagAmmo == currentWeaponData.magCapacity || currentTotalAmmo <= 0) yield break;

        isReloading = true;
        EventManager.OnReloadBasladi?.Invoke();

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
        EventManager.OnMermiDegisti?.Invoke(currentMagAmmo, currentTotalAmmo);
    }
}