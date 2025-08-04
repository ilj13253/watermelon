using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class WatermelonSelector : MonoBehaviour
{
    [System.Serializable]
    public class Watermelon
    {
        public string name;
        public string imageName;
    }

    public List<Watermelon> watermelonList = new List<Watermelon>
    {
        new Watermelon { name = "Огонёк", imageName = "ogonok" },
        new Watermelon { name = "Астраханский", imageName = "astrakhansky" },
        new Watermelon { name = "Сахарный малыш", imageName = "sugar_baby" },
    };

    public Transform contentPanel; // ScrollView → Content
    public GameObject itemPrefab;  // Префаб кнопки с картинкой и текстом
    public TextMeshProUGUI selectedSortText;
    public Image selectedSortImage;

    void Start()
    {
        // Очищаем контент перед созданием (на случай, если там что-то есть)
        foreach (Transform child in contentPanel)
        {
            Destroy(child.gameObject);
        }

        foreach (var watermelon in watermelonList)
        {
            // Создаем экземпляр префаба
            GameObject item = Instantiate(itemPrefab, contentPanel);

            // Находим компоненты в префабе
            TextMeshProUGUI textComponent = item.GetComponentInChildren<TextMeshProUGUI>();
            if (textComponent != null)
            {
                textComponent.text = watermelon.name;
            }
            else
            {
                Debug.LogError("TextMeshProUGUI component not found in prefab!");
            }

            // Загружаем картинку
            Transform imageTransform = item.transform.Find("Image");
            if (imageTransform != null)
            {
                Image image = imageTransform.GetComponent<Image>();
                Sprite sprite = Resources.Load<Sprite>("Watermelons/" + watermelon.imageName);
                if (sprite != null)
                {
                    image.sprite = sprite;
                }
                else
                {
                    Debug.LogError("Sprite not found at path: " + "Watermelons/" + watermelon.imageName);
                }

                // Добавляем обработчик кнопки
                Button button = item.GetComponent<Button>();
                if (button != null)
                {
                    button.onClick.AddListener(() => OnSortSelected(watermelon.name, sprite));
                }
                else
                {
                    Debug.LogError("Button component not found in prefab!");
                }
            }
            else
            {
                Debug.LogError("Image child not found in prefab!");
            }
        }
    }

    public void OnSortSelected(string name, Sprite sprite)
    {
        if (selectedSortText != null)
        {
            selectedSortText.text = "Выбран сорт: " + name;
        }

        if (selectedSortImage != null && sprite != null)
        {
            selectedSortImage.sprite = sprite;
        }
    }
}