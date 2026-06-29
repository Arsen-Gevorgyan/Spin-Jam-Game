using UnityEngine;

public class NewNavigator : MonoBehaviour
{
    [Header("References")]
    public Transform arrowMesh;          // Сюда перетаскиваем модель стрелки
    public Transform[] navigationTargets; // Список островов/целей

    [Header("Settings")]
    public int currentTargetIndex = 0;
    public float rotationSpeed = 5f;     // Скорость плавного поворота стрелки

    void Update()
    {
        // Если целей нет или стрелка не назначена — ничего не делаем
        if (arrowMesh == null || navigationTargets.Length == 0) return;
        if (currentTargetIndex >= navigationTargets.Length || navigationTargets[currentTargetIndex] == null) return;

        // Получаем текущую цель
        Transform target = navigationTargets[currentTargetIndex];

        // Считаем направление к цели (только в горизонтальной плоскости XZ, чтобы стрелка не зарывалась в землю)
        Vector3 direction = target.position - arrowMesh.position;
        direction.y = 0; 

        if (direction.sqrMagnitude > 0.1f)
        {
            // Вычисляем нужный поворот (смотрим осью Z вперед на цель)
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            
            // Плавно разворачиваем стрелку
            arrowMesh.rotation = Quaternion.Slerp(arrowMesh.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }
    }

    // Метод для переключения на следующий остров
    public void NextTarget()
    {
        if (navigationTargets.Length == 0) return;
        currentTargetIndex = (currentTargetIndex + 1) % navigationTargets.Length;
    }
}