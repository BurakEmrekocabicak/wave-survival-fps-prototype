using UnityEngine;

public class ZombieHitbox : MonoBehaviour
{
    public enum BodyPart { Head, Body, Limb }

    [Header("Hitbox Ayarlarý")]
    [Tooltip("Bu collider hangi uzva ait?")]
    public BodyPart bodyPart;


    public EnemyHealth anaSaglikScripti; 

    // Hasar hesaplamasý artýk silahýn kendisi tarafýndan yapýlýp buraya gönderilecek
    public void HasarIlet(float gerceklesecekHasar)
    {
        if (anaSaglikScripti == null)
        {
            Debug.LogWarning("Ana saðlýk scripti Hitbox'a atanmamýþ!");
            return;
        }

        anaSaglikScripti.TakeDamage((int)gerceklesecekHasar);
    }
}