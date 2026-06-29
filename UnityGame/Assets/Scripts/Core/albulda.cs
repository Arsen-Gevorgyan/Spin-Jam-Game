using UnityEngine;
using UnityEngine.SceneManagement; // Обязательно для управления сценами

public class albulda : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject gameOverPanel; 

    private void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        Time.timeScale = 1f; // Убеждаемся, что время идет при старте сцены
    }

    public void TriggerGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); 
        }

        Time.timeScale = 0f; // Останавливаем игровой мир
        
        // Освобождаем мышку для клика в WebGL
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // --- ФУНКЦИЯ ДЛЯ КНОПКИ RESTART ---
    public void RestartLevel()
    {
        Time.timeScale = 1f; 
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name); 
    }

    // --- НОВАЯ ФУНКЦИЯ ДЛЯ КНОПКИ NEXT LEVEL ---
    public void LoadNextLevel()
    {
        Time.timeScale = 1f; // Возвращаем время в нормальный режим перед загрузкой

        // Получаем индекс текущей активной сцены
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        
        // Вычисляем индекс следующей сцены
        int nextSceneIndex = currentSceneIndex + 1;

        // Проверяем, существует ли вообще следующая сцена в настройках сборки
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex); // Загружаем уровень 2
        }
        else
        {
            Debug.LogWarning("Финальный уровень пройден! Сцен больше нет. Возвращаемся в меню или на уровень 1.");
            SceneManager.LoadScene(0); // Если уровни кончились, возвращаем в главное меню (сцена 0)
        }
    }
}