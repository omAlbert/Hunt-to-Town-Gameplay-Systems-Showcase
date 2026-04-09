using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    public static InventoryController instance;

    [Header("UIs controllers")]
    [Space(5f)]
    [SerializeField] private InventoryUIController inventoryUIController;
    [SerializeField] private InventoryUIController gorkChestUIController;

    private InventoryUIController currentUIController;

    [SerializeField] private HUDController hudController;
    [SerializeField] private ItemActionsMenuButtons itemsMenuButtons;

    [Space(10f)]
    [Header("Inventories")]
    [Space(5f)]
    [SerializeField] private InventoryData inventoryData;
    [SerializeField] private EquippedItemsInventoryData inventoryDataEquippedItems;
    [SerializeField] private GorkChestInventoryData inventoryDataGorkChest;

    private InventoryBaseSO currentInventoryUsing;

    [Space(10f)]
    [Header("Others")]
    [Space(10f)]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private bool gorkChestIsInScene;

    public bool IsGorkChestIsInScene { get { return gorkChestIsInScene; } set { gorkChestIsInScene = value; } }

    private bool deletingItemInProcess = false;
    private bool movingItemInProccess = false;
    private bool selectQuantityToMoveItemInProccess = false;

    private InventoryItem itemToMove;

    private bool gorkChestPanelOpen;

    public event Action<ItemSO, int, bool> ItemAdded;

    private void OnEnable()
    {
        inventoryUIController.ItemInfoRequested += HandleItemInfoRequestInventory;

        inventoryData.InventoryUpdated += UpdateInventoryUI;
        inventoryData.GoldasUpdated += UpdateGoldasUI;
        inventoryDataEquippedItems.InventoryUpdated += UpdateEquippedItemsInventoryUI;
        inventoryDataGorkChest.InventoryUpdated += UpdateGorkChestInventoryUI;

        inventoryUIController.DescriptionRequested += HandleDescriptionRequest;

        inventoryData.ItemAdded += ItemWasAdded;

        gorkChestUIController.ItemInfoRequested += HandleItemInfoRequestInventory;
        gorkChestUIController.DescriptionRequested += HandleDescriptionRequest;
    }

    private void OnDisable()
    {
        inventoryUIController.ItemInfoRequested -= HandleItemInfoRequestInventory;

        inventoryData.InventoryUpdated -= UpdateInventoryUI;
        inventoryData.GoldasUpdated -= UpdateGoldasUI;
        inventoryDataEquippedItems.InventoryUpdated -= UpdateEquippedItemsInventoryUI;
        inventoryDataGorkChest.InventoryUpdated -= UpdateGorkChestInventoryUI;

        inventoryUIController.DescriptionRequested -= HandleDescriptionRequest;

        inventoryData.ItemAdded -= ItemWasAdded;

        gorkChestUIController.ItemInfoRequested -= HandleItemInfoRequestInventory;
        gorkChestUIController.DescriptionRequested -= HandleDescriptionRequest;
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        SetCurrentUIController(false);
        PrepareUI();
        PrepareInventoryData();
    }
    private void Start()
    {
        inventoryData.InformAboutGoldasChange();
    }

    public void SetCurrentUIController(bool isGorkChest)
    {
        currentUIController = isGorkChest ? gorkChestUIController : inventoryUIController;
        currentInventoryUsing = isGorkChest ? inventoryDataGorkChest : inventoryData;

        itemsMenuButtons.SetCurrentUIController(currentUIController);
    }

    public void SetDeleteItemInProcess(bool inProcess)
    {
        deletingItemInProcess = inProcess;
    }

    public void SetMovingItemInProcess(bool inProcess)
    {
        movingItemInProccess = inProcess;
    }

    public void SetSelectQuantityToMoveInProcess(bool inProcess)
    {
        selectQuantityToMoveItemInProccess = inProcess;
    }

    public void SumQuantityToEquippedItem(EquippableItemsEnum type, int quantityToSum)
    {
        itemsMenuButtons.SumQuantityToEquippedItem(type, quantityToSum);
    }

    public void SetItemToMove(InventoryItem item)
    {
        itemToMove = item;
    }

    public void UnlockInventorySlot()
    {
        if (inventoryData.UnlockedInventorySlots < inventoryData.InventoryMaxSize)
        {
            inventoryData.UnlockSlot();
            UpdateInventorySlots(inventoryData.UnlockedInventorySlots - 1, true);
        }
    }

    public void LockInventorySlot()
    {
        if (inventoryData.UnlockedInventorySlots > 1)
        {
            if (!inventoryData.GetItemAt(inventoryData.UnlockedInventorySlots-1).IsEmpty)
            {
                inventoryData.DeleteItemAtPosition(inventoryData.UnlockedInventorySlots-1);
            }

            inventoryData.LockSlot();
            UpdateInventorySlots(inventoryData.UnlockedInventorySlots, false);
        }
    }

    #region Initialize Inventory & UI
    private void PrepareInventoryData()
    {
        inventoryData.Initialize();
        inventoryDataEquippedItems.Initialize();
        inventoryDataGorkChest.Initialize();
    }

    private void PrepareUI()
    {
        hudController.Initialize();
        inventoryUIController.InitializeInventoryUI();
        gorkChestUIController.InitializeInventoryUI();
    }

    #endregion

    #region Update UI
    public void Update_HUD_UI()
    {
        inventoryDataEquippedItems.InformAboutChange();
    }

    private void UpdateInventoryUI(Dictionary<int, InventoryItem> inventoryState)
    {
        inventoryUIController.ResetAllItems();
        foreach (var item in inventoryState)
        {
            inventoryUIController.UpdateData(item.Key, item.Value.item.image, item.Value.quantity);
        }
    }
    private void UpdateGoldasUI(int goldas)
    {
        inventoryUIController.UpdateGoldasQuantity(goldas);
        hudController.UpdateGoldasQuantity(goldas);
    }

    private void UpdateEquippedItemsInventoryUI(Dictionary<int, InventoryItem> inventoryState)
    {
        inventoryUIController.ResetEquipedItems();
        hudController.ResetEquipedItems();

        foreach (var item in inventoryState)
        {
            hudController.UpdateEquippedItemsData(item.Key, item.Value.item.image, item.Value.quantity);
            inventoryUIController.UpdateEquippedItemsData(item.Key, item.Value.item.image, item.Value.quantity);
        }
    }

    private void UpdateGorkChestInventoryUI(Dictionary<int, InventoryItem> inventoryState)
    {
        gorkChestUIController.ResetAllItems();
        foreach (var item in inventoryState)
        {
            gorkChestUIController.UpdateData(item.Key, item.Value.item.image, item.Value.quantity);
        }
    }

    private void UpdateInventorySlots(int slotIndex, bool unlock)
    {
        inventoryUIController.UpdateSlot(slotIndex, unlock);
    }

    #endregion

    #region Add/Remove Items & goldas
    private void ItemWasAdded(ItemSO item, int quantity, bool isNew)
    {
        hudController.NewItemAdquired(item, quantity, isNew);
        ItemAdded?.Invoke(item, quantity, isNew);
    }
    public void AddItem(ItemSO item, int quantity)
    {  
        inventoryData.AddItemAndReturnRemainingQuantity(item, quantity);
    }

    public void RemoveItem(ItemSO item, int quantity)
    {
        inventoryData.RemoveItems(item, quantity);
    }

    public int AddPickedItem(ItemSO item, int quantity)
    {
        return inventoryData.AddItemAndReturnRemainingQuantity(item, quantity);
    }

    public void AddGoldas(int quantity)
    {
        inventoryData.Goldas += quantity;
    }

    public void RemoveGoldas(int quantity)
    {
        inventoryData.Goldas -= quantity;
    }

    public int GetGoldas()
    {
        return inventoryData.Goldas;
    }

    #endregion

    #region Item info & description requested

    private void HandleDescriptionRequest(int itemIndex)
    {
        InventoryItem inventoryItem = currentInventoryUsing.GetItemAt(itemIndex);
        if (inventoryItem.IsEmpty)
        {
            currentUIController.ResetDescription();
            return;
        }
        ItemSO item = inventoryItem.item;
        currentUIController.UpdateDescription(item.image, item.itemName, item.description);
    }

    private InventoryItem HandleItemInfoRequestInventory(int itemIndex)
    {
        return currentInventoryUsing.GetItemAt(itemIndex);
    }
    #endregion

    #region Open & Unlock inventory
    public void InventoryKeyPressed()
    {
        SetCurrentUIController(false);
        inventoryUIController.ShowInventoryPanel();

        gorkChestPanelOpen = false;
        itemsMenuButtons.SetIsUsingGrokChestUIController(false);

        foreach (var item in inventoryData.GetCurrentInventoryState())
        {
            inventoryUIController.UpdateData(item.Key, item.Value.item.image, item.Value.quantity);
        }
        
        foreach (var item in inventoryDataEquippedItems.GetCurrentInventoryState())
        {
            inventoryUIController.UpdateEquippedItemsData(item.Key, item.Value.item.image, item.Value.quantity);
        }
    }

    public void GorkChestOpened()
    {
        SetCurrentUIController(true);
        gorkChestUIController.ShowGorkChestPanel();
        gorkChestPanelOpen = true;
        itemsMenuButtons.SetIsUsingGrokChestUIController(true);

        foreach (var item in inventoryDataGorkChest.GetCurrentInventoryState())
        {
            gorkChestUIController.UpdateData(item.Key, item.Value.item.image, item.Value.quantity);
        }
    }
    public void UnlockInventory(bool unlocked)
    {
        inventoryData.InventoryUnlocked = unlocked;
    }
    #endregion

    #region Close Inventory and cancel actions
    public bool CloseUI()
    {
        if (deletingItemInProcess)
        {
            CancelDeletingAction();
            return false;
        }

        if (movingItemInProccess)
        {
            CancelMovingItem();
            return false;
        }

        if (selectQuantityToMoveItemInProccess)
        {
            CancelQuantityToMoveSelectionAction();
            return false;
        }

        if (gorkChestPanelOpen)
            return gorkChestUIController.CloseInventory();
        else
            return inventoryUIController.CloseInventory();
    }

    public void CloseAllTavsAndInventory()
    {
        if (deletingItemInProcess)
            CancelDeletingAction();
        if (movingItemInProccess)
            CancelMovingItem();
        if (selectQuantityToMoveItemInProccess)
            CancelQuantityToMoveSelectionAction();

        currentUIController.CloseInventory();
    }

    private void CancelDeletingAction()
    {
        currentUIController.CancelDeletingAction();
        deletingItemInProcess = false;
    }

    private void CancelMovingItem()
    {
        itemsMenuButtons.CancelMovingItem();
    }

    private void CancelQuantityToMoveSelectionAction()
    {
        inventoryUIController.CancelSelectQuantityToMove();
        selectQuantityToMoveItemInProccess = false;
    }

    #endregion

    #region Getters & Checkers
    public bool CheckIfItemIsEquipped(EquippableItemsEnum type)
    {
        return inventoryDataEquippedItems.CheckIfItemIsEquipped(type);
    }

    public ConsumableSO GetEquippedConsumable()
    {
        return inventoryDataEquippedItems.GetEquippedItem(EquippableItemsEnum.Consumable).item.consumableEffect;
    }

    public bool IsInventoryFull()
    {
        return inventoryData.IsInventoryFull();
    }

    public InventoryData GetInventoryData()
    {
        return inventoryData; 
    }

    public int GetQuantityInPossesionOfAnItem(ItemSO item)
    {
        return inventoryData.CheckHowManyItemsYouHave(item);
    }

    #endregion
}
