using UnityEngine;


public class Wallet : MonoBehaviour
{
   [SerializeField] private int startingCoins = 0;
   [SerializeField] private string walletSaveKey = "PlayerCoins";


   private int currentCoins;


   private void Start()
   {
       LoadWallet();
       GameManager.Instance.AddCoins(startingCoins);
   }


   private void LoadWallet()
   {
       currentCoins = PlayerPrefs.GetInt(walletSaveKey, 0);
       GameManager.Instance.AddCoins(currentCoins);
   }


   private void OnApplicationQuit()
   {
       SaveWallet();
   }


   private void SaveWallet()
   {
       PlayerPrefs.SetInt(walletSaveKey, GameManager.Instance.GetTotalCoins());
       PlayerPrefs.Save();
   }
}
