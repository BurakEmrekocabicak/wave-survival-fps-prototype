using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CiviTuzagi : MonoBehaviour
{
    [Header("Tuzak Ayarlarý")]
    public float hasarMiktari = 2f;
    public float hasarGecikmesi = 0.2f;
    public float beklemeSuresi = 1.5f;

    private Animator anim;
    private bool hazirMi = true;

    private List<EnemyHealth> ustundekiDusmanlar = new List<EnemyHealth>();

    private void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Tuzaða þu an biri bastý: " + other.gameObject.name);
        EnemyHealth dusman = other.GetComponent<EnemyHealth>();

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
        EnemyHealth dusman = other.GetComponent<EnemyHealth>();

        if (dusman != null && ustundekiDusmanlar.Contains(dusman))
        {
            ustundekiDusmanlar.Remove(dusman);
        }
    }

    private IEnumerator TuzagiTetikle()
    {
        hazirMi = false;

        if (anim != null) anim.SetTrigger("TrapTrigger");

        yield return new WaitForSeconds(hasarGecikmesi);
        for (int i = ustundekiDusmanlar.Count - 1; i >= 0; i--)
        {
            if (ustundekiDusmanlar[i] != null && ustundekiDusmanlar[i].gameObject.activeInHierarchy)
            {
                //TakeDamage fonksiyonunu çaðýrýyoruz
                ustundekiDusmanlar[i].TakeDamage(hasarMiktari);
                if (!ustundekiDusmanlar[i].GetComponent<Collider>().enabled)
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