using UnityEngine;

public class ZombieHitbox : MonoBehaviour
{
    public enum BodyPart { Head, Body, Limb }

    [Header("Hitbox Ayarlarý")]
    [Tooltip("Bu collider hangi uzva ait?")]
    public BodyPart bodyPart;


    public EnemyHealth anaSaglikScripti; 

    // Hasar hesaplamasý artýk silahýn kendisi tarafýndan yapýlýp buraya gönderilecek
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