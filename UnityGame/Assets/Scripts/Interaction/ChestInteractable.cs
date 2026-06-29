using UnityEngine;

public class ChestInteractable : MonoBehaviour
{
    [Header("Mini-Game Config")]
    public int totalRounds = 3; 
    public bool isFinalLevel3 = false;
    public string nextSceneName = "FinalAnimationScene"; 

    private bool playerInside = false;
    private PlayerController localPlayer;

    private void Start()
    {
        // Проверка: правильно ли настроен коллайдер сундука
        if (TryGetComponent<Collider>(out Collider col))
        {
            if (!col.isTrigger)
            {
                Debug.LogError($"[СУНДУК]: БАГ! Коллайдер на объекте {gameObject.name} НЕ настроен как Trigger! Поставь галочку Is Trigger.");
            }
        }
        else
        {
            Debug.LogError($"[СУНДУК]: БАГ! На объекте {gameObject.name} вообще НЕТ коллайдера!");
        }
    }

    void Update()
    {
        if (playerInside)
        {
            // Лог для проверки нажатия кнопки
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("[СУНДУК]: Игрок нажал клавишу 'E' внутри триггера сундука!");

                SpinMiniGame miniGame = FindFirstObjectByType<SpinMiniGame>();
                if (miniGame != null)
                {
                    Debug.Log("[СУНДУК]: Скрипт SpinMiniGame успешно найден на сцене. Запускаем мини-игру...");
                    if (InteractionUI.Instance != null) InteractionUI.Instance.ClearText();
                    
                    if (localPlayer != null) localPlayer.canMove = false;

                    miniGame.StartMultiRoundGame(totalRounds, isFinalLevel3, nextSceneName, localPlayer);
                }
                else
                {
                    Debug.LogError("[СУНДУК]: КРИТИЧЕСКАЯ ОШИБКА! Скрипт SpinMiniGame НЕ НАЙДЕН на сцене! Проверь, активен ли объект с этим скриптом.");
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, кто именно зашел в триггер сундука
        Debug.Log($"[СУНДУК ВХОД]: В триггер сундука зашел объект: '{other.name}' с тегом: '{other.tag}'");

        if (other.CompareTag("Player"))
        {
            playerInside = true;
            localPlayer = other.GetComponent<PlayerController>();
            Debug.Log("[СУНДУК]: Игрок успешно распознан скриптом сундука!");
            if (InteractionUI.Instance != null) InteractionUI.Instance.ShowText("Press 'E' to open chest");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("[СУНДУК ВЫХОД]: Игрок вышел из зоны сундука.");
            playerInside = false;
            localPlayer = null;
            if (InteractionUI.Instance != null) InteractionUI.Instance.ClearText();
        }
    }
}