using UnityEngine;

public class ObstacleCollision : MonoBehaviour
{
    private GameOverManager gameOverManager;
    private float safeTimeAmount = 1.0f; // 1 секунда безопасности на старте
    private float spawnTime;
    
    // Флаг, который заблокирует смерть при успешной парковке на острове
    [HideInInspector] public bool isSuccessfullyParked = false;

    void Start()
    {
        gameOverManager = FindFirstObjectByType<GameOverManager>();
        spawnTime = Time.time; 
    }

    private void OnTriggerEnter(Collider other)
    {
        // Если это игрок и он сейчас управляет кораблем — игнорируем любые столкновения!
        if (GetComponent<PlayerController>() != null && !GetComponent<PlayerController>().canMove) return;

        if (Time.time - spawnTime < safeTimeAmount || isSuccessfullyParked) return;

        if (other.CompareTag("Obstacle"))
        {
            Debug.LogError($"[СТОЛКНОВЕНИЕ ТРИГГЕРА]: Объект '{gameObject.name}' коснулся '{other.name}'");
            if (gameOverManager != null) gameOverManager.TriggerGameOver();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (Time.time - spawnTime < safeTimeAmount || isSuccessfullyParked) return;

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.LogError($"[ЖЕСТКИЙ УДАР]: Объект '{gameObject.name}' врезался в '{collision.gameObject.name}'");
            if (gameOverManager != null) gameOverManager.TriggerGameOver();
        }
    }
}