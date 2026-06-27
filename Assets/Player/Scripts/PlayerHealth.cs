using UnityEngine;
using TMPro; // Используйте "using UnityEngine.UI;" если у вас стандартный Text


public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;

    // Ссылка на наш UI текст
    public TextMeshProUGUI healthText; 

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    // Метод для получения урона
    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }

        UpdateHealthUI();
    }

    // Обновление текста на экране
    void UpdateHealthUI()
    {
        healthText.text = "Health " + currentHealth.ToString();
    }

    // Логика смерти
    void Die()
    {
        Debug.Log("ПОТРАЧЕНО");
        // Здесь можно добавить анимацию смерти или перезагрузку уровня
    }
}