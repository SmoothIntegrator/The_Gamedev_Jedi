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
        _items.Add(BuildEntry(itemId, itemObject, inspectable));

        InventoryChanged?.Invoke();
        return true;
    }

    // Useful for items that can be equipped/put-away repeatedly (like the torch).
    public bool StoreOrUpdate(string itemId, GameObject itemObject, InspectableItem inspectable)
    {
        if (string.IsNullOrWhiteSpace(itemId))
        {
            return false;
        }

        if (_itemIds.Contains(itemId))
        {
            InventoryItemEntry entry = _items.Find(i => i != null && i.itemId == itemId);
            if (entry == null)
            {
                return false;
            }

            InventoryItemEntry updated = BuildEntry(itemId, itemObject, inspectable);
            entry.displayName = updated.displayName;
            entry.inspectionImage = updated.inspectionImage;
            entry.readableText = updated.readableText;
            entry.sourceObject = updated.sourceObject;

            InventoryChanged?.Invoke();
            return true;
        }

        return Store(itemId, itemObject, inspectable);
    }

    public InventoryItemEntry GetItem(int index)
    {
        if (index < 0 || index >= _items.Count)
        {
            return null;
        }

        return _items[index];
    }

    private static InventoryItemEntry BuildEntry(string itemId, GameObject itemObject, InspectableItem inspectable)
    {
        string display = inspectable != null
            ? inspectable.GetDisplayName()
            : (itemObject != null ? itemObject.name.Replace('_', ' ') : itemId);

        return new InventoryItemEntry
        {
            itemId = itemId,
            displayName = display,
            inspectionImage = inspectable != null ? inspectable.inspectionImage : null,
            readableText = inspectable != null ? inspectable.readableText : string.Empty,
            sourceObject = itemObject
        };
    }
}
