using UnityEngine; 
using UnityEngine.SceneManagement; 

public class DeathScreen : MonoBehaviour 
{ 
    public GameObject deathScreen; 

    public void ButtonReset() 
    { 
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    } 

    public void ShowDeathScreen() 
    { 
        
        deathScreen.SetActive(true); 
    } 

    public void HideDeathScreen() 
    { 
        
        deathScreen.SetActive(false); 
    } 

    private void Start() 
    { 
        
        HideDeathScreen(); 
    } 
} 