using UnityEngine;

public class InfoPlayer : MonoBehaviour
{
    public float HP = 100f;      // Текущее здоровье
    public float maxHP = 100f; // Максимальное здоровье
    public DeathScreen deathScreen;

    // Метод для получения урона
    public void TakeDamage(float damage)
    {
        HP -= damage;
        if (HP < 0) HP = 0;
        Debug.Log($"Получен урон: {damage}. Текущее HP: {HP}");
    }

    // Метод для лечения
    public void Heal(float healAmount)
    {
        HP += healAmount;
        if (HP > maxHP) HP = maxHP;
    }
    private void Update()
    {
        if (HP <= 0)
        {
            deathScreen.ShowDeathScreen();
        }
    }
}