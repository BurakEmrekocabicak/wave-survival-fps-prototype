using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    [SerializeField] int baseHealth = 5;

    public static BaseHealth Instance;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        EventManager.Wave.OnBaseCanDegisti?.Invoke(baseHealth);
    }

    // Robot.cs bu fonksiyonu çaðýrarak hasar verecek
    public void TakeDamage(int damage)
    {
        if (baseHealth <= 0) return;

        baseHealth -= damage;
        EventManager.Wave.OnBaseCanDegisti?.Invoke(baseHealth);

        if (baseHealth <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        EventManager.Wave.OnBaseYikildi?.Invoke();
        gameObject.SetActive(false);
    }
}