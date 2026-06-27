using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class Coins : MonoBehaviour
{
    
    private void OnTriggerEnter2d(Collider2D collision)

    {
        if (collision.CompareTag("Player"))
        {
            CoinText.Coin +=1;
            Destroy(gameObject);
        }


    }
}
