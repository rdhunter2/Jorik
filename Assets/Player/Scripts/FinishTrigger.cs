using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    [Tooltip("FinishUI")]
    public GameObject FinishUI;

    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Player"))
        {
            if (FinishUI != null)
            {
                
                FinishUI.SetActive(true);
            }
        }
    }

    
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (FinishUI != null)
            {
                
                FinishUI.SetActive(false);
            }
        }
    }
}