using UnityEngine;
using UnityEngine.XR;

public class SimpleXRCheck : MonoBehaviour
{
    void Start()
    {
        Debug.Log("=== ПРОСТАЯ ПРОВЕРКА XR ===");
        Debug.Log($"XRSettings.enabled: {XRSettings.enabled}");
        Debug.Log($"XRSettings.loadedDeviceName: '{XRSettings.loadedDeviceName}'");
        
        // Проверяем каждые 3 секунды
        InvokeRepeating("CheckXRStatus", 2f, 3f);
    }
    
    void CheckXRStatus()
    {
        Debug.Log($"XR статус: enabled={XRSettings.enabled}, device='{XRSettings.loadedDeviceName}'");
    }
}