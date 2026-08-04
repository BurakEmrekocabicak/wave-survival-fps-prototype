using UnityEngine;

[CreateAssetMenu(fileName = "New HitFXData", menuName = "Scriptable Objects/VFX")]
public class HitFXDataSO : ScriptableObject
{
    [System.Serializable]
    public struct PhysicsMaterialPrefabMap
    {
        public PhysicsMaterial surfaceMaterial;

        public GameObject hitVFXPrefab;
    }

    [Header("Y�zey Efekt E�le�tirmeleri")]
    [Tooltip("Varsay�lan Physics Material efekti")]
    public GameObject defaultHitVFX;

    [Tooltip("�zel y�zey efektleri")]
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