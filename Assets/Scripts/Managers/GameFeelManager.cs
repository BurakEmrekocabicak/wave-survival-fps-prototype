using UnityEngine;
using Cinemachine;
using System.Collections;

public class GameFeelManager : MonoBehaviour
{
    public static GameFeelManager Instance { get; private set; }
    private Coroutine activeHitPauseCoroutine;

    [Header("Zorunlu Referanslar")]
    [SerializeField] private Transform recoilAnchor;
    [SerializeField] private CinemachineImpulseSource impulseSource;

    [Header("Hit Pause Ayarları")]
    [SerializeField] private float headshotPauseDuration = 0.07f;

    [Header("Sarsıntı Gücü")]
    [SerializeField] private float bodyShakeForce = 0.5f;
    [SerializeField] private float headshotShakeForce = 1.5f;
    [SerializeField] private float kickShakeForce = 1.0f;
    [SerializeField] private float fireCameraShakeForce = 0.2f; // YENİ: Ateş etme sarsıntısı

    [Header("Recoil Ayarları")]
    [SerializeField] private bool useRotationKick = false;
    [SerializeField] private float returnSpeed = 18f;

    private Vector3 hsDir = new Vector3(0.5f, 1f, 0f);
    private Vector3 bsDir = new Vector3(0.2f, -0.5f, 0f);

    private Vector3 recoilPositionOffset;
    private Vector3 recoilRotationOffset;

    // YENİ SİSTEM: Tab menüsünün açık olup olmadığını takip et
    private bool isMenuOpen = false;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        EventManager.Player.OnAtesEdildi += TetikleCameraShake;
        EventManager.Combat.OnDusmanVuruldu += TetikleHitPauseVeSarsinti;
        EventManager.Combat.OnTekmeAtildi += TetikleTekmeSarsintisi;
        EventManager.Shop.OnMarketDurumuDegisti += DurumGuncelle;
    }

    private void OnDisable()
    {
        EventManager.Player.OnAtesEdildi -= TetikleCameraShake;
        EventManager.Combat.OnDusmanVuruldu -= TetikleHitPauseVeSarsinti;
        EventManager.Combat.OnTekmeAtildi -= TetikleTekmeSarsintisi;
        EventManager.Shop.OnMarketDurumuDegisti -= DurumGuncelle;
    }

    private void DurumGuncelle(bool acikMi)
    {
        isMenuOpen = acikMi;
    }

    private void LateUpdate()
    {
        recoilPositionOffset = Vector3.Lerp(recoilPositionOffset, Vector3.zero, Time.unscaledDeltaTime * returnSpeed);
        recoilAnchor.localPosition = recoilPositionOffset;

        if (useRotationKick)
        {
            recoilRotationOffset = Vector3.Lerp(recoilRotationOffset, Vector3.zero, Time.unscaledDeltaTime * returnSpeed);
            recoilAnchor.localRotation = Quaternion.Euler(recoilRotationOffset);
        }
    }

    private void TetikleCameraShake(WeaponSO weaponData)
    {
        if (weaponData == null || weaponData.recoilProfile == null) return;
        WeaponRecoilProfile profile = weaponData.recoilProfile;

        // DÜZELTME: Silahı geriye (Z ekseninde) itmeyi geri getirdik. Kameranın Near Plane değerini düşür.
        recoilPositionOffset += new Vector3(
            Random.Range(-profile.fireKickPosition.x, profile.fireKickPosition.x),
            profile.fireKickPosition.y,
            profile.fireKickPosition.z
        );

        if (useRotationKick)
        {
            recoilRotationOffset += new Vector3(
                profile.fireKickRotation.x,
                Random.Range(-profile.fireKickRotation.y, profile.fireKickRotation.y),
                Random.Range(-profile.fireKickRotation.z, profile.fireKickRotation.z)
            );
        }

        // YENİ: Gerçek Kamera Sarsıntısı (Recoil Snap)
        if (impulseSource != null)
        {
            // Yukarı yönlü hafif ve keskin bir kamera sarsıntısı atar
            impulseSource.GenerateImpulse(new Vector3(0, 1f, 0) * fireCameraShakeForce);
        }
    }

    private void TetikleHitPauseVeSarsinti(ZombieHitbox.BodyPart bodyPart)
    {
        bool isHeadshot = bodyPart == ZombieHitbox.BodyPart.Head;
        float sure = isHeadshot ? headshotPauseDuration : 0f;

        if (sure > 0f)
        {
            if (activeHitPauseCoroutine != null) StopCoroutine(activeHitPauseCoroutine);
            activeHitPauseCoroutine = StartCoroutine(HitPauseRoutine(sure));
        }

        if (impulseSource != null)
        {
            Vector3 dir = isHeadshot ? hsDir : bsDir;
            float force = isHeadshot ? headshotShakeForce : bodyShakeForce;
            impulseSource.GenerateImpulse(dir.normalized * force);
        }
    }

    private IEnumerator HitPauseRoutine(float sure)
    {
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(sure);

        // KESİN ÇÖZÜM: Hit pause bittiğinde menü açıksa zamanı bozma
        Time.timeScale = isMenuOpen ? 0.15f : 1f;
        activeHitPauseCoroutine = null;
    }

    private void TetikleTekmeSarsintisi()
    {
        if (impulseSource != null) impulseSource.GenerateImpulse(kickShakeForce);
    }
}