using UnityEngine;
using UnityEngine.UI;

public class CoinText : MonoBehaviour
{
    public static int Coin;
    Text text;
    void Start()
    {
        text = GetComponent<Text>(); 
    }
    
    void OnTriggerExit(Collider other)
    {
        text.text = Coin.ToString();
    }
}