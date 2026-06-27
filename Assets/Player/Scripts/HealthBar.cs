using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    private Image healthBar;
    private InfoPlayer player;

    void Start()
    {
        healthBar = GetComponent<Image>();
        player = FindObjectOfType<InfoPlayer>();
    }

    void Update()
    {
        // Обновляем полосу: текущее HP / максимальное HP
        healthBar.fillAmount = player.HP / player.maxHP;
    }
}