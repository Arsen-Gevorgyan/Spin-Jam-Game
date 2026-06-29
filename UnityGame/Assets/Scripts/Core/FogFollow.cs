using UnityEngine;

public class FogFollow : MonoBehaviour
{
    [Header("Targets")]
    public Transform playerTarget; // Сюда перетащи объект Player
    public Transform shipTarget;   // Сюда перетащи объект Ship_Parent

    [Header("Settings")]
    public float smoothSpeed = 5f; // Плавность движения тумана

    private ShipController shipController;

    void Start()
    {
        if (shipTarget != null)
        {
            shipController = shipTarget.GetComponent<ShipController>();
        }
    }

    void LateUpdate()
    {
        Transform currentTarget = null;

        // Если корабль существует и игрок сейчас управляет им
        if (shipController != null && shipController.enabled && shipTarget.gameObject.activeInHierarchy)
        {
            // Проверяем, сидит ли игрок за штурвалом (у нас canMove у игрока отключается)
            if (shipController.activePlayer != null && !shipController.activePlayer.canMove)
            {
                currentTarget = shipTarget; // Следим за кораблем
            }
        }

        // Если за штурвалом никто не сидит, следим за игроком
        if (currentTarget == null && playerTarget != null)
        {
            currentTarget = playerTarget;
        }

        // Если цель найдена, плавно перемещаем цилиндр за ней (только по X и Z, высоту Y оставляем фиксированной)
        if (currentTarget != null)
        {
            // Позиция, куда туман должен переместиться
            Vector3 targetPosition = new Vector3(currentTarget.position.x, transform.position.y, currentTarget.position.z);
            
            // ИСПРАВЛЕНО: Передаем transform.position (весь вектор текущего положения тумана) вместо .x
            transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * smoothSpeed);
        }
    }
}