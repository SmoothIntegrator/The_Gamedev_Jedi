using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InventoryItemEntry
{
    public string itemId;
    public string displayName;
    public Texture2D inspectionImage;
    [TextArea(3, 20)] public string readableText;
    public GameObject sourceObject;

    public bool HasReadableText()
    {
        return !string.IsNullOrWhiteSpace(readableText);
    }
}

public class PlayerInventory : MonoBehaviour
{
    private readonly HashSet<string> _itemIds = new HashSet<string>();
    private readonly List<InventoryItemEntry> _items = new List<InventoryItemEntry>();

    public event Action InventoryChanged;

    public IReadOnlyList<InventoryItemEntry> Items => _items;
    public int Count => _items.Count;

    public bool Contains(string itemId)
    {
        return !string.IsNullOrWhiteSpace(itemId) && _itemIds.Contains(itemId);
    }

    public bool Store(string itemId, GameObject itemObject, InspectableItem inspectable)
    {
        if (string.IsNullOrWhiteSpace(itemId) || _itemIds.Contains(itemId))
        {
            return false;
        }

        _itemIds.Add(itemId);
        _items.Add(new InventoryItemEntry
        {
            itemId = itemId,
            displayName = inspectable != null ? inspectable.GetDisplayName() : itemObject.name.Replace('_', ' '),
            inspectionImage = inspectable != null ? inspectable.inspectionImage : null,
            readableText = inspectable != null ? inspectable.readableText : string.Empty,
            sourceObject = itemObject
        });

        InventoryChanged?.Invoke();
        return true;
    }

    public InventoryItemEntry GetItem(int index)
    {
        if (index < 0 || index >= _items.Count)
        {
            return null;
        }

        return _items[index];
    }
}
