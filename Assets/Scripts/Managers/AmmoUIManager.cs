using UnityEngine;
using TMPro;

public class AmmoUIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI ammoText;
    private Color defaultColor = Color.white;

    private void OnEnable()
    {
        EventManager.Player.OnMermiDegisti += UpdateAmmoText;
        EventManager.Player.OnReloadBasladi += ShowReloadingText;
        EventManager.Player.OnAmmoPanicStateChanged += HandlePanicVisuals;
    }

    private void OnDisable()
    {
        EventManager.Player.OnMermiDegisti -= UpdateAmmoText;
        EventManager.Player.OnReloadBasladi -= ShowReloadingText;
        EventManager.Player.OnAmmoPanicStateChanged -= HandlePanicVisuals;
    }

    private void Start()
    {
        if (ammoText != null)
            defaultColor = ammoText.color;
    }

    private void UpdateAmmoText(int currentMag, int totalAmmo)
    {
        if (ammoText != null)
        {
            ammoText.text = currentMag + " / " + totalAmmo;
        }
    }

    private void ShowReloadingText()
    {
        if (ammoText != null)
        {
            ammoText.text = "Reloading...";
        }
    }

    private void HandlePanicVisuals(bool isPanic)
    {
        if (ammoText != null)
        {
            ammoText.color = isPanic ? Color.red : defaultColor;
        }
    }
}