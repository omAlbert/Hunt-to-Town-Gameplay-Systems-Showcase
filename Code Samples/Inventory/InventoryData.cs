using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


[CreateAssetMenu(fileName = "InventoryData", menuName = "ScriptableObjects/Inventories/InventoryData")]
public class InventoryData : InventoryBaseSO
{
    [SerializeField] private int goldas;

    [SerializeField] private List<string> adquiredItems = new List<string>();

    public event Action<ItemSO, int, bool> ItemAdded;
    public event Action<int> GoldasUpdated;

    public int InventoryMaxSize { get { return maxSizeInventory; } private set { } }
    public bool InventoryUnlocked { get { return isInventoryUnlocked; } set { isInventoryUnlocked = value; } }
    public int UnlockedInventorySlots { get { return unlockedSlots; } set { unlockedSlots = value; } }

    public int Goldas { 
        get
        {
            return goldas;
        }
        set
        {
            goldas = value;
            InformAboutGoldasChange();
        }
    }

    public override void ClearInventory()
    {
        adquiredItems.Clear();
        goldas = 0;
        InformAboutGoldasChange();

        base.ClearInventory();
    }

    public void InformAboutGoldasChange()
    {
        GoldasUpdated?.Invoke(goldas);
    }

    public void AddItemToLibrary(ItemSO item)
    {
        adquiredItems.Add(item.id);
    }

    public void SetAdquiredItems(List<string> list)
    {
        adquiredItems = list;
    }

    public bool CheckIfItemIsInLibrary(ItemSO item)
    {
        return adquiredItems.Contains(item.id);
    }

    public List<string> GetAdquiredItemsListState()
    {
        return adquiredItems;
    }

    public int AddItemAndReturnRemainingQuantity(ItemSO item, int quantity)
    {
        bool isItemNew = false;
        int itemQuantity = quantity;

        if (!CheckIfItemIsInLibrary(item))
        {
            AddItemToLibrary(item);
            isItemNew = true;
        }

        if (item.isStackable == false)
        {
            for (int i = 0; i < inventoryItems.Count; i++)
            {
                while (quantity > 0 && IsInventoryFull() == false)
                {
                    quantity -= AddItemToFirstEmptySlot(item, 1);
                    InformAboutChange();
                }
            }

            if (quantity != itemQuantity)
            {
                ItemAdded?.Invoke(item, itemQuantity - quantity, isItemNew);
            }

            return quantity;
        }

        quantity = AddStackableItem(item, quantity);
        InformAboutChange();

        if (quantity != itemQuantity)
        {
            ItemAdded?.Invoke(item, itemQuantity - quantity, isItemNew);
        }

        return quantity;
    }

    public override void AddItem(InventoryItem item)
    {
        AddItemAndReturnRemainingQuantity(item.item, item.quantity);
    }

    public void UnlockSlot()
    {
        UnlockedInventorySlots += 1;
        inventoryItems.Add(InventoryItem.GetEmptyItem());
    }

    public void LockSlot()
    {
        UnlockedInventorySlots -= 1;
        inventoryItems.RemoveAt(UnlockedInventorySlots);
    }
}
