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
    public Button[] locationButtons;           // оставляем как есть
    public RectTransform yearThumbnailContainer; // контейнер для миниатюр годов
    public GameObject yearThumbnailPrefab;       // префаб кнопки миниатюры
    public Vector2 thumbnailSize = new Vector2(30, 30);

    [Header("Modal Controller")]
    public ModalController modalController;

    private Location currentLocation;

    void Start()
    {
        RenderSettings.skybox = skyboxMaterial;

        // Настраиваем кнопки локаций
        SetupLocationButtons();

        SetLocation(0); // показываем первую локацию
    }

    private void SetupLocationButtons()
    {
        if (locationButtons == null) return;

        for (int i = 0; i < locationButtons.Length; i++)
        {
            int index = i;
            if (locationButtons[i] != null)
            {
                locationButtons[i].onClick.RemoveAllListeners();
                locationButtons[i].onClick.AddListener(() => SetLocation(index));
            }
        }
    }

    public void SetLocation(int index)
    {
        if (index < 0 || index >= locations.Length) return;

        currentLocation = locations[index];

        if (currentLocation == null) return;

        // Устанавливаем текстуры панорамы
        if (skyboxMaterial != null)
        {
            SetTextureSafe("_FrontTex", currentLocation.front);
            SetTextureSafe("_BackTex", currentLocation.back);
            SetTextureSafe("_LeftTex", currentLocation.left);
            SetTextureSafe("_RightTex", currentLocation.right);
            SetTextureSafe("_UpTex", currentLocation.up);
            SetTextureSafe("_DownTex", currentLocation.down);
        }

        UpdateYearThumbnails();
        DynamicGI.UpdateEnvironment();
        RenderSettings.skybox = skyboxMaterial;
    }


    private void SetTextureSafe(string property, Texture2D texture)
    {
        if (skyboxMaterial != null)
            skyboxMaterial.SetTexture(property, texture);
    }

    private void UpdateYearThumbnails()
    {
        // очищаем контейнер
        foreach (Transform child in yearThumbnailContainer)
            Destroy(child.gameObject);

        if (currentLocation == null || currentLocation.years == null) return;

        for (int i = 0; i < currentLocation.years.Length; i++)
        {
            var yearInfo = currentLocation.years[i];
            if (yearInfo == null) continue;

            GameObject buttonGO = Instantiate(yearThumbnailPrefab, yearThumbnailContainer);
            buttonGO.GetComponent<RectTransform>().sizeDelta = thumbnailSize;

            // Устанавливаем текст года
            TMP_Text t = buttonGO.GetComponentInChildren<TMP_Text>();
            if (t != null) t.text = yearInfo.year.ToString();

            // Создаем миниатюру из большого изображения
            RawImage img = buttonGO.GetComponentInChildren<RawImage>();
            if (img != null && yearInfo.modalContent?.image != null)
            {
                img.texture = CreateThumbnail(yearInfo.modalContent.image, (int)thumbnailSize.x, (int)thumbnailSize.y);
            }

            // Настраиваем клик
            int index = i;
            Button btn = buttonGO.GetComponent<Button>();
            if (btn != null)
                btn.onClick.AddListener(() => OpenYearModal(index));
        }
    }

    private Texture2D CreateThumbnail(Texture2D source, int width, int height)
    {
        if (source == null) return null;

        float sourceAspect = (float)source.width / source.height;
        float targetAspect = (float)width / height;

        int cropWidth = source.width;
        int cropHeight = source.height;

        if (sourceAspect > targetAspect)
            cropWidth = Mathf.RoundToInt(source.height * targetAspect);
        else
            cropHeight = Mathf.RoundToInt(source.width / targetAspect);

        int x = (source.width - cropWidth) / 2;
        int y = (source.height - cropHeight) / 2;

        Color[] pixels = source.GetPixels(x, y, cropWidth, cropHeight);
        Texture2D tex = new Texture2D(cropWidth, cropHeight);
        tex.SetPixels(pixels);
        tex.Apply();

        // Масштабируем до нужного размера
        TextureScale.Bilinear(tex, width, height);

        return tex;
    }

    private void OpenYearModal(int index)
    {
        if (modalController == null || currentLocation == null || currentLocation.years == null) return;
        if (index >= currentLocation.years.Length) return;

        var content = currentLocation.years[index].modalContent;
        if (content == null) return;

        modalController.ShowModal(content.image, content.title, content.text);
    }
}
