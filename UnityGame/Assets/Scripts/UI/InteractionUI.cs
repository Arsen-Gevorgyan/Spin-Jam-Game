using UnityEngine;
using TMPro; // Если используешь TextMeshPro, если обычный текст — замени на UnityEngine.UI

public class InteractionUI : MonoBehaviour
{
    public static InteractionUI Instance;
    
    // Поменяй на Text, если используешь стандартный компонент UI Text вместо TextMeshPro
    public TextMeshProUGUI uiText; 

    void Awake()
    {
        Instance = this;
        if (uiText != null) uiText.text = ""; // Очищаем текст при старте
    }

    public void ShowText(string message)
    {
        if (uiText != null) uiText.text = message;
    }

    public void ClearText()
    {
        if (uiText != null) uiText.text = "";
    }
}