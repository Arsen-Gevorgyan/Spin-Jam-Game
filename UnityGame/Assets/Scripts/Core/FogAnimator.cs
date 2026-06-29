using UnityEngine;

public class FogAnimator : MonoBehaviour
{
    [Header("Texture Movement (Клубы тумана)")]
    public float scrollSpeedX = 0.05f; // Скорость движения тумана по горизонтали
    public float scrollSpeedY = 0.02f; // Скорость движения тумана по вертикали

    [Header("Fog Waving (Волны и пульсация плотности)")]
    public float waveSpeed = 1.0f;       // Скорость наката волн тумана
    public float waveScaleIntensity = 0.05f; // Насколько сильно туман расширяется/сужается

    private Material fogMaterial;
    private Vector2 currentOffset = Vector2.zero;
    private Vector3 initialScale;

    void Start()
    {
        // Берем материал с Renderer нашего цилиндра
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            fogMaterial = renderer.material;
        }

        // Запоминаем изначальный размер цилиндра
        initialScale = transform.localScale;
    }

    void Update()
    {
        // 1. ДВИЖЕНИЕ КЛУБОВ ТУМАНА (Смещение текстуры)
        if (fogMaterial != null)
        {
            // Наращиваем смещение со временем
            currentOffset.x += scrollSpeedX * Time.deltaTime;
            currentOffset.y += scrollSpeedY * Time.deltaTime;

            // Встроенное имя главной текстуры в Unity — "_MainTex" (для Standard) или "_BaseMap" (для URP)
            if (fogMaterial.HasProperty("_MainTex"))
            {
                fogMaterial.SetTextureOffset("_MainTex", currentOffset);
            }
            else if (fogMaterial.HasProperty("_BaseMap"))
            {
                fogMaterial.SetTextureOffset("_BaseMap", currentOffset);
            }
        }

        // 2. ВОЛНЫ ТУМАНА (Плавное "дыхание" и пульсация цилиндра)
        float waveInput = Time.time * waveSpeed;
        // Считаем мягкую синусоиду для изменения масштаба
        float scaleModifier = Mathf.Sin(waveInput) * waveScaleIntensity;

        // Плавно меняем размер цилиндра по осям X и Z (ширина тумана), создавая эффект накатывания
        transform.localScale = new Vector3(
            initialScale.x + scaleModifier,
            initialScale.y,
            initialScale.z + scaleModifier
        );
    }
}