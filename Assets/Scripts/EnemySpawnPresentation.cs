using System.Collections;
using UnityEngine;

/// <summary>
/// Dalga spawn'inda WaveManager tarafindan cagrilir (obje henuz inactive iken coroutine WaveManager'da kosar).
/// </summary>
public class EnemySpawnPresentation : MonoBehaviour
{
    [Header("Spawn Juice")]
    [SerializeField] private float introDuration = 0.28f;
    [SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField] private GameObject spawnVfxPrefab;
    [SerializeField] private string spawnSoundId = "ZombieSpawn";
    [SerializeField] private bool useScalePop = true;

    private Vector3 prefabLocalScale;

    private void Awake()
    {
        prefabLocalScale = transform.localScale;
    }

    public float IntroDuration => introDuration;

    public void PlaySpawnVfxAndSound(Vector3 worldPosition)
    {
        if (spawnVfxPrefab != null)
        {
            GameObject fx = Instantiate(spawnVfxPrefab, worldPosition, Quaternion.identity);
            Destroy(fx, 2f);
        }

        if (AudioManager.Instance != null && !string.IsNullOrEmpty(spawnSoundId))
        {
            AudioManager.Instance.Cal3D(spawnSoundId, worldPosition);
        }
        // spawnSoundId bos birakilirsa ses calinmaz (konsol uyarisi yok)
    }

    public IEnumerator ScalePopRoutine()
    {
        if (!useScalePop)
        {
            transform.localScale = prefabLocalScale;
            yield break;
        }

        Transform target = transform;
        Vector3 hedefScale = prefabLocalScale;
        if (hedefScale.sqrMagnitude < 0.001f) hedefScale = Vector3.one;

        target.localScale = Vector3.zero;
        float elapsed = 0f;

        while (elapsed < introDuration)
        {
            elapsed += Time.deltaTime;
            float t = introDuration > 0f ? elapsed / introDuration : 1f;
            float curveT = scaleCurve.Evaluate(t);
            target.localScale = hedefScale * curveT;
            yield return null;
        }

        target.localScale = hedefScale;
    }
}
