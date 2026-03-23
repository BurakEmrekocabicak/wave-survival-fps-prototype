using StarterAssets;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMelee : MonoBehaviour
{
    public float tekmeMenzili = 2.5f;
    public float tekmeBeklemeSuresi = 1f;
    public GameObject bacak;
    private Animator kickAnimator;

    private float sonTekmeZamani = 0f;
    private StarterAssetsInputs input;

    private void Awake()
    {
        input = GetComponent<StarterAssetsInputs>();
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
        Debug.Log("Sparta Tekmesi Atýldý!");
        if (bacak != null && kickAnimator != null)
        {
            bacak.SetActive(true);
            kickAnimator.Play("Kick");
            Invoke("HideKickVisual", 0.2f);
        }
        RaycastHit hit;
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, tekmeMenzili))
        {
            Kalkan kalkan = hit.collider.GetComponent<Kalkan>();

            if (kalkan != null)
            {
                kalkan.TekmeYedi(Camera.main.transform.forward);
                Debug.Log("Kalkan parçalandý!");
                return;
            }
            EnemyKnockback zombiKnockback = hit.collider.GetComponent<EnemyKnockback>();

            if (zombiKnockback != null)
            {
                zombiKnockback.TekmeYedi(Camera.main.transform.forward);
                Debug.Log("Zombi geriye fýrlatýldý ve sersemledi!");
            }
        }
    }
    private void HideKickVisual()
    {
        if (bacak != null)
        {
            bacak.SetActive(false); 
        }
    }
}