using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CiviTuzagi : MonoBehaviour
{
    [Header("Tuzak Ayarlari")]
    public float hasarMiktari = 2f;
    public float hasarGecikmesi = 0.06f;
    public float beklemeSuresi = 1.5f;
    [SerializeField] private string trapTriggerSoundId = "TrapTrigger";
    [SerializeField] private GameObject trapTriggerVfxPrefab;

    [Header("Alan Tarama (OverlapBox)")]
    [Tooltip("Tuza��n hasar alan�n�n yar�m boyutu. Zemin 3x3 ise bunu 1.5, 1, 1.5 yap�n.")]
    public Vector3 hasarYarimBoyutu = new Vector3(1.5f, 1f, 1.5f);
    public Vector3 merkezOffset = new Vector3(0, 0.5f, 0);

    private Animator anim;
    private bool hazirMi = true;

    private void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (!hazirMi) return;

        EnemyHealth dusman = other.GetComponentInParent<EnemyHealth>();
        if (dusman != null)
        {    
            StartCoroutine(TuzagiTetikle());
        }
    }

    private IEnumerator TuzagiTetikle()
    {
        AudioManager.Instance.Cal3D("TrapHit",transform.position);
        hazirMi = false;

        if (anim != null) anim.SetTrigger("TrapTrigger");

        if (trapTriggerVfxPrefab != null)
        {
            GameObject fx = Instantiate(trapTriggerVfxPrefab, transform.position, Quaternion.identity);
            Destroy(fx, 1.5f);
        }
        if (AudioManager.Instance != null && !string.IsNullOrEmpty(trapTriggerSoundId))
        {
            AudioManager.Instance.Cal3D(trapTriggerSoundId, transform.position);
        }

        yield return new WaitForSeconds(hasarGecikmesi);

        // Hasar an�nda tuza��n �st�ndeki oday� (kutuyu) tarar, kim varsa vurur.
        Collider[] vurulanlar = Physics.OverlapBox(transform.position + merkezOffset, hasarYarimBoyutu, transform.rotation);
        HashSet<EnemyHealth> hasarAlanlar = new HashSet<EnemyHealth>();

        foreach (Collider col in vurulanlar)
        {
            EnemyHealth dusman = col.GetComponentInParent<EnemyHealth>();
            if (dusman != null && !hasarAlanlar.Contains(dusman) && dusman.gameObject.activeInHierarchy)
            {
                hasarAlanlar.Add(dusman);
                Vector3 vurusYonu = (dusman.transform.position - transform.position).normalized;
                dusman.TakeDamage(hasarMiktari, ZombieHitbox.BodyPart.Body, vurusYonu);
            }
        }

        yield return new WaitForSeconds(beklemeSuresi);
        hazirMi = true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Gizmos.DrawCube(transform.position + merkezOffset, hasarYarimBoyutu * 2);
    }
}