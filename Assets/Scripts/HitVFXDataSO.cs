using UnityEngine;

[CreateAssetMenu(fileName = "New HitFXData", menuName = "Scriptable Objects/VFX")]
public class HitFXDataSO : ScriptableObject
{
    [System.Serializable]
    public struct PhysicsMaterialPrefabMap
    {
        // 3D fizik materyali
        public PhysicsMaterial surfaceMaterial;

        public GameObject hitVFXPrefab;
    }

    [Header("Yüzey Efekt Eþleþtirmeleri")]
    [Tooltip("Varsayýlan Physics Material efekti")]
    public GameObject defaultHitVFX;

    [Tooltip("Özel yüzey efektleri")]
    public PhysicsMaterialPrefabMap[] surfaceSpecificFX;

    public GameObject GetVFXBySurface(PhysicsMaterial surfaceMat)
    {
        if (surfaceMat == null)
            return defaultHitVFX;

        foreach (var map in surfaceSpecificFX)
        {
            if (map.surfaceMaterial == surfaceMat)
            {
                return map.hitVFXPrefab;
            }
        }

        return defaultHitVFX;
    }
}