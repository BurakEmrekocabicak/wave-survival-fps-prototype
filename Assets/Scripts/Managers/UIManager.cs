using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Paneller & UI")]
    public TextMeshProUGUI baseCanText;
    public GameObject gameOverPanel;
    public GameObject gameWinPanel;
    public GameObject crosshairUI;
    public GameObject marketPanel;

    [Header("Dalga & S�re UI")]
    public TextMeshProUGUI dalgaBilgiText;
    public TextMeshProUGUI sayacText;

    private void OnEnable()
    {
        EventManager.Wave.OnBaseCanDegisti += UpdateBaseHealthUI;
        EventManager.Wave.OnBaseYikildi += ShowGameOverScreen;
        EventManager.Wave.OnTumDalgalarTamamlandi += ShowGameWinScreen;
        EventManager.Shop.OnMarketDurumuDegisti += ToggleMarketUI;
        EventManager.Wave.OnDalgaDegisti += UpdateDalgaUI;
        EventManager.Wave.OnMolaSayaciDegisti += UpdateSayacUI;
        EventManager.Wave.OnOzelSayacMesaji += GosterOzelMesaj;
    }

    private void OnDisable()
    {
        EventManager.Wave.OnBaseCanDegisti -= UpdateBaseHealthUI;
        EventManager.Wave.OnBaseYikildi -= ShowGameOverScreen;
        EventManager.Wave.OnTumDalgalarTamamlandi -= ShowGameWinScreen;
        EventManager.Shop.OnMarketDurumuDegisti -= ToggleMarketUI;
        EventManager.Wave.OnDalgaDegisti -= UpdateDalgaUI;
        EventManager.Wave.OnMolaSayaciDegisti -= UpdateSayacUI;
        EventManager.Wave.OnOzelSayacMesaji -= GosterOzelMesaj;
    }

    private void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (gameWinPanel != null) gameWinPanel.SetActive(false);
    }

    private void UpdateBaseHealthUI(int guncelCan) { if (baseCanText != null) baseCanText.text = "Base Health: " + guncelCan; }

    private void ShowGameOverScreen()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (crosshairUI != null) crosshairUI.SetActive(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void ShowGameWinScreen()
    {
        if (gameWinPanel != null) gameWinPanel.SetActive(true);
        if (crosshairUI != null) crosshairUI.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
    public void QuitToMainMenu() { Time.timeScale = 1f; Debug.Log("Ana Men�ye D�n�l�yor..."); }

    private void ToggleMarketUI(bool acikMi)
    {
        if (marketPanel != null) marketPanel.SetActive(acikMi);
        if (crosshairUI != null) crosshairUI.SetActive(!acikMi);
        Cursor.visible = acikMi;
        Cursor.lockState = acikMi ? CursorLockMode.None : CursorLockMode.Locked;
    }
    private void UpdateDalgaUI(int suAnki, int toplam)
    {
        if (dalgaBilgiText != null) dalgaBilgiText.text = "Wave: " + suAnki + " / " + toplam;
    }

    private void UpdateSayacUI(int kalanSaniye)
    {
        if (sayacText != null)
        {
            sayacText.color = Color.red;
            sayacText.text = "ZOMBIE ATTACK IN: " + kalanSaniye + "\n[B] TO START NOW";
        }
    }

    private void GosterOzelMesaj(string mesaj)
    {
        if (sayacText != null) sayacText.text = mesaj;
    }
}