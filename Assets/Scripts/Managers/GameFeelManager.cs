using UnityEngine;
using Cinemachine;
using System.Collections;

public class GameFeelManager : MonoBehaviour
{
    public static GameFeelManager Instance { get; private set; }

    [Header("Zorunlu Referanslar")]
    [SerializeField] private Transform recoilAnchor; // ViewModelRoot altýndaki Recoil objesi
    [SerializeField] private CinemachineImpulseSource impulseSource;

    [Header("Hit Pause Ayarlarý")]
    [SerializeField] private float pauseDuration = 0.04f;
    [SerializeField] private float headshotPauseDuration = 0.07f;

    [Header("Sarsýntý Gücü")]
    [SerializeField] private float bodyShakeForce = 0.5f;
    [SerializeField] private float headshotShakeForce = 1.5f;
    [SerializeField] private float kickShakeForce = 1.0f;

    [Header("Recoil Ayarlarý")]
    [SerializeField] private bool useRotationKick = false;
    [SerializeField] private float returnSpeed = 18f;

    // Vektörel Sarsýntý Yönleri (Z=0, clipping imkansýz)
    private Vector3 hsDir = new Vector3(0.5f, 1f, 0f);
    private Vector3 bsDir = new Vector3(0.2f, -0.5f, 0f);

    private Vector3 recoilPositionOffset;
    private Vector3 recoilRotationOffset;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        EventManager.Player.OnAtesEdildi += TetikleCameraShake;
        EventManager.Combat.OnDusmanVuruldu += TetikleHitPauseVeSarsinti;
        EventManager.Combat.OnTekmeAtildi += TetikleTekmeSarsintisi;
    }

    private void OnDisable()
    {
        EventManager.Player.OnAtesEdildi -= TetikleCameraShake;
        EventManager.Combat.OnDusmanVuruldu -= TetikleHitPauseVeSarsinti;
        EventManager.Combat.OnTekmeAtildi -= TetikleTekmeSarsintisi;
    }

    private void LateUpdate()
    {
        // Silah tepmesi (Viewmodel üzerinden)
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

        // KRÝTÝK: Z eksenini 0'a sabitledik, clipping bitti!
        recoilPositionOffset += new Vector3(
            Random.Range(-profile.fireKickPosition.x, profile.fireKickPosition.x),
            profile.fireKickPosition.y,
            0
        );

        if (!useRotationKick) return;

        recoilRotationOffset += new Vector3(
            profile.fireKickRotation.x,
            Random.Range(-profile.fireKickRotation.y, profile.fireKickRotation.y),
            Random.Range(-profile.fireKickRotation.z, profile.fireKickRotation.z)
        );
    }

    private void TetikleHitPauseVeSarsinti(ZombieHitbox.BodyPart bodyPart)
    {
        bool isHeadshot = bodyPart == ZombieHitbox.BodyPart.Head;

        // 1. Hit Pause
        float sure = isHeadshot ? headshotPauseDuration : pauseDuration;
        StartCoroutine(HitPauseRoutine(sure));

        // 2. Vektörel Sarsýntý (Kafa/Gövde ayrýmý)
        if (impulseSource != null)
        {
            Vector3 dir = isHeadshot ? hsDir : bsDir;
            float force = isHeadshot ? headshotShakeForce : bodyShakeForce;
            impulseSource.GenerateImpulse(dir.normalized * force);
        }
    }

    private IEnumerator HitPauseRoutine(float sure)
    {
        Time.timeScale = 0.05f; // Oyunun akýþýný bozmadan vurma hissi
        yield return new WaitForSecondsRealtime(sure);
        Time.timeScale = 1f;
    }

    private void TetikleTekmeSarsintisi()
    {
        if (impulseSource != null) impulseSource.GenerateImpulse(kickShakeForce);
    }
}