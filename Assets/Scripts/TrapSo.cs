using UnityEngine;
[CreateAssetMenu(fileName = "Yeni Tuzak", menuName = "Tower Defense/Tuzak Verisi")]
public class TrapSO : ScriptableObject
{
    public string tuzakAdi;
    public int fiyat;

    [Header("Görseller")]
    public GameObject tuzakPrefab;      
    public GameObject hologramPrefab;

    [Header("Fizik Ayarlarý")]
    public Vector3 tuzakYarimBoyut = new Vector3(1f, 1f, 1f);
}