using UnityEngine;
using System.Collections;
using Cinemachine;

public class GameFeelManager : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float shakeDuration = 0.15f;
    [SerializeField] private float shake = 0.1f;
    [SerializeField] private float pauseDuration = 0.07f;
    private Vector3 originalCameraPos;

    private CinemachineImpulseSource impulseSource;

    private void Awake()
    {
        if (cameraTransform == null) cameraTransform = Camera.main.transform;
        originalCameraPos = cameraTransform.localPosition;
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    private void OnEnable()
    {
        EventManager.Player.OnAtesEdildi += TetikleCameraShake;
        EventManager.Combat.OnDusmanVuruldu += TetikleHitPause;
        EventManager.Combat.OnTekmeAtildi += TetikleEkranSarsintisi;
    }

    private void OnDisable()
    {
        EventManager.Player.OnAtesEdildi -= TetikleCameraShake;
        EventManager.Combat.OnDusmanVuruldu -= TetikleHitPause;
        EventManager.Combat.OnTekmeAtildi -= TetikleEkranSarsintisi;
    }

    private void TetikleCameraShake()
    {
        StopAllCoroutines();
        StartCoroutine(CameraShakeRoutine());
    }

    private IEnumerator CameraShakeRoutine()
    {
        float elapsed = 0.0f;

        Vector3 recoilPos = originalCameraPos + new Vector3(
            Random.Range(-shake, shake) * 0.2f,
            shake * 0.5f, -shake
        );

        float attackTime = shakeDuration * 0.3f;
        while (elapsed < attackTime)
        {
            cameraTransform.localPosition = Vector3.Lerp(originalCameraPos, recoilPos, elapsed / attackTime);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        elapsed = 0.0f;
        float decayTime = shakeDuration * 0.7f;
        while (elapsed < decayTime)
        {
            cameraTransform.localPosition = Vector3.Lerp(recoilPos, originalCameraPos, elapsed / decayTime);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        cameraTransform.localPosition = originalCameraPos;
    }

    private void TetikleHitPause()
    {
        StartCoroutine(HitPauseRoutine());
    }

    private IEnumerator HitPauseRoutine()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(pauseDuration);
        Time.timeScale = 1f;
    }

    private void TetikleEkranSarsintisi()
    {
        if (impulseSource != null) impulseSource.GenerateImpulse(1f);
    }
}