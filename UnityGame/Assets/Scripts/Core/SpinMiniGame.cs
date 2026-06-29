using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SpinMiniGame : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject miniGamePanel;     
    [Tooltip("Объект ЗЕЛЕНОЙ зоны, которая БУДЕТ ВРАЩАТЬСЯ")]
    public Transform greenZoneTransform; 
    public GameObject winPanel;          

    [Header("Round Icons UI")]
    [Tooltip("Перетащи сюда свои 5 кружков-индикаторов (Dot_1, Dot_2...)")]
    public Image[] roundIcons;           
    public Color successColor = Color.green;
    public Color defaultColor = Color.gray;

    [Header("Game Settings")]
    [Tooltip("Начальная скорость вращения зеленой зоны")]
    public float baseSpinSpeed = 160f;   

    [Header("Hit Detection Settings")]
    [Tooltip("Ширина зоны проверки под неподвижной стрелкой (в градусах). Стрелка стоит на 0 градусов.")]
    public float targetHitZoneWidth = 30f; 
    private float currentGreenWidth = 70f; // Начальная ширина самой зеленой зоны

    private int requiredRounds = 3;
    private int currentRound = 0;
    private bool isFinalAnimationTrigger = false;
    public string animationSceneName;

    private bool isActive = false;
    private float currentGreenAngle = 0f; // Текущий угол вращающейся зеленой зоны
    private float currentSpinSpeed = 160f;

    private PlayerController playerToRelease;

    void Start()
    {
        // Автоматически скрываем панель при запуске игры
        if (miniGamePanel != null) miniGamePanel.SetActive(false);
    }

    // Метод запуска, вызываемый из сундука
    public void StartMultiRoundGame(int rounds, bool isFinal, string animScene, PlayerController player)
    {
        requiredRounds = rounds;
        currentRound = 1;
        isFinalAnimationTrigger = isFinal;
        playerToRelease = player;

        isActive = true;
        currentGreenAngle = 0f;
        currentSpinSpeed = baseSpinSpeed; 
        currentGreenWidth = 70f; // Сброс ширины зеленого сектора

        if (miniGamePanel != null) miniGamePanel.SetActive(true);
        
        ResetAndSetupIcons();
        SetupRound();

        // Открываем курсор для WebGL
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ResetAndSetupIcons()
    {
        for (int i = 0; i < roundIcons.Length; i++)
        {
            if (roundIcons[i] != null)
            {
                // Показываем только то количество точек, сколько раундов нужно для этого сундука
                roundIcons[i].gameObject.SetActive(i < requiredRounds);
                roundIcons[i].color = defaultColor; // Делаем серыми
            }
        }
    }

    private void SetupRound()
    {
        // При переходе на новый раунд можно немного сместить начальный угол, чтобы запутать игрока
        currentGreenAngle = Random.Range(0f, 360f);

        if (greenZoneTransform != null)
        {
            // Обновляем размер зеленого сектора в компоненте Image
            if (greenZoneTransform.GetComponent<Image>() != null)
            {
                Image greenImg = greenZoneTransform.GetComponent<Image>();
                greenImg.type = Image.Type.Filled;
                greenImg.fillMethod = Image.FillMethod.Radial360;
                greenImg.fillOrigin = (int)Image.Origin360.Top; // Начинается сверху
                greenImg.fillAmount = currentGreenWidth / 360f;
            }
        }
    }

    void Update()
    {
        if (!isActive) return;

        // Вращаем ЗЕЛЕНУЮ ЗОНУ по часовой стрелке
        currentGreenAngle += currentSpinSpeed * Time.deltaTime;
        if (currentGreenAngle >= 360f) currentGreenAngle -= 360f;

        // Визуально поворачиваем картинку зеленой зоны в UI
        if (greenZoneTransform != null)
        {
            greenZoneTransform.localRotation = Quaternion.Euler(0f, 0f, -currentGreenAngle);
        }

        // Проверка нажатия Пробела или клика Мыши (Тачскрин на смартфонах)
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            CheckClickUnderArrow();
        }
    }

    private void CheckClickUnderArrow()
    {
        // Неподвижная стрелка находится в верхней точке круга (0 градусов).
        // Так как Image Filled с Fill Origin = Top разворачивается от верхней точки,
        // центр скользящей зеленой зоны находится в точке: currentGreenAngle + (currentGreenWidth / 2)
        float greenZoneCenter = currentGreenAngle + (currentGreenWidth / 2f);
        if (greenZoneCenter >= 360f) greenZoneCenter -= 360f;

        // Находим кратчайшее угловое расстояние от центра зеленой зоны до верхней стрелки (0 градусов)
        float angleDelta = greenZoneCenter;
        if (angleDelta > 180f) angleDelta = 360f - angleDelta;

        // Условие успеха: центр зоны находится близко к 0 градусов
        float maxAllowedDelta = (currentGreenWidth / 2f) + (targetHitZoneWidth / 2f);

        if (angleDelta <= maxAllowedDelta)
        {
            // ТОЧНО! Попал прямо под стрелку
            if (currentRound - 1 < roundIcons.Length && roundIcons[currentRound - 1] != null)
            {
                roundIcons[currentRound - 1].color = successColor; // Окрашиваем точку в зеленый
            }

            if (currentRound >= requiredRounds)
            {
                // Все раунды пройдены — победа в мини-игры!
                EndGameWithSuccess();
            }
            else
            {
                // Переход на следующий раунд
                currentRound++;
                
                // Усложнение: уменьшаем зеленую зону и ускоряем её вращение!
                currentGreenWidth = Mathf.Max(25f, currentGreenWidth - 12f); 
                currentSpinSpeed += 40f; 
                
                SetupRound();
            }
        }
        else
        {
            // ПРОМАХ — Полный сброс текущего сундука на 1 раунд!
            Debug.Log("[МИНИ-ИГРА]: Промах мимо стрелки! Сброс.");
            currentRound = 1;
            currentGreenWidth = 70f;
            currentSpinSpeed = baseSpinSpeed;
            
            ResetAndSetupIcons();
            SetupRound();
        }
    }

    private void EndGameWithSuccess()
    {
        isActive = false;
        if (miniGamePanel != null) miniGamePanel.SetActive(false);

        // Возвращаем ходьбу игроку
        if (playerToRelease != null) playerToRelease.canMove = true;

        // Прячем мышку обратно для режима от первого лица
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (isFinalAnimationTrigger)
        {
            // УРОВЕНЬ 3 (ФИНАЛ): Загружаем сцену с кат-сценой анимации напрямую
            Time.timeScale = 1f;
            SceneManager.LoadScene(animationSceneName);
        }
        else
        {
            // УРОВЕНЬ 2: Включаем обычную панель победы (где кнопка Next Level переведет на Уровень 3)
            if (winPanel != null) winPanel.SetActive(true);
            Time.timeScale = 0f; 
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}