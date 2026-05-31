using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class WaveSegment
{
    [Tooltip("Boþ býrakýlýrsa sadece 'sessizlik/bekleme' (Tension) süresi olarak çalýþýr.")]
    public GameObject enemyPrefab;

    [Tooltip("Bu segmentte kaç düþman doðacak?")]
    public int spawnCount = 1;

    [Tooltip("Bu segmentteki düþmanlarýn art arda doðma aralýðý (Burst için 0.2, Spread için 2 yapýn)")]
    public float spawnRate = 1f;

    [Tooltip("Bu segment BÝTTÝKTEN SONRA sýradaki segmente geçmek için beklenecek nefes alma süresi")]
    public float postSegmentDelay = 2f;
}

[CreateAssetMenu(fileName = "WaveSettings", menuName = "Scriptable Objects/WaveSettings")]
public class WaveSettings : ScriptableObject
{
    [Header("Dalga Koreografisi (Segmentler YUKARIDAN AÞAÐIYA sýrayla çalýþýr)")]
    public List<WaveSegment> segments;

    [Header("Limitler")]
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