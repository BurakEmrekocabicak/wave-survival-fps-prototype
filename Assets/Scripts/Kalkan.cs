using UnityEngine;

public class Kalkan : MonoBehaviour
{
    [Header("Kalkan Ayarları")]
    public float maxKalkanCani = 50f;
    private float currentKalkanCani;
    public GameObject fizikselKalkanPrefab;
    public float firlatmaGucu = 15f;

    private bool kalkanDustuMu = false;

    private void OnEnable()
    {
        currentKalkanCani = maxKalkanCani;
        kalkanDustuMu = false;
        gameObject.SetActive(true);
    }

    public void KalkanHasarAl(float hasar, Vector3 mermiYonu)
    {
        if (kalkanDustuMu) return;

        currentKalkanCani -= hasar;

        if (currentKalkanCani <= 0)
        {
            KalkaniFirlat(mermiYonu, 1f, 15f);
        }
    }

    public void TekmeYedi(Vector3 tekmeYonu)
    {
        if (kalkanDustuMu) return;

        KalkaniFirlat(tekmeYonu, 2.5f, 30f);
    }
    public void ZombiOluKalkaniDusur()
    {
        if (kalkanDustuMu) return;
        KalkaniFirlat(Vector3.down, 0.1f, 5f);
    }

    private void KalkaniFirlat(Vector3 yon, float gucCarpani, float donmeSiddeti)
    {
        kalkanDustuMu = true;
        gameObject.SetActive(false);

        if (fizikselKalkanPrefab != null)
        {
            Vector3 spawnPos = transform.position + (yon * (gucCarpani > 1f ? 0.5f : 0f));

            GameObject ucanKalkan = Instantiate(fizikselKalkanPrefab, spawnPos, transform.rotation);
            Rigidbody rb = ucanKalkan.GetComponent<Rigidbody>();

            if (rb != null)
            {
                float yukariIme = gucCarpani > 0.5f ? 0.5f : 0f;
                Vector3 firlatmaYonu = (yon + Vector3.up * yukariIme).normalized;

                rb.AddForce(firlatmaYonu * (firlatmaGucu * gucCarpani), ForceMode.Impulse);
                rb.AddTorque(Random.insideUnitSphere * donmeSiddeti, ForceMode.Impulse);
            }

            Destroy(ucanKalkan, 4f);
        }
    }
}