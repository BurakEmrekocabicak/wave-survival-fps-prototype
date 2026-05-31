using StarterAssets;
using System.Collections;
using UnityEngine;

public class PlayerKick : MonoBehaviour
{
    [Header("Tekme Ayarlar�")]
    public float tekmeMenzili = 2.5f;
    public float tekmeYaricapi = 0.5f;
    public float tekmeBeklemeSuresi = 1f;
    public GameObject bacak;
    public LayerMask tekmeKatmanlari = ~0;

    private Animator kickAnimator;
    private float sonTekmeZamani = 0f;
    private StarterAssetsInputs input;
    private Camera mainCam;

    private void Awake()
    {
        input = GetComponent<StarterAssetsInputs>();
        mainCam = Camera.main;

        if (bacak != null)
        {
            kickAnimator = bacak.GetComponent<Animator>();
        }
    }

    private void Update()
    {
        if (input.kick && Time.time >= sonTekmeZamani + tekmeBeklemeSuresi)
        {
            TekmeAtmayiDene();
            input.kick = false;
        }
    }

    private void TekmeAtmayiDene()
    {
        AudioManager.Instance.Cal2D("Kick");
        sonTekmeZamani = Time.time;
        EventManager.Combat.OnTekmeAtildi?.Invoke();

        if (bacak != null && kickAnimator != null)
        {
            bacak.SetActive(true);
            kickAnimator.Play("Kick");
            StopAllCoroutines();
            StartCoroutine(HideKickVisualRoutine(0.2f));
        }

        RaycastHit[] hits = Physics.SphereCastAll(mainCam.transform.position, tekmeYaricapi, mainCam.transform.forward, tekmeMenzili, tekmeKatmanlari);
        bool kalkanKirildi = false;

        foreach (RaycastHit hit in hits)
        {
            Kalkan kalkan = hit.collider.GetComponentInParent<Kalkan>();
            if (kalkan != null)
            {
                AudioManager.Instance.Cal2D("ShieldHit");
                kalkan.TekmeYedi(mainCam.transform.forward);
                Debug.Log("Kalkan par�aland�!");
                EventManager.Combat.OnDusmanVuruldu?.Invoke(ZombieHitbox.BodyPart.Body);
                kalkanKirildi = true;
                break;
            }
        }

        if (!kalkanKirildi)
        {
            foreach (RaycastHit hit in hits)
            {
                EnemyKnockback zombiKnockback = hit.collider.GetComponentInParent<EnemyKnockback>();
                if (zombiKnockback != null)
                {
                    zombiKnockback.TekmeYedi(mainCam.transform.forward);
                    Debug.Log("Zombi geriye f�rlat�ld� ve sersemledi!");
                    EventManager.Combat.OnDusmanVuruldu?.Invoke(ZombieHitbox.BodyPart.Body);
                    break;
                }
            }
        }
    }

    private IEnumerator HideKickVisualRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (bacak != null)
        {
            bacak.SetActive(false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (mainCam != null)
        {
            Gizmos.color = Color.red;
            Vector3 bitisNoktasi = mainCam.transform.position + mainCam.transform.forward * tekmeMenzili;
            Gizmos.DrawLine(mainCam.transform.position, bitisNoktasi);
            Gizmos.DrawWireSphere(bitisNoktasi, tekmeYaricapi);
        }
    }
}