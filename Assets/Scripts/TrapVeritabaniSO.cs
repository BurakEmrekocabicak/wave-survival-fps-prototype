using UnityEngine;

[CreateAssetMenu(fileName = "Yeni Tuzak Veritabani", menuName = "Sistem/Tuzak Veritabani")]
public class TrapVeritabaniSO : ScriptableObject
{
    [Header("Oyundaki tum satilabilir tuzaklar")]
    public TrapSO[] tumTuzaklar;
}
