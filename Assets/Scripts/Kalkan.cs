using UnityEngine;

public class Kalkan : MonoBehaviour
{
    [Header("Kalkan Ayarları")]
    public float maxKalkanCani = 50f;
    private float currentKalkanCani;

    [Header("Fiziksel Kopma (Visual Swap)")]
    [Tooltip("Assets klasöründeki Rigidbody'li Kalkan Prefab'ını buraya sürükle")]
    public GameObject fizikselKalkanPrefab;
    public float firlatmaGucu = 15f;

    private void Start()
    {
        currentKalkanCani = maxKalkanCani;
    }

    // Weapon.cs mermi vurduğunda burayı çağıracak
    public void KalkanHasarAl(float hasar, Vector3 mermiYonu)
    {
        currentKalkanCani -= hasar;

        if (currentKalkanCani <= 0)
        {
            KalkaniKir(mermiYonu);
        }
    }

    private void KalkaniKir(Vector3 vurusYonu)
    {
        gameObject.SetActive(false);
        if (fizikselKalkanPrefab != null)
        {
            GameObject ucanKalkan = Instantiate(fizikselKalkanPrefab, transform.position, transform.rotation);
            Rigidbody rb = ucanKalkan.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 firlatmaYonu = (vurusYonu + Vector3.up * 0.5f).normalized;
                rb.AddForce(firlatmaYonu * firlatmaGucu, ForceMode.Impulse);
                rb.AddTorque(Random.insideUnitSphere * 15f, ForceMode.Impulse);
            }
            Destroy(ucanKalkan, 4f);
        }
    }
    public void TekmeYedi(Vector3 tekmeYonu)
    {
        gameObject.SetActive(false);

        if (fizikselKalkanPrefab != null)
        {
            GameObject ucanKalkan = Instantiate(fizikselKalkanPrefab, transform.position + (tekmeYonu * 0.5f), transform.rotation);

            Rigidbody rb = ucanKalkan.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 firlatmaYonu = (tekmeYonu + Vector3.up * 0.5f).normalized;
                rb.AddForce(firlatmaYonu * (firlatmaGucu * 2.5f), ForceMode.Impulse);
                rb.AddTorque(Random.insideUnitSphere * 30f, ForceMode.Impulse);
            }
            Destroy(ucanKalkan, 4f);
        }
    }
}