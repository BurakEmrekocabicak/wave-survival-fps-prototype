using UnityEngine;
using System.Collections;

public class Weapon : MonoBehaviour
{
    [Header("Weapon Data")]
    public WeaponSO currentWeaponData;

    [Header("Effects")]
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private Animator armAnimator;

    [Header("Muzzle Flash Light")]
    [SerializeField] private Light muzzleLight;
    [SerializeField] private float lightDuration = 0.05f;

    [Header("Hit FX & Feedbacks")]
    public HitFXDataSO hitFXDatabase;
    [Tooltip("Sadece headshot atýldýðýnda çýkacak, büyük ve Unlit materyalli kan efekti")]
    public GameObject headshotKritikVFX;
    public GameObject bodyBloodVFX;
    public string headshotSoundName = "HeadshotCrunch";
    public string bodyHitSoundName = "BodyThud";

    [Header("Raycast")]
    [SerializeField] private LayerMask hitLayerMask = Physics.DefaultRaycastLayers;

    [Header("Ammo Pressure")]
    [SerializeField] private float panicThreshold = 0.20f;

    private Animator animator;
    private Camera mainCam;

    [HideInInspector] public int currentMagAmmo;

    private bool isReloading;
    private bool isInitialized;
    private float muzzleLightBitisZamani;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        mainCam = Camera.main;

        if (muzzleLight != null) muzzleLight.enabled = false;
    }

    private void OnEnable()
    {
        if (animator != null) animator.Play("Idle", 0, 0f);

        if (isInitialized && currentWeaponData != null)
        {
            RefreshAmmoUI();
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

        if (muzzleLight != null) muzzleLight.enabled = false;
    }

    private void Update()
    {
        // Coroutine yerine Update içinde GC dostu ýþýk kontrolü
        if (muzzleLight != null && muzzleLight.enabled && Time.time >= muzzleLightBitisZamani)
        {
            muzzleLight.enabled = false;
        }
    }

    // =========================================
    // INITIALIZATION
    // =========================================

    public void InitializeWeaponData(WeaponSO weaponData)
    {
        if (weaponData == null) return;
        currentWeaponData = weaponData;

        if (!isInitialized)
        {
            currentMagAmmo = currentWeaponData.magCapacity;
        }

        isInitialized = true;
        RefreshAmmoUI();
    }

    public void ResetWeaponState()
    {
        isReloading = false;
        isInitialized = false;
        currentMagAmmo = 0;
    }

    // =========================================
    // SHOOT
    // =========================================

    public void Shoot()
    {
        if (!CanShoot()) return;

        currentMagAmmo--;
        RefreshAmmoUI();
        PlayShootEffects();

        EventManager.Player.OnAtesEdildi?.Invoke(currentWeaponData);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Cal2D(currentWeaponData.SilahSesi);
        }

        FireRaycast();
    }

    private bool CanShoot()
    {
        if (!isInitialized) return false;
        if (isReloading) return false;
        if (currentWeaponData == null) return false;
        if (currentMagAmmo <= 0) return false;

        return true;
    }

    private void PlayShootEffects()
    {
        if (muzzleFlash != null) muzzleFlash.Play();

        if (muzzleLight != null)
        {
            muzzleLight.enabled = true;
            muzzleLightBitisZamani = Time.time + lightDuration;
        }

        if (armAnimator != null)
        {
            armAnimator.ResetTrigger("Shooting");
            armAnimator.SetTrigger("Shooting");
        }

        if (animator != null)
        {
            animator.ResetTrigger("AtesEt");
            animator.SetTrigger("AtesEt");
        }
    }

    // =========================================
    // RAYCAST / DAMAGE
    // =========================================

    private void FireRaycast()
    {
        if (mainCam == null) return;

        RaycastHit hit;
        bool didHit = Physics.Raycast(
            mainCam.transform.position,
            mainCam.transform.forward,
            out hit,
            Mathf.Infinity,
            hitLayerMask
        );

        if (!didHit) return;

        SpawnHitFX(hit);
        HandleDamage(hit);
    }

    private void SpawnHitFX(RaycastHit hit)
    {
        if (hitFXDatabase != null)
        {
            PhysicsMaterial surfaceMaterial = hit.collider.sharedMaterial;
            GameObject fx = hitFXDatabase.GetVFXBySurface(surfaceMaterial);

            if (fx != null)
            {
                Instantiate(fx, hit.point, Quaternion.LookRotation(hit.normal));
            }
        }
        else if (currentWeaponData.hitVFX != null)
        {
            Instantiate(currentWeaponData.hitVFX, hit.point, Quaternion.identity);
        }
    }

    private void HandleDamage(RaycastHit hit)
    {
        Kalkan kalkan = hit.collider.GetComponent<Kalkan>();
        if (kalkan != null)
        {
            kalkan.KalkanHasarAl(currentWeaponData.damage, mainCam.transform.forward);
            return;
        }

        ZombieHitbox hitbox = hit.collider.GetComponentInParent<ZombieHitbox>();
        if (hitbox == null) return;

        EventManager.Combat.OnHitMarkerCagir?.Invoke(hitbox.bodyPart);

        float finalDamage = currentWeaponData.damage;

        // VFX iþlemleri SpawnHitFX() içinde senin PhysicsMaterial sisteminle hallediliyor.
        // Burada sadece Hasar, Ses ve Animasyon tetiklemesi kalmalý.
        switch (hitbox.bodyPart)
        {
            case ZombieHitbox.BodyPart.Head:
                finalDamage *= currentWeaponData.headMultiplier;
                if (AudioManager.Instance != null) AudioManager.Instance.Cal2D(headshotSoundName);

                hitbox.anaSaglikScripti?.VurusAnimasyonuOynat(hitbox.bodyPart);
                break;

            case ZombieHitbox.BodyPart.Body:
                finalDamage *= currentWeaponData.bodyMultiplier;
                if (AudioManager.Instance != null) AudioManager.Instance.Cal2D(bodyHitSoundName);

                hitbox.anaSaglikScripti?.VurusAnimasyonuOynat(hitbox.bodyPart);
                break;

            case ZombieHitbox.BodyPart.Limb:
                finalDamage *= currentWeaponData.limbMultiplier;
                if (AudioManager.Instance != null) AudioManager.Instance.Cal2D(bodyHitSoundName);
                break;
        }

        hitbox.HasarIlet(finalDamage, mainCam.transform.forward);
    }

    // =========================================
    // RELOAD
    // =========================================

    public void TryReload()
    {
        if (!CanReload()) return;
        StartCoroutine(ReloadRoutine());
    }

    private bool CanReload()
    {
        if (!isInitialized) return false;
        if (isReloading) return false;
        if (currentWeaponData == null) return false;
        if (currentMagAmmo >= currentWeaponData.magCapacity) return false;

        int reserveAmmo = AmmoManager.Instance.GetAmmo(currentWeaponData.requiredAmmoType);
        if (reserveAmmo <= 0) return false;

        return true;
    }

    private IEnumerator ReloadRoutine()
    {
        isReloading = true;
        EventManager.Player.OnReloadBasladi?.Invoke();

        if (animator != null) animator.SetTrigger("Reload");

        yield return new WaitForSeconds(currentWeaponData.reloadTime);

        int neededAmmo = currentWeaponData.magCapacity - currentMagAmmo;
        int reserveAmmo = AmmoManager.Instance.GetAmmo(currentWeaponData.requiredAmmoType);
        int ammoToLoad = Mathf.Min(neededAmmo, reserveAmmo);

        AmmoManager.Instance.ConsumeAmmo(currentWeaponData.requiredAmmoType, ammoToLoad);
        currentMagAmmo += ammoToLoad;

        isReloading = false;
        RefreshAmmoUI();
    }

    private void RefreshAmmoUI()
    {
        if (currentWeaponData == null) return;

        int reserveAmmo = AmmoManager.Instance.GetAmmo(currentWeaponData.requiredAmmoType);
        EventManager.Player.OnMermiDegisti?.Invoke(currentMagAmmo, reserveAmmo);
        CheckAmmoPressure(reserveAmmo);
    }

    private void CheckAmmoPressure(int reserveAmmo)
    {
        int maxCapacity = AmmoManager.Instance.GetMaxAmmoCapacity(currentWeaponData.requiredAmmoType);
        if (maxCapacity <= 0) return;

        float ratio = (float)reserveAmmo / maxCapacity;
        bool panic = ratio <= panicThreshold;

        EventManager.Player.OnAmmoPanicStateChanged?.Invoke(panic);
    }
}