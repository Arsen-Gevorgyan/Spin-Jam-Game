using UnityEngine;

public class IslandManager : MonoBehaviour
{
    [Header("Parking Points")]
    [Tooltip("Точка в доке, куда переместится корабль")]
    public Transform shipParkPoint;
    
    [Tooltip("Точка на суше, куда высадится игрок")]
    public Transform playerSpawnPoint;

    [Header("Target Settings")]
    public string shipTag = "Player";

    [Header("Level 1 Only Settings")]
    public bool isLevel1 = false;
    [Tooltip("Панель победы (нужна только для мгновенной победы на Уровне 1)")]
    public GameObject winPanel; 

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем касание триггера причала кораблем
        if (other.CompareTag(shipTag) || other.name == shipTag || other.GetComponentInParent<ShipController>() != null)
        {
            ShipController ship = FindFirstObjectByType<ShipController>();
            if (ship != null)
            {
                ParkShip(ship);
            }
        }
    }

    private void ParkShip(ShipController ship)
    {
        Debug.Log("[ISLAND MANAGER]: Автопарковка сработала! Фиксируем корабль...");

        // 1. Отключаем аварии на ВСЕХ объектах сцены (скалы, рифы)
        ObstacleCollision[] collisionScripts = FindObjectsByType<ObstacleCollision>(FindObjectsSortMode.None);
        foreach (var script in collisionScripts) 
        { 
            script.isSuccessfullyParked = true; 
        }

        // 2. Блокировка движения корабля
        ship.canExitShip = true;
        ship.isParked = true; 

        if (ship.TryGetComponent<Rigidbody>(out Rigidbody shipRb))
        {
            shipRb.velocity = Vector3.zero;
            shipRb.angularVelocity = Vector3.zero;
            shipRb.isKinematic = true; 
        }

        if (shipParkPoint != null)
        {
            ship.transform.position = shipParkPoint.position;
            ship.transform.rotation = shipParkPoint.rotation;
        }

        // 3. Безопасная высадка игрока на сушу
        if (ship.activePlayer != null)
        {
            PlayerController player = ship.activePlayer;
            
            // ИСПРАВЛЕНИЕ БАГА ПАДЕНИЯ: Находим скрипт аварии НА ИГРОКЕ и отключаем его!
            if (player.TryGetComponent<ObstacleCollision>(out ObstacleCollision playerCollision))
            {
                playerCollision.isSuccessfullyParked = true;
                playerCollision.enabled = false; // Полностью деактивируем скрипт, чтобы он не мешал ходить
                Debug.Log("[ISLAND MANAGER]: Скрипт аварий на игроке успешно отключен для прогулки.");
            }

            // Отключаем CharacterController перед телепортацией
            if (player.TryGetComponent<CharacterController>(out CharacterController cc)) 
            {
                cc.enabled = false;
            }
            
            player.transform.SetParent(null);
            
            if (playerSpawnPoint != null)
            {
                player.transform.position = playerSpawnPoint.position;
                player.transform.rotation = playerSpawnPoint.rotation;
            }
            
            if (cc != null) 
            {
                cc.enabled = true;
            }
            
            player.canMove = true;
            
            if (player.cameraTransform != null) 
            {
                player.cameraTransform.gameObject.SetActive(true);
            }
        }

        if (ship.shipCamera != null) 
        {
            ship.shipCamera.gameObject.SetActive(false);
        }

        // 4. Распределение логики по уровням
        if (isLevel1)
        {
            if (winPanel != null) winPanel.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            if (InteractionUI.Instance != null) 
            {
                InteractionUI.Instance.ShowText("Find the Chest on the island!");
            }
        }
    }
}