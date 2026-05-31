using UnityEngine;

public class ZombieHitbox : MonoBehaviour
{
    public enum BodyPart { Head, Body, Limb }

    [Header("Hitbox Ayarlar�")]
    [Tooltip("Bu collider hangi uzva ait?")]
    public BodyPart bodyPart;


    public EnemyHealth anaSaglikScripti; 

    // Hasar hesaplamas� art�k silah�n kendisi taraf�ndan yap�l�p buraya g�nderilecek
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