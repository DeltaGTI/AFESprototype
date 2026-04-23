using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class KeywordGroup
{
    public string label;                 // Example: horror, comedy, lofi, action
    public List<string> keywords = new List<string>();
}

public class CatalogFilter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CatalogGenerator catalogGenerator;
    [SerializeField] private Button removeFiltersButton;

    [Header("Keyword Rules")]
    [SerializeField] private List<KeywordGroup> keywordGroups = new List<KeywordGroup>();

    private HashSet<string> activeTags = new HashSet<string>();

    private void Awake()
    {
        if (removeFiltersButton != null)
        {
            removeFiltersButton.onClick.RemoveAllListeners();
            removeFiltersButton.onClick.AddListener(ResetFilters);
            removeFiltersButton.gameObject.SetActive(false);
        }
    }

    public void FilterFromPrompt(string prompt)
    {
        if (catalogGenerator == null)
            return;

        if (string.IsNullOrWhiteSpace(prompt))
        {
            ResetFilters();
            return;
        }

        HashSet<string> matchedTags = GetMatchedTags(prompt);

        if (matchedTags.Count == 0)
        {
            Debug.Log("No matches found — showing all items.");
            ResetFilters();
            return;
        }

        activeTags = matchedTags;

        foreach (CatalogItemView item in catalogGenerator.SpawnedItems)
        {
            if (item == null) continue;
            item.gameObject.SetActive(item.MatchesAnyTag(activeTags));
        }

        if (removeFiltersButton != null)
            removeFiltersButton.gameObject.SetActive(true);
    }

    public void ApplyTags(IEnumerable<string> tags)
    {
        activeTags = new HashSet<string>();

        foreach (string tag in tags)
        {
            string normalized = Normalize(tag);
            if (!string.IsNullOrEmpty(normalized))
                activeTags.Add(normalized);
        }

        if (activeTags.Count == 0)
        {
            ResetFilters();
            return;
        }

        foreach (CatalogItemView item in catalogGenerator.SpawnedItems)
        {
            if (item == null) continue;
            item.gameObject.SetActive(item.MatchesAnyTag(activeTags));
        }

        if (removeFiltersButton != null)
            removeFiltersButton.gameObject.SetActive(true);
    }

    public void ResetFilters()
    {
        if (catalogGenerator != null)
        {
            foreach (CatalogItemView item in catalogGenerator.SpawnedItems)
            {
                if (item != null)
                    item.gameObject.SetActive(true);
            }
        }

        activeTags.Clear();

        if (removeFiltersButton != null)
            removeFiltersButton.gameObject.SetActive(false);
    }

    private HashSet<string> GetMatchedTags(string prompt)
    {
        string normalizedPrompt = Normalize(prompt);
        HashSet<string> matchedTags = new HashSet<string>();

        foreach (KeywordGroup group in keywordGroups)
        {
            if (group == null || string.IsNullOrWhiteSpace(group.label))
                continue;

            bool matched = false;

            for (int i = 0; i < group.keywords.Count; i++)
            {
                string keyword = Normalize(group.keywords[i]);
                if (!string.IsNullOrEmpty(keyword) && normalizedPrompt.Contains(keyword))
                {
                    matched = true;
                    break;
                }
            }

            if (matched)
                matchedTags.Add(Normalize(group.label));
        }

        return matchedTags;
    }

    private string Normalize(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? "" : value.Trim().ToLowerInvariant();
    }
}