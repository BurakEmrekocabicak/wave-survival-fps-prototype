using StarterAssets;
using System.Collections;
using UnityEngine;

public class PlayerMelee : MonoBehaviour
{
    [Header("Tekme Ayarlarý")]
    public float tekmeMenzili = 2.5f;
    public float tekmeBeklemeSuresi = 1f;
    public GameObject bacak;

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
        sonTekmeZamani = Time.time;
        EventManager.Combat.OnTekmeAtildi?.Invoke();

        if (bacak != null && kickAnimator != null)
        {
            bacak.SetActive(true);
            kickAnimator.Play("Kick");
            StopAllCoroutines();
            StartCoroutine(HideKickVisualRoutine(0.2f));
        }

        RaycastHit hit;
        if (Physics.Raycast(mainCam.transform.position, mainCam.transform.forward, out hit, tekmeMenzili))
        {
            Kalkan kalkan = hit.collider.GetComponent<Kalkan>();
            if (kalkan != null)
            {
                kalkan.TekmeYedi(mainCam.transform.forward);
                Debug.Log("Kalkan parçalandý!");

                EventManager.Combat.OnDusmanVuruldu?.Invoke();
                return;
            }

            EnemyKnockback zombiKnockback = hit.collider.GetComponent<EnemyKnockback>();
            if (zombiKnockback != null)
            {
                zombiKnockback.TekmeYedi(mainCam.transform.forward);
                Debug.Log("Zombi geriye fýrlatýldý ve sersemledi!");
                EventManager.Combat.OnDusmanVuruldu?.Invoke();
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
}