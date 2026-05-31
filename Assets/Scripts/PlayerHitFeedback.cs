using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHitFeedback : MonoBehaviour
{
    [Header("Kan Efekti (UI)")]
    [Tooltip("Canvas içindeki, tüm ekraný kaplayan kýrmýzý/kanlý UI Image objesi")]
    [SerializeField] private Image damageOverlay;
    [SerializeField] private float fadeOutTime = 0.5f;

    [Header("Kamera Sarsýntýsý (Shake)")]
    [Tooltip("Oyuncunun kamerasýný (Main Camera) buraya sürükle")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeMagnitude = 0.15f;

    private Vector3 originalCamPos;

    private void Start()
    {
        // Kameranýn baþlangýç lokal pozisyonunu kaydet
        if (playerCamera != null)
        {
            originalCamPos = playerCamera.localPosition;
        }

        // Oyun baþlarken kan efekti tamamen þeffaf olsun
        if (damageOverlay != null)
        {
            damageOverlay.color = new Color(1, 0, 0, 0);
        }
    }

    public void PlayHitFeedback()
    {
        StopAllCoroutines();

        if (damageOverlay != null) StartCoroutine(FlashRed());
        if (playerCamera != null) StartCoroutine(CameraShake());
    }

    private IEnumerator FlashRed()
    {
        // Vurulduðu an anýnda %40 opak kýrmýzý (Alpha: 0.4)
        damageOverlay.color = new Color(1, 0, 0, 0.4f);

        float t = 0;
        while (t < fadeOutTime)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(0.4f, 0f, t / fadeOutTime);
            damageOverlay.color = new Color(1, 0, 0, alpha);
            yield return null;
        }

        damageOverlay.color = new Color(1, 0, 0, 0);
    }

    private IEnumerator CameraShake()
    {
        float elapsed = 0.0f;
        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;

            // Sadece X ve Y ekseninde ani lokal sarsýntý
            playerCamera.localPosition = originalCamPos + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Sarsýntý bitince kamerayý orijinal yerine tam oturt
        playerCamera.localPosition = originalCamPos;
    }
}