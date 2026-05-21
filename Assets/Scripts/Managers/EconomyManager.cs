using UnityEngine;
using TMPro;

public class EconomyManager : MonoBehaviour
{
    public static EconomyManager Instance;
    public int guncelPara = 0;
    public TextMeshProUGUI paraText;
    private void Awake()
    {
        if (Instance == null) Instance = this;

        else
        {
            Destroy(gameObject);
        }
        
    }
    private void Start()
    {
        ParaGuncelleUI();
    }
    public void ParaEkle(int miktar)
    {
        guncelPara += miktar;
        ParaGuncelleUI();
    }

    private void OnEnable()
    {
        EventManager.Combat.OnDusmanOldu += ParaEkle;
    }

    private void OnDisable()
    {
        EventManager.Combat.OnDusmanOldu -= ParaEkle;
    }





    public bool ParaHarcaDene(int miktar)
    {
        if (miktar < 0) return false;
        if (guncelPara < miktar) return false;

        guncelPara -= miktar;
        ParaGuncelleUI();
        return true;
    }

    public void ParaHarca(int miktar)
    {
        if (ParaHarcaDene(miktar))
        {
            return;
        }
    }
    void ParaGuncelleUI()
    {
        paraText.text = "Gold: " + guncelPara.ToString();

    }

}

