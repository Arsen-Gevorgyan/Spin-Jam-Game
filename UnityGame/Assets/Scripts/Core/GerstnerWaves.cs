using UnityEngine;

public class GerstnerWaves : MonoBehaviour
{
    [Header("Wave Parameters (Настройка волн Герстнера)")]
    public float steepness = 0.5f;       // Острота гребней волн (от 0 до 1)
    public float wavelength = 10f;       // Длина волны (расстояние между гребнями)
    public float speed = 2f;             // Скорость движения волн
    public Vector2 direction = new Vector2(1f, 0f); // Направление движения океана

    public static GerstnerWaves Instance { get; private set; }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Математика Герстнера: считает смещение точки пространства под влиянием волны
    public Vector3 GetWaveDisplacement(Vector3 position)
    {
        Vector3 displacement = Vector3.zero;
        
        float k = 2f * Mathf.PI / wavelength;
        float c = Mathf.Sqrt(9.81f / k) * speed;
        Vector2 d = direction.normalized;
        
        float dot = d.x * position.x + d.y * position.z;
        float f = k * (dot - c * Time.time);
        float a = steepness / k;

        // Формула Герстнера сдвигает вершины не только вверх, но и сжимает их к гребню по бокам!
        displacement.x = d.x * (a * Mathf.Cos(f));
        displacement.y = a * Mathf.Sin(f);
        displacement.z = d.y * (a * Mathf.Cos(f));

        return displacement;
    }

    // Метод возвращает чистую высоту воды Y в любой мировой координате X/Z
    public float GetWaterHeight(Vector3 worldPos)
    {
        // Итеративно находим точную высоту (базовый алгоритм физики Дitzel)
        Vector3 guess = worldPos;
        for (int i = 0; i < 3; i++)
        {
            Vector3 disp = GetWaveDisplacement(guess);
            guess.y = transform.position.y + disp.y;
            guess.x = worldPos.x - disp.x;
            guess.z = worldPos.z - disp.z;
        }
        return guess.y;
    }
}