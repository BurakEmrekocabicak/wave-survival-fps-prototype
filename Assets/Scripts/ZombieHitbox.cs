using UnityEngine;

public class ZombieHitbox : MonoBehaviour
{
    public enum BodyPart { Head, Body, Limb }

    [Header("Hitbox Ayarlar�")]
    public BodyPart bodyPart;


    public EnemyHealth anaSaglikScripti; 

    public void HasarIlet(float gerceklesecekHasar, Vector3 vurusYonu)
    {
        if (anaSaglikScripti == null)
        {
            Debug.LogWarning("Ana saglik scripti Hitbox'a atanmamis!");
            return;
        }

        anaSaglikScripti.TakeDamage(gerceklesecekHasar, bodyPart, vurusYonu);
    }
}