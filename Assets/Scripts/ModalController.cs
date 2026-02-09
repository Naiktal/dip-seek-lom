using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;

public class ModalController : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject modalPanel;
    public RawImage modalImage;
    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public Button closeButton;

    [Header("Camera Controller")]
    public PanoramaDragLook cameraController;

    [Header("Animation Settings")]
    public float openDuration = 0.3f;
    public float closeDuration = 0.2f;
    public AnimationCurve openCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public AnimationCurve closeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Keyboard keyboard;
    private bool isModalOpen = false;
    private bool isAnimating = false;
    private RectTransform modalRectTransform;
    private CanvasGroup modalCanvasGroup;
    private Vector3 originalScale;

    public bool IsModalOpen => isModalOpen;

    void Start()
    {
        // Инициализируем клавиатуру новой Input System
        keyboard = Keyboard.current;
        
        // Получаем компоненты для анимации
        if (modalPanel != null)
        {
            modalRectTransform = modalPanel.GetComponent<RectTransform>();
            modalCanvasGroup = modalPanel.GetComponent<CanvasGroup>();
            
            if (modalCanvasGroup == null)
                modalCanvasGroup = modalPanel.AddComponent<CanvasGroup>();
            
            originalScale = modalRectTransform.localScale;
            
            // Скрываем окно с нулевым размером
            modalRectTransform.localScale = Vector3.zero;
            modalCanvasGroup.alpha = 0;
            modalPanel.SetActive(false);
        }
        
        // Настройка кнопки закрытия
        if (closeButton != null)
            closeButton.onClick.AddListener(HideModal);
        
        isModalOpen = false;
        isAnimating = false;
    }

    public void ShowModal(Texture2D image, string title, string description)
    {
        if (isAnimating || isModalOpen) return;
        
        // Устанавливаем контент
        if (modalImage != null && image != null)
            modalImage.texture = image;
    
        if (titleText != null)
            titleText.text = title;
    
        if (descriptionText != null)
            descriptionText.text = description;

        if (modalPanel != null)
        {
            modalPanel.SetActive(true);
            modalPanel.transform.SetAsLastSibling();
            
            // Запускаем анимацию открытия
            StartCoroutine(OpenModalAnimation());
        }
    }

    private IEnumerator OpenModalAnimation()
    {
        if (modalRectTransform == null || modalCanvasGroup == null) yield break;
        
        isAnimating = true;
        
        // Блокируем вращение камеры
        if (cameraController != null)
        {
            cameraController.SetCameraEnabled(false);
        }
        
        // Сбрасываем прозрачность и масштаб
        modalCanvasGroup.alpha = 0;
        modalRectTransform.localScale = Vector3.zero;
        
        float elapsedTime = 0f;
        
        while (elapsedTime < openDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsedTime / openDuration);
            float curveValue = openCurve.Evaluate(t);
            
            // Анимация масштаба и прозрачности
            modalRectTransform.localScale = originalScale * curveValue;
            modalCanvasGroup.alpha = curveValue;
            
            yield return null;
        }
        
        // Устанавливаем финальные значения
        modalRectTransform.localScale = originalScale;
        modalCanvasGroup.alpha = 1;
        
        isModalOpen = true;
        isAnimating = false;
    }

    public void HideModal()
    {
        if (isAnimating || !isModalOpen) return;
        
        StartCoroutine(CloseModalAnimation());
    }

    private IEnumerator CloseModalAnimation()
    {
        if (modalRectTransform == null || modalCanvasGroup == null) yield break;
        
        isAnimating = true;
        
        float elapsedTime = 0f;
        
        while (elapsedTime < closeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsedTime / closeDuration);
            float curveValue = 1f - closeCurve.Evaluate(t);
            
            // Анимация масштаба и прозрачности
            modalRectTransform.localScale = originalScale * curveValue;
            modalCanvasGroup.alpha = curveValue;
            
            yield return null;
        }
        
        // Устанавливаем финальные значения
        modalRectTransform.localScale = Vector3.zero;
        modalCanvasGroup.alpha = 0;
        
        // Деактивируем панель
        modalPanel.SetActive(false);
        
        isModalOpen = false;
        isAnimating = false;
        
        // Разблокируем вращение камеры
        if (cameraController != null)
        {
            cameraController.SetCameraEnabled(true);
        }
    }

    void Update()
    {
        // Проверяем все условия перед закрытием
        if (isModalOpen && !isAnimating)
        {
            // Используем новую Input System для закрытия по ESC
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                HideModal();
                return;
            }
            
            // Если клавиатура не инициализирована, пробуем получить снова
            if (keyboard == null)
            {
                keyboard = Keyboard.current;
            }
        }
    }
    
    // Метод для принудительного закрытия (например, при смене локации)
    public void ForceCloseModal()
    {
        if (modalPanel != null)
        {
            StopAllCoroutines();
            modalPanel.SetActive(false);
            modalRectTransform.localScale = Vector3.zero;
            if (modalCanvasGroup != null)
                modalCanvasGroup.alpha = 0;
            
            isModalOpen = false;
            isAnimating = false;
            
            // Разблокируем камеру
            if (cameraController != null)
            {
                cameraController.SetCameraEnabled(true);
            }
        }
    }
}