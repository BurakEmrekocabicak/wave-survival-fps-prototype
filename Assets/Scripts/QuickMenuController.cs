using UnityEngine;
using UnityEngine.UI;

public class QuickMenuController : MonoBehaviour
{
    [Header("UI Referanslarý")]
    public GameObject quickMenuPanel;

    [Header("Buton Arka Planlarý (Image)")]
    public Image ammoBackground;   // Sol Buton
    public Image healthBackground; // Üst Buton
    public Image trapBackground;   // Sað Buton

    [Header("Görsel Ayarlar")]
    public Color normalColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    public Color highlightColor = new Color(0.8f, 0.1f, 0.1f, 0.9f); // Seçildiðinde kýrmýzýmsý/belirgin renk

    private bool isMenuOpen = false;
    private Vector2 mouseInputAccumulated = Vector2.zero;
    private int selectedIndex = -1; // 0: Ammo, 1: Health, 2: Trap, -1: Hiçbiri

    private void Start()
    {
        quickMenuPanel.SetActive(false);
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.anlikDurum != GameManager.OyunDurumu.Oynaniyor)
        {
            if (isMenuOpen) CloseMenu();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            OpenMenu();
        }
        else if (Input.GetKeyUp(KeyCode.Tab))
        {
            CloseMenu();
        }

        if (isMenuOpen)
        {
            HandleRadialSelection();

            // Sol týk ile seçili olaný satýn al
            if (Input.GetMouseButtonDown(0) && selectedIndex != -1)
            {
                SatinAlTetikle();
            }
        }
    }

    private void OpenMenu()
    {
        isMenuOpen = true;
        quickMenuPanel.SetActive(true);
        Time.timeScale = 0.15f;

        mouseInputAccumulated = Vector2.zero;
        ResetHighlights();

        // SÝSTEM KÝLÝDÝ: Menü açýldýðýnda silahý ve kamerayý sustur
        EventManager.Shop.OnMarketDurumuDegisti?.Invoke(true);
    }

    private void CloseMenu()
    {
        isMenuOpen = false;
        quickMenuPanel.SetActive(false);
        Time.timeScale = 1f;

        // SÝSTEM KÝLÝDÝ AÇ: Menü kapandýðýnda silahý ve kamerayý geri ver
        EventManager.Shop.OnMarketDurumuDegisti?.Invoke(false);
    }

    private void HandleRadialSelection()
    {
        // Farenin anlýk hareketini (raw delta) biriktir
        float mx = Input.GetAxisRaw("Mouse X");
        float my = Input.GetAxisRaw("Mouse Y");
        mouseInputAccumulated += new Vector2(mx, my);

        // Ölü bölge (Deadzone) - Fareyi çok az oynatýnca rastgele seçim yapmasýný engeller
        if (mouseInputAccumulated.magnitude < 15f)
        {
            selectedIndex = -1;
            ResetHighlights();
            return;
        }

        // Farenin merkezden hangi açýya gittiðini hesapla (-180 ile 180 derece arasý)
        float angle = Mathf.Atan2(mouseInputAccumulated.y, mouseInputAccumulated.x) * Mathf.Rad2Deg;

        ResetHighlights();

        // Sað (Tuzak) | -45 ile 45 derece arasý
        if (angle > -45f && angle <= 45f)
        {
            selectedIndex = 2;
            if (trapBackground != null) trapBackground.color = highlightColor;
        }
        // Üst (Can) | 45 ile 135 derece arasý
        else if (angle > 45f && angle <= 135f)
        {
            selectedIndex = 1;
            if (healthBackground != null) healthBackground.color = highlightColor;
        }
        // Sol (Mermi) | 135'ten büyük veya -135'ten küçük
        else if (angle > 135f || angle <= -135f)
        {
            selectedIndex = 0;
            if (ammoBackground != null) ammoBackground.color = highlightColor;
        }
        // Alt (Ýptal) | -135 ile -45 arasý
        else
        {
            selectedIndex = -1; // Seçim iptal
        }
    }

    private void ResetHighlights()
    {
        if (ammoBackground != null) ammoBackground.color = normalColor;
        if (healthBackground != null) healthBackground.color = normalColor;
        if (trapBackground != null) trapBackground.color = normalColor;
    }

    private void SatinAlTetikle()
    {
        if (ShopManager.Instance == null) return;

        if (selectedIndex == 0) ShopManager.Instance.BuyAmmoQuick();
        else if (selectedIndex == 1) ShopManager.Instance.BuyHealthQuick();
        else if (selectedIndex == 2) ShopManager.Instance.BuyTrapQuick();

        // Satýn aldýktan sonra ivmeyi sýfýrla, oyuncuyu yeni bir hareket yapmaya zorla (spam engeli)
        mouseInputAccumulated = Vector2.zero;
        ResetHighlights();
    }
}