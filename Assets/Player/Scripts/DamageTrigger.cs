using UnityEngine;

public class DamageTrigger : MonoBehaviour
{
    public float damage = 10f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        InfoPlayer player = other.GetComponent<InfoPlayer>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}