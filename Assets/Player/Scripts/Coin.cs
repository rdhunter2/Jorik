using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;
    [SerializeField] private AudioClip pickUpSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.Instance.AddCoins(coinValue);
            

            if (pickUpSound != null)
                AudioSource.PlayClipAtPoint(pickUpSound, transform.position);

            Destroy(gameObject);
        }
    }
}