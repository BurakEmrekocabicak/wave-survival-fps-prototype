using UnityEngine;

[CreateAssetMenu(fileName = "New HitFXData", menuName = "Scriptable Objects/VFX")]
public class HitFXDataSO : ScriptableObject
{
    [System.Serializable]
    public struct PhysicsMaterialPrefabMap
    {
        // PhysicMaterial 2d bu 3d
        public PhysicsMaterial surfaceMaterial;
        public GameObject hitVFXPrefab;
    }

    [Header("Yüzey Efekt Eþleþtirmeleri")]
    [Tooltip("Varsayýlan (Default) Physics Material yüzeyine sahip objeler için kullanýlacak efekt.")]
    public GameObject defaultHitVFX;

    [Tooltip("Farklý Physics Material'lara sahip yüzeyler için özel efektler.")]
    public PhysicsMaterialPrefabMap[] surfaceSpecificFX;

    public GameObject GetVFXBySurface(PhysicsMaterial surfaceMat)
    {
        if (surfaceMat == null) return defaultHitVFX;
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