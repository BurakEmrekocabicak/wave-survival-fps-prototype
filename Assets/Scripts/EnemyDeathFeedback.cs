using System.Collections;
using UnityEngine;

public class EnemyDeathFeedback : MonoBehaviour
{
    [SerializeField] private bool useDeathPush = true; // Bunu aç, hissiyatýn temeli bu.
    [SerializeField] private float normalPushDistance = 0.45f;
    [SerializeField] private float headshotPushDistance = 0.85f;
    [SerializeField] private float pushDuration = 0.14f;
    [SerializeField] private float normalAnimSpeed = 1.15f;
    [SerializeField] private float headshotAnimSpeed = 1.3f;
    [SerializeField] private string headshotDeathSoundId = "HeadshotKill";

    // Not: Enum ismi projendeki ZombieHitbox yapýsýna göre BodyPart veya HitboxType olabilir.
    public void PlayDeath(ZombieHitbox.BodyPart bodyPart, Vector3 hitDirection, Animator animator)
    {
        bool headshot = (bodyPart == ZombieHitbox.BodyPart.Head);

        if (animator != null)
        {
            animator.speed = headshot ? headshotAnimSpeed : normalAnimSpeed;
        }

        if (headshot && AudioManager.Instance != null && !string.IsNullOrEmpty(headshotDeathSoundId))
        {
            AudioManager.Instance.Cal3D(headshotDeathSoundId, transform.position);
        }

        if (!useDeathPush) return;

        // Ýtme vektörünü hesapla (Sadece X ve Z ekseninde). Vuruþ yönü yoksa doðrudan arkaya it.
        Vector3 yon = hitDirection.sqrMagnitude > 0.01f ? hitDirection : -transform.forward;
        yon.y = 0f;
        if (yon.sqrMagnitude < 0.01f) yon = -transform.forward;
        yon.Normalize();

        float pushDist = headshot ? headshotPushDistance : normalPushDistance;
        StartCoroutine(DeathPushRoutine(yon * pushDist));
    }

    private IEnumerator DeathPushRoutine(Vector3 worldOffset)
    {
        Vector3 baslangic = transform.position;
        Vector3 hedef = baslangic + worldOffset;
        float elapsed = 0f;

        while (elapsed < pushDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / pushDuration;

            // KÝRLETÝCÝ DEÐÝL: Sadece ana transformun X ve Z koordinatlarýný kaydýrýyoruz.
            // Y koordinatý kendi yerinde kalýr, görsel ofset (LateUpdate) ise kendi iþini yapmaya devam eder.
            Vector3 yeniPozisyon = Vector3.Lerp(baslangic, hedef, t);
            transform.position = new Vector3(yeniPozisyon.x, transform.position.y, yeniPozisyon.z);

            yield return null;
        }
    }
}