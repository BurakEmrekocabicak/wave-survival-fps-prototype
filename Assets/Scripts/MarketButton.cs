using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MarketButton : MonoBehaviour
{
    private WeaponSO myWeapon;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI priceText;
    public Button buyButton;

    public void Setup(WeaponSO weapon)
    {
        myWeapon = weapon;
        nameText.text = weapon.weaponName;
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (myWeapon.isUnlocked)
        {
            priceText.text = "ALINDI";
            buyButton.interactable = false;
        }
        else
        {
            priceText.text = myWeapon.price + " Altýn";
            buyButton.interactable = true;
        }
    }

    public void OnClickBuy()
    {
        if (EconomyManager.Instance.guncelPara >= myWeapon.price)
        {
            EconomyManager.Instance.ParaHarca(myWeapon.price);
            myWeapon.isUnlocked = true;
            RefreshUI();

            
            Debug.Log(myWeapon.weaponName + " Satýn Alýndý!");
        }
    }
}