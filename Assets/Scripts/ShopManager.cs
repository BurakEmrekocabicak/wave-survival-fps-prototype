using UnityEngine;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{
    public List<WeaponSO> allWeapons; 
    public GameObject buttonPrefab;   
    public Transform container;       

    void Start()
    {
        GenerateShop();
    }

    public void GenerateShop()
    {
     
        foreach (Transform child in container) Destroy(child.gameObject);

        foreach (WeaponSO weapon in allWeapons)
        {
           
            GameObject newBtn = Instantiate(buttonPrefab, container);

            MarketButton btnScript = newBtn.GetComponent<MarketButton>();
            btnScript.Setup(weapon);
        }
    }
}