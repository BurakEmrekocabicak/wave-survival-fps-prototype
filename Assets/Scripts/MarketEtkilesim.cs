using UnityEngine;

public class MarketEtkilesim : MonoBehaviour
{
    [Header("Arayüz (UI) Baðlantýlarý")]
    public GameObject marketPanel;   
    public GameObject crosshairImage;  

    [Header("Karakter Kontrolü (Dondurmak Ýçin)")]
    public MonoBehaviour oyuncuHareketScripti;
    public MonoBehaviour kameraDonmeScripti;
    public ActiveWeapon aktifSilahScripti;

    private bool marketAcikMi = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!marketAcikMi)
            {
                MarketiAcmayiDene();
            }
            else
            {
                MarketiKapat();
            }
        }
    }

    void MarketiAcmayiDene()
    {
       
        RaycastHit hit;
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, 3f))
        {
            if (hit.collider.CompareTag("Market"))
            {
                MarketiAc();
            }
        }
    }

    void MarketiAc()
    {
        marketAcikMi = true;
        marketPanel.SetActive(true);
        if (crosshairImage != null) crosshairImage.SetActive(false);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        if (oyuncuHareketScripti != null) oyuncuHareketScripti.enabled = false;
        if (kameraDonmeScripti != null) kameraDonmeScripti.enabled = false;
        if (aktifSilahScripti != null) aktifSilahScripti.enabled = false;
    }

    void MarketiKapat()
    {
        marketAcikMi = false;
        marketPanel.SetActive(false);
        if (crosshairImage != null) crosshairImage.SetActive(true);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        if (oyuncuHareketScripti != null) oyuncuHareketScripti.enabled = true;
        if (kameraDonmeScripti != null) kameraDonmeScripti.enabled = true;
        if (aktifSilahScripti != null) aktifSilahScripti.enabled = true;
    }
}