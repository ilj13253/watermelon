using UnityEngine;
using UnityEngine.UI;

public class WatermelonScrollSelector : MonoBehaviour
{
    [System.Serializable]
    public class WatermelonData
    {
        public string name;
        public Sprite image;
    }

    public WatermelonData[] watermelons;
    public GameObject itemPrefab;
    public Transform contentParent;

    void Start()
    {
        PopulateScrollView();
    }

    void PopulateScrollView()
    {
        foreach (var watermelon in watermelons)
        {
            GameObject item = Instantiate(itemPrefab, contentParent);
            item.transform.Find("Image").GetComponent<Image>().sprite = watermelon.image;
            item.transform.Find("NameText").GetComponent<Text>().text = watermelon.name;

            Button btn = item.GetComponent<Button>();
            btn.onClick.AddListener(() => OnWatermelonSelected(watermelon));
        }
    }

    void OnWatermelonSelected(WatermelonData selected)
    {
        Debug.Log($"Вы выбрали сорт: {selected.name}");
    }
}
