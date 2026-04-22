using UnityEngine;

[CreateAssetMenu(fileName = "Yeni Silah Veritabani", menuName = "Sistem/Silah Veritabani")]
public class SilahVeritabaniSO : ScriptableObject
{
    [Header("Oyunun TEK Silah Listesi")]
    public WeaponSO[] tumSilahlar;
}