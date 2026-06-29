using UnityEngine;

public class WinZone : MonoBehaviour
{
    [Header("UI Panels")]
    [Tooltip("Панель победы из твоего Canvas (изначально должна быть выключена)")]
    public GameObject winPanel; 

    [Header("Settings")]
    [Tooltip("Тег объекта, который может активировать победу (Player или Ship)")]
    public string targetTag = "Ship_Parent"; 

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, коснулся ли триггера именно корабль (или игрок)
        if (other.CompareTag(targetTag) || other.name == targetTag)
        {
            TriggerWin();
        }
    }

    private void TriggerWin()
    {
        Debug.Log("Победа! Корабль успешно добрался до цели.");

        if (winPanel != null)
        {
            winPanel.SetActive(true); // Включаем экран победы
        }

        Time.timeScale = 0f; // Полностью останавливаем мир (корабль замрет)

        // Освобождаем курсор мыши для WebGL, чтобы кликнуть в меню
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}