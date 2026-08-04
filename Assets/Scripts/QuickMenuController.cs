using UnityEngine;
using UnityEngine.UI;

public class QuickMenuController : MonoBehaviour
{
    [Header("UI Referanslar�")]
    public GameObject quickMenuPanel;

    [Header("Buton Arka Planlar� (Image)")]
    public Image ammoBackground;  
    public Image healthBackground;
    public Image trapBackground; 

    [Header("G�rsel Ayarlar")]
    public Color normalColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    public Color highlightColor = new Color(0.8f, 0.1f, 0.1f, 0.9f); 

    private bool isMenuOpen = false;
    private Vector2 mouseInputAccumulated = Vector2.zero;
    private int selectedIndex = -1; // 0: Ammo, 1: Health, 2: Trap, -1: Hi�biri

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

        EventManager.Shop.OnMarketDurumuDegisti?.Invoke(true);
    }

    private void CloseMenu()
    {
        isMenuOpen = false;
        quickMenuPanel.SetActive(false);
        Time.timeScale = 1f;

        EventManager.Shop.OnMarketDurumuDegisti?.Invoke(false);
    }

    private void HandleRadialSelection()
    {
        float mx = Input.GetAxisRaw("Mouse X");
        float my = Input.GetAxisRaw("Mouse Y");
        mouseInputAccumulated += new Vector2(mx, my);

        if (mouseInputAccumulated.magnitude < 15f)
        {
            selectedIndex = -1;
            ResetHighlights();
            return;
        }

        float angle = Mathf.Atan2(mouseInputAccumulated.y, mouseInputAccumulated.x) * Mathf.Rad2Deg;

        ResetHighlights();

        if (angle > -45f && angle <= 45f)
        {
            selectedIndex = 2;
            if (trapBackground != null) trapBackground.color = highlightColor;
        }
    
        else if (angle > 45f && angle <= 135f)
        {
            selectedIndex = 1;
            if (healthBackground != null) healthBackground.color = highlightColor;
        }
      
        else if (angle > 135f || angle <= -135f)
        {
            selectedIndex = 0;
            if (ammoBackground != null) ammoBackground.color = highlightColor;
        }
       
        else
        {
            selectedIndex = -1;
        }                                            //burayi calisacagim ?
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

       
        mouseInputAccumulated = Vector2.zero;
        ResetHighlights();
    }
}