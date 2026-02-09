using UnityEngine;
using UnityEngine.InputSystem;

public class PanoramaDragLook : MonoBehaviour
{
    [Header("Настройки чувствительности")]
    public float sensitivity = 0.3f;
    
    [Header("Настройки зума")]
    public float zoomSpeed = 2f;
    public float minFOV = 30f;
    public float maxFOV = 100f;
    public float defaultFOV = 60f;
    
    private Vector2 lastMousePosition;
    private bool isDragging = false;
    private float xRotation = 0f;
    private float yRotation = 0f;
    private Camera cam;
    private bool cameraEnabled = true; // Флаг для включения/выключения управления

    void Start()
    {   
        // Получаем компонент камеры
        cam = GetComponentInChildren<Camera>();
        if (cam != null)
        {
            cam.fieldOfView = defaultFOV;
        }
    }

    void Update()
    {
        // Если управление камерой отключено, выходим
        if (!cameraEnabled) return;
        
        // Получаем ссылку на мышь
        Mouse mouse = Mouse.current;
        if (mouse == null) return;
        
        // НАЧАЛО перетаскивания - когда нажали ЛКМ
        if (mouse.leftButton.wasPressedThisFrame)
        {
            isDragging = true;
            lastMousePosition = mouse.position.ReadValue();
            Cursor.visible = false;
        }
        
        // КОНЕЦ перетаскивания - когда отпустили ЛКМ
        if (mouse.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
            Cursor.visible = true;
        }
        
        // ОБРАБОТКА ПЕРЕТАСКИВАНИЯ
        if (isDragging)
        {
            Vector2 currentMousePos = mouse.position.ReadValue();
            Vector2 delta = currentMousePos - lastMousePosition;
            
            // Обновляем вращение
            yRotation += delta.x * sensitivity;
            xRotation -= delta.y * sensitivity;
            
            // Ограничиваем вертикальный угол
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            
            // Применяем вращение к камере
            transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
            
            // Сохраняем позицию для следующего кадра
            lastMousePosition = currentMousePos;
        }
        
        // ОБРАБОТКА ЗУМА (колесико мыши)
        HandleZoom(mouse);
    }
    
    void HandleZoom(Mouse mouse)
    {
        if (cam == null) return;
        
        // Получаем значение колесика мыши
        float scrollValue = mouse.scroll.ReadValue().y;
        
        // Если было движение колесика
        if (Mathf.Abs(scrollValue) > 0.01f)
        {
            // Изменяем поле зрения камеры
            float newFOV = cam.fieldOfView - scrollValue * zoomSpeed;
            
            // Ограничиваем значения FOV
            newFOV = Mathf.Clamp(newFOV, minFOV, maxFOV);
            
            // Применяем новое значение
            cam.fieldOfView = newFOV;
        }
    }
    
    // Метод для включения/выключения управления камерой
    public void SetCameraEnabled(bool enabled)
    {
        cameraEnabled = enabled;
        
        if (!enabled)
        {
            // Если выключаем, сбрасываем состояние перетаскивания
            isDragging = false;
            Cursor.visible = true;
        }
    }
    
    // Свойство для проверки состояния
    public bool IsCameraEnabled => cameraEnabled;
}