using Unity.VisualScripting;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] float playerHealth = 5f;
    bool isPlayerDead;


    private void Start()
    {
        isPlayerDead = false;
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other == null || isPlayerDead) return;
        
        if (other.gameObject.CompareTag("Enemy")) {  

            playerHealth--;
            if (playerHealth <= 0)
            {
                PlayerDie();
            }

        }
      

    }
  

    void PlayerDie()
    {
        isPlayerDead = true;
        Destroy(gameObject);
    }
}

  
        


