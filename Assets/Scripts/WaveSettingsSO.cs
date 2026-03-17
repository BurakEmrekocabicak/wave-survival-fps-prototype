using UnityEngine;

[CreateAssetMenu(fileName = "WaveSettings", menuName = "Scriptable Objects/WaveSettings")]
public class WaveSettings : ScriptableObject
{
    [Header("Düþman Ayarlarý")]
    public GameObject enemyPrefab;
    public int totalEnemies;
    public int maxActiveEnemies;

    [Header("Zamanlama Ayarlarý")]
    public float spawnRate;
    public float waveDuration;
}
