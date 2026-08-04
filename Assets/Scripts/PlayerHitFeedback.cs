using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHitFeedback : MonoBehaviour
{
    [Header("Kan Efekti (UI)")]
    [Tooltip("Canvas i�indeki, t�m ekran� kaplayan k�rm�z�/kanl� UI Image objesi")]
    [SerializeField] private Image damageOverlay;
    [SerializeField] private float fadeOutTime = 0.5f;

    [Header("Kamera Sars�nt�s� (Shake)")]
    [Tooltip("Oyuncunun kameras�n� (Main Camera) buraya s�r�kle")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeMagnitude = 0.15f;

    private Vector3 originalCamPos;

    private void Start()
    {
        
        if (playerCamera != null)
        {
            originalCamPos = playerCamera.localPosition;
        }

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

            playerCamera.localPosition = originalCamPos + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        playerCamera.localPosition = originalCamPos;
    }
}