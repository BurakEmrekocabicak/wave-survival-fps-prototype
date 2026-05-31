using UnityEngine;
using StarterAssets; // FirstPersonController'ý kapatmak için

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] float playerHealth = 100f; 
    bool isPlayerDead;

    // Vuruþ hissiyatý eklentisi (varsa)
    private PlayerHitFeedback hitFeedback;

    private void Start()
    {
        isPlayerDead = false;
        hitFeedback = GetComponent<PlayerHitFeedback>();
    }

    public void TakeDamage(float damage)
    {
        if (isPlayerDead) return;

        playerHealth -= damage;

        if (hitFeedback != null) hitFeedback.PlayHitFeedback();

        if (playerHealth <= 0)
        {
            PlayerDie();
        }
    }

    void PlayerDie()
    {
        if (isPlayerDead) return;
        isPlayerDead = true;

        var controller = GetComponent<FirstPersonController>();
        if (controller != null) controller.enabled = false;

        EventManager.Wave.OnBaseYikildi?.Invoke();
    }
}