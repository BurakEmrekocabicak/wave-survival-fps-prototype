using UnityEngine;
[CreateAssetMenu(fileName = "Yeni Tuzak", menuName = "Tower Defense/Tuzak Verisi")]
public class TrapSO : ScriptableObject
{
    public string tuzakAdi;
    public int fiyat;

    [Header("G�rseller")]
    public Sprite trapIcon;
    public GameObject tuzakPrefab;      
    public GameObject hologramPrefab;

    [Header("Fizik Ayarlar�")]
    public Vector3 tuzakYarimBoyut = new Vector3(1f, 1f, 1f);
}