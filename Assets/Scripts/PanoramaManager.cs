using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PanoramaManager : MonoBehaviour
{
    [System.Serializable]
    public class ModalContent
    {
        public Texture2D image;
        public string title;
        public string text;
    }

    [System.Serializable]
    public class Location
    {
        public string name;

        [Header("2025 (6 сторон)")]
        public Texture2D front;
        public Texture2D back;
        public Texture2D left;
        public Texture2D right;
        public Texture2D up;
        public Texture2D down;

        [Header("Другие годы (только информация)")]
        public YearInfo[] years;
    }

    [System.Serializable]
    public class YearInfo
    {
        public int year;
        public ModalContent modalContent;
    }

    [Header("Skybox")]
    public Material skyboxMaterial;

    [Header("Локации")]
    public Location[] locations;

    [Header("UI")]
    public Button[] locationButtons;
    public Button[] yearButtons;

    [Header("Modal Controller")]
    public ModalController modalController;

    private Location currentLocation;

    void Start()
    {
        RenderSettings.skybox = skyboxMaterial;
        SetLocation(0);
    }

    void UpdateYearButtons()
    {
        if (yearButtons == null)
        {
            Debug.LogError("yearButtons array is null!");
            return;
        }

        if (currentLocation == null)
        {
            Debug.LogError("currentLocation is null!");
            return;
        }

        if (currentLocation.years == null)
        {
            currentLocation.years = new YearInfo[0];
        }

        for (int i = 0; i < yearButtons.Length; i++)
        {
            if (yearButtons[i] == null) continue;

            if (i < currentLocation.years.Length)
            {
                yearButtons[i].gameObject.SetActive(true);
                
                // Устанавливаем текст кнопки
                TMP_Text t = yearButtons[i].GetComponentInChildren<TMP_Text>();
                if (t != null && currentLocation.years[i] != null)
                {
                    t.text = currentLocation.years[i].year.ToString();
                }
                
                // Настраиваем обработчик
                int index = i;
                yearButtons[i].onClick.RemoveAllListeners();
                yearButtons[i].onClick.AddListener(() => OpenYearModal(index));
            }
            else
            {
                yearButtons[i].gameObject.SetActive(false);
            }
        }
    }

    void OpenYearModal(int index)
    {
        // Проверяем, не открыто ли уже окно
        if (modalController != null && modalController.IsModalOpen)
        {
            Debug.Log("Modal is already open!");
            return;
        }

        // Проверяем, есть ли информация для этого года
        if (currentLocation == null || 
            currentLocation.years == null || 
            index >= currentLocation.years.Length ||
            currentLocation.years[index] == null ||
            currentLocation.years[index].modalContent == null ||
            modalController == null)
        {
            Debug.Log($"No modal content for year button {index}");
            return;
        }

        var modalContent = currentLocation.years[index].modalContent;
        
        // Открываем модальное окно
        modalController.ShowModal(
            modalContent.image,
            modalContent.title,
            modalContent.text
        );
    }

    public void SetLocation(int index)
    {
        if (index < 0 || index >= locations.Length) return;

        // Закрываем модальное окно при смене локации
        if (modalController != null && modalController.IsModalOpen)
        {
            modalController.ForceCloseModal();
        }

        currentLocation = locations[index];
        
        if (currentLocation == null)
        {
            Debug.LogError("Selected location is null!");
            return;
        }

        // Устанавливаем базовые текстуры панорамы
        if (skyboxMaterial != null)
        {
            SetTextureSafe("_FrontTex", currentLocation.front);
            SetTextureSafe("_BackTex", currentLocation.back);
            SetTextureSafe("_LeftTex", currentLocation.left);
            SetTextureSafe("_RightTex", currentLocation.right);
            SetTextureSafe("_UpTex", currentLocation.up);
            SetTextureSafe("_DownTex", currentLocation.down);
        }

        UpdateYearButtons();
        
        // Обновляем глобальное освещение
        DynamicGI.UpdateEnvironment();
            
        RenderSettings.skybox = skyboxMaterial;
    }

    private void SetTextureSafe(string property, Texture2D texture)
    {
        if (skyboxMaterial != null)
        {
            skyboxMaterial.SetTexture(property, texture);
        }
    }
}