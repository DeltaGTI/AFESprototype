using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CatalogItemData
{
    public string title;
    public Sprite thumbnail;
    public List<string> tags = new List<string>();
}