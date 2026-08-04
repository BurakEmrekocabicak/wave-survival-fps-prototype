using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class WaveSegment
{
  
    public GameObject enemyPrefab;

 
    public int spawnCount = 1;

  
    public float spawnRate = 1f;

    public float postSegmentDelay = 2f;
}

[CreateAssetMenu(fileName = "WaveSettings", menuName = "Scriptable Objects/WaveSettings")]
public class WaveSettings : ScriptableObject
{
  
    public List<WaveSegment> segments;

  
    public int maxActiveEnemies = 15;

    public int GetTotalEnemyCount()
    {
        int total = 0;
        foreach (var segment in segments)
        {
            if (segment.enemyPrefab != null)
            {
                total += segment.spawnCount;
            }
        }
        return total;
    }
}