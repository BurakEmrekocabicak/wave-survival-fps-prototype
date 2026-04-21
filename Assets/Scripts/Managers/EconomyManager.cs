using UnityEngine;
using TMPro;
using System.Runtime.CompilerServices;
using UnityEditor.ShaderKeywordFilter;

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





    public void ParaHarca(int miktar)
    {
        if (guncelPara >= miktar)
        {
            guncelPara -= miktar;

            ParaGuncelleUI();
        }
    }
    void ParaGuncelleUI()
    {
        paraText.text = "Gold: " + guncelPara.ToString();

    }

}

