using UnityEngine;
using UnityEngine.SceneManagement; // Подключаем библиотеку для работы со сценами

public class GameManager2 : MonoBehaviour
{
    // Этот метод мы привяжем к кнопке
    public void RestartLevel()
    {
        // Получаем индекс текущей сцены и перезагружаем её
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}