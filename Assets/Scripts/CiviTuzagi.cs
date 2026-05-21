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

    private Animator anim;
    private bool hazirMi = true;

    private List<EnemyHealth> ustundekiDusmanlar = new List<EnemyHealth>();

    private void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        EnemyHealth dusman = other.GetComponentInParent<EnemyHealth>();

        if (dusman != null && !ustundekiDusmanlar.Contains(dusman))
        {
            ustundekiDusmanlar.Add(dusman);
            if (hazirMi)
            {
                StartCoroutine(TuzagiTetikle());
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        EnemyHealth dusman = other.GetComponentInParent<EnemyHealth>();

        if (dusman != null && ustundekiDusmanlar.Contains(dusman))
        {
            ustundekiDusmanlar.Remove(dusman);
        }
    }

    private IEnumerator TuzagiTetikle()
    {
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
        for (int i = ustundekiDusmanlar.Count - 1; i >= 0; i--)
        {
            if (ustundekiDusmanlar[i] != null && ustundekiDusmanlar[i].gameObject.activeInHierarchy)
            {
                Vector3 vurusYonu = (ustundekiDusmanlar[i].transform.position - transform.position).normalized;
                ustundekiDusmanlar[i].TakeDamage(hasarMiktari, ZombieHitbox.BodyPart.Body, vurusYonu);

                Collider col = ustundekiDusmanlar[i].GetComponent<Collider>();
                if (col != null && !col.enabled)
                {
                    ustundekiDusmanlar.RemoveAt(i);
                }
            }
            else
            {
                ustundekiDusmanlar.RemoveAt(i);
            }
        }
        yield return new WaitForSeconds(beklemeSuresi);
        hazirMi = true;
        if (ustundekiDusmanlar.Count > 0)
        {
            StartCoroutine(TuzagiTetikle());
        }
    }
}
