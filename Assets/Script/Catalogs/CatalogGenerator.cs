using System.Collections.Generic;
using UnityEngine;

public class CatalogGenerator : MonoBehaviour
{
    [Header("Prefab Setup")]
    [SerializeField] private CatalogItemView itemPrefab;
    [SerializeField] private Transform contentParent;

    [Header("Generation")]
    [SerializeField] private int itemCount = 24;
    [SerializeField] private bool clearBeforeGenerate = true;
    [SerializeField] private bool generateOnStart = true;

    [Header("Catalog Data")]
    [SerializeField] private List<CatalogItemData> items = new List<CatalogItemData>();

    private readonly List<CatalogItemView> spawnedItems = new List<CatalogItemView>();
    public IReadOnlyList<CatalogItemView> SpawnedItems => spawnedItems;

    private void Start()
    {
        if (generateOnStart)
            GenerateCatalog();
    }

    [ContextMenu("Generate Catalog")]
    public void GenerateCatalog()
    {
        if (itemPrefab == null || contentParent == null)
        {
            Debug.LogError("UniversalCatalogGenerator: Assign prefab and parent.");
            return;
        }

        if (items == null || items.Count == 0)
        {
            Debug.LogError("UniversalCatalogGenerator: No catalog data assigned.");
            return;
        }

        if (clearBeforeGenerate)
            ClearCatalog();

        for (int i = 0; i < itemCount; i++)
        {
            CatalogItemData data = items[Random.Range(0, items.Count)];
            CatalogItemView view = Instantiate(itemPrefab, contentParent);
            view.Bind(data);
            spawnedItems.Add(view);
        }
    }

    [ContextMenu("Clear Catalog")]
    public void ClearCatalog()
    {
        spawnedItems.Clear();

        for (int i = contentParent.childCount - 1; i >= 0; i--)
        {
            if (Application.isPlaying)
                Destroy(contentParent.GetChild(i).gameObject);
            else
                DestroyImmediate(contentParent.GetChild(i).gameObject);
        }
    }
}