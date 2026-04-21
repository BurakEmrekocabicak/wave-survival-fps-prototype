using UnityEngine;

public class MarketEtkilesim : MonoBehaviour
{
    private bool marketAcikMi = false;

    void Update()
    {
        if (GameManager.Instance.anlikDurum != GameManager.OyunDurumu.Oynaniyor && !marketAcikMi) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!marketAcikMi) MarketiAcmayiDene();
            else MarketiKapat();
        }
    }

    void MarketiAcmayiDene()
    {
        RaycastHit hit;
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, 3f))
        {
            if (hit.collider.CompareTag("Market"))
            {
                marketAcikMi = true;
                EventManager.Shop.OnMarketDurumuDegisti?.Invoke(true);
            }
        }
    }

    void MarketiKapat()
    {
        marketAcikMi = false;
        EventManager.Shop.OnMarketDurumuDegisti?.Invoke(false);
    }
}