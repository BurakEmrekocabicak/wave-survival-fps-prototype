using UnityEngine;
using TMPro; 

public class AmmoUIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI ammoText;

    private void OnEnable()
    {
        EventManager.OnMermiDegisti += UpdateAmmoText;
        EventManager.OnReloadBasladi += ShowReloadingText;
    }

    private void OnDisable()
    {
        EventManager.OnMermiDegisti -= UpdateAmmoText;
        EventManager.OnReloadBasladi -= ShowReloadingText;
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
}