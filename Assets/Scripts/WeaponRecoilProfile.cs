using UnityEngine;

[CreateAssetMenu(fileName = "WeaponRecoilProfile", menuName = "Scriptable Objects/Weapon Recoil Profile")]
public class WeaponRecoilProfile : ScriptableObject
{
    public Vector3 fireKickPosition = new Vector3(0.01f, 0.015f, -0.06f);
    public Vector3 fireKickRotation = new Vector3(-2.2f, 0.8f, 0.4f);

    public float returnSpeed = 18f;
}