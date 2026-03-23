using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI baseCanText;
    public GameObject gameOverPanel;
    public GameObject crosshairUI;
    public GameObject marketPanel;

    private void OnEnable()
    {
        EventManager.OnBaseCanDegisti += UpdateBaseHealthUI;
        EventManager.OnBaseYikildi += ShowGameOverScreen;
        EventManager.OnMarketDurumuDegisti += ToggleMarketUI;
    }

    private void OnDisable()
    {
        EventManager.OnBaseCanDegisti -= UpdateBaseHealthUI;
        EventManager.OnBaseYikildi -= ShowGameOverScreen;
        EventManager.OnMarketDurumuDegisti -= ToggleMarketUI;
    }

    private void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }  
    private void UpdateBaseHealthUI(int guncelCan)
    {
        if (baseCanText != null)
        {
            baseCanText.text = "Base Health: " + guncelCan;
        }
    }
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
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        // SceneManager.LoadScene("MainMenu"); 
        Debug.Log("Ana Menüye Dönülüyor...");
    }
    private void ToggleMarketUI(bool acikMi)
    {
        if (marketPanel != null) marketPanel.SetActive(acikMi);
        if (crosshairUI != null) crosshairUI.SetActive(!acikMi); // Market açýksa crosshair kapanýr

        Cursor.visible = acikMi;
        Cursor.lockState = acikMi ? CursorLockMode.None : CursorLockMode.Locked;
    }
}