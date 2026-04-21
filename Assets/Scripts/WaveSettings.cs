using UnityEngine;
[System.Serializable]
public class WaveEnemySetup
{
    public GameObject enemyPrefab;
    public int spawnCount; 
}

[CreateAssetMenu(fileName = "WaveSettings", menuName = "Scriptable Objects/WaveSettings")]
public class WaveSettings : ScriptableObject
{
    [Header("Dalga Düþmanlarý")]
    public WaveEnemySetup[] enemies;

    [Header("Limitler ve Zamanlama")]
    public int maxActiveEnemies = 10; 
    public float spawnRate = 2f;
    public int GetTotalEnemyCount()
    {
        int total = 0;
        foreach (var enemy in enemies)
        {
            total += enemy.spawnCount;
        }
        return total;
    }
}