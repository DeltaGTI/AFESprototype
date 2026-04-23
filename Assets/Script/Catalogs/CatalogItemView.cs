using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CatalogItemView : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Image thumbnailImage;

    public List<string> Tags { get; private set; } = new List<string>();

    public void Bind(CatalogItemData data)
    {
        Tags = new List<string>(data.tags);

        if (titleText != null)
            titleText.text = data.title;

        if (thumbnailImage != null)
        {
            thumbnailImage.sprite = data.thumbnail;
            thumbnailImage.enabled = data.thumbnail != null;
        }
    }

    public bool MatchesAnyTag(HashSet<string> targetTags)
    {
        for (int i = 0; i < Tags.Count; i++)
        {
            if (targetTags.Contains(Normalize(Tags[i])))
                return true;
        }
        return false;
    }

    private string Normalize(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? "" : value.Trim().ToLowerInvariant();
    }
}