using UnityEngine;
using UnityEngine.SceneManagement; // Нужно для перезагрузки уровня

public class GameOverManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject gameOverPanel; // Ссылка на твою панель рестарта

    private void Start()
    {
        // При старте уровня панель обязательно должна быть скрыта, а время идти
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        Time.timeScale = 1f; 
    }

    // Этот метод мы вызываем при любой аварии
    public void TriggerGameOver()
    {
        Debug.Log("Крушение или падение! Игра окончена.");
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); // Показываем панель рестарта
        }

        Time.timeScale = 0f; // Полностью останавливаем время и физику в игре
        
        // Разблокируем курсор мыши, чтобы игрок мог нажать на кнопку на экране
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Этот метод мы повесим на кнопку "Restart" в UI
    public void RestartLevel()
    {
        Time.timeScale = 1f; // Возвращаем время в норму перед перезапуском!
        
        // Перезагружаем текущую активную сцену
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);
    }
}