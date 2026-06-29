using UnityEngine;

public class WheelTriggerBridge : MonoBehaviour
{
    // Ссылка на главный контроллер корабля
    public ShipController shipController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerController>(out PlayerController player))
        {
            shipController.playerInZone = true;
            shipController.activePlayer = player;
            Debug.Log("Игрок у штурвала! Нажми E");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            shipController.playerInZone = false;
            Debug.Log("Игрок отошел от штурвала");
        }
    }
}