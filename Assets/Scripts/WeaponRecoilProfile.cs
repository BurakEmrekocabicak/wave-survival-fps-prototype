using UnityEngine;

[CreateAssetMenu(fileName = "WeaponRecoilProfile", menuName = "Scriptable Objects/Weapon Recoil Profile")]
public class WeaponRecoilProfile : ScriptableObject
{
    [Header("Fire Kick (Impulse)")]
    public Vector3 fireKickPosition = new Vector3(0.01f, 0.015f, -0.06f);
    public Vector3 fireKickRotation = new Vector3(-2.2f, 0.8f, 0.4f);

    [Header("Recovery (Toparlanma)")]
    [Tooltip("Silah�n merkeze d�nme h�z�. K�t�/a��r silahlar i�in d���k (10-12), hafif silahlar i�in y�ksek (18-22) tutun.")]
    public float returnSpeed = 18f;
}