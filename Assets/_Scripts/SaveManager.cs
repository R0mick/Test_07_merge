using System;
using _Scripts.Enums;
using _Scripts.InventorySystem.View;
using _Scripts.SaveSystem;
using UnityEngine;

namespace _Scripts
{
    public class SaveManager : MonoBehaviour //todo add more comments for json logic
    {
        
        private const string InventoryPrefsKey = "savedInventory";
        private const string GameStatusPrefsKey = "savedGameStatus"; //todo do we need save in battle ? I thing we need save before battle
        private const string SaveVersionPrefsKey = "savedGameVersion";
        
        [SerializeField] GameManager gameManager;
        [SerializeField] InventoryManager inventoryManager;

        private bool _isLoading;


        private void OnEnable()
        {
            SimpleEventManager.Instance.OnSaveGame += SaveGame;
            SimpleEventManager.Instance.OnLoadGame += LoadGame;
            SimpleEventManager.Instance.OnClearSaveData += ClearAllPrefs;
            SimpleEventManager.Instance.OnSaveExistRequest += SaveExists;
        }

        private void OnDisable()
        {
            SimpleEventManager.Instance.OnSaveGame -= SaveGame;
            SimpleEventManager.Instance.OnLoadGame -= LoadGame;
            SimpleEventManager.Instance.OnClearSaveData -= ClearAllPrefs;
            SimpleEventManager.Instance.OnSaveExistRequest -= SaveExists;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                SaveGame();
            }

            if (Input.GetKeyDown(KeyCode.L))
            {
                LoadGame();
            }
        }

        private void SaveGame()
        {
            if(_isLoading) return; //!! handles auto saves in different places while loading invocations
            
            //save inventory
            var inventorySaveData = CreateInventorySaveData();
            SaveStructToJsonToPrefs(inventorySaveData, InventoryPrefsKey);

            
            
            //print items
            Debug.Log("Game saved");
            string json = JsonUtility.ToJson(inventorySaveData, true);
            Debug.Log(json);

        }
        
        private void LoadGame()
        {
            _isLoading = true;
            
            //inventory todo extract method
            
            inventoryManager.RemoveAllItemsFromGame();
            var inventorySaveData = LoadFromPrefsToJson<InventorySaveData>(InventoryPrefsKey);
            
            //Debug.Log(inventorySaveData.inventorySize.x);
            //Debug.Log(inventorySaveData.inventorySize.y); 
            
            //expand inventory
            inventoryManager.ExpandCurrentInventory(inventorySaveData.inventorySize);

            //create and place items
            foreach (var itemData in inventorySaveData.savedItems)
            {
                if (itemData.itemPlace == ItemPlace.OnGrid)
                {
                    var itemUI = inventoryManager.CreateInventoryItem(itemData.itemType,itemData.itemLvl);
                    inventoryManager.PlaceItemOnGridManually(itemUI, itemData.topLeftPositionOnGrid);
                }else if (itemData.itemPlace == ItemPlace.InStorage)
                {
                    inventoryManager.CreateInventoryItem(itemData.itemType, itemData.itemLvl);
                }
            }
            
            _isLoading = false;
            
            Debug.Log("Game loaded");
            string json = JsonUtility.ToJson(inventorySaveData, true);
            Debug.Log(json);
        }


        private InventorySaveData CreateInventorySaveData()
        {
            var itemsOnGrid = inventoryManager.GetItemsUIOnGrid();
            var itemsInStorage = inventoryManager.GetItemsUIInStorage();
            var hoveringItems = inventoryManager.GetHoveringItemsUI();

            var inventorySaveData = new InventorySaveData();

            //inventory size
            inventorySaveData.inventorySize = new Vector2Int(inventoryManager.GetCurrentGrid().GridWidth, inventoryManager.GetCurrentGrid().GridHeight);
            //Debug.Log(inventoryManager.GetCurrentGrid().GridWidth);
            //Debug.Log(inventoryManager.GetCurrentGrid().GridHeight);
            
            //items
            foreach (var itemUI in itemsOnGrid)
            {
                var convertedItem = ConvertInventoryItemUIToItemSaveData(itemUI);
                inventorySaveData.savedItems.Add(convertedItem);
            }

            foreach (var itemUI in itemsInStorage)
            {
                var convertedItem = ConvertInventoryItemUIToItemSaveData(itemUI);
                inventorySaveData.savedItems.Add(convertedItem);
            }
            
            foreach (var itemUI in hoveringItems)
            {
                itemUI.CurrentItemsPlace = ItemPlace.InStorage; //fix place hovering -> in storage
                var convertedItem = ConvertInventoryItemUIToItemSaveData(itemUI);
                inventorySaveData.savedItems.Add(convertedItem);
            }

            return inventorySaveData;
        }

        private ItemSaveData ConvertInventoryItemUIToItemSaveData(InventoryItemUI itemUI)
        {
            var item = itemUI.GetInventoryItem();
            Vector2Int gridXY;
            if (itemUI.CurrentItemsPlace == ItemPlace.OnGrid)
            {
                var slot = itemUI.PreviousSlotGo.GetComponent<InventorySlotUI>().InventorySlot;
                gridXY = new Vector2Int(slot.SlotX, slot.SlotY);
                //cellId = -1;
            }
            else
            {
                //cellId = -1;
                gridXY = new Vector2Int(-1, -1);

            }

            var savedItem = new ItemSaveData(item.ItemType, item.ItemLevel, itemUI.CurrentItemsPlace,
                gridXY);
            
            return savedItem;
        }


        //Utility
        
        private void SaveStructToJsonToPrefs<T>(T data, string preffsName)
        {
            
            string dataToJson = JsonUtility.ToJson(data);

            // save json string to PlayerPrefs
            PlayerPrefs.SetString(preffsName, dataToJson);
            PlayerPrefs.Save(); // not forget to save!
        }
        
        private T LoadFromPrefsToJson<T>(string preffsName)
        {
            
            if (PlayerPrefs.HasKey(preffsName))
            {
                string loadedJson = PlayerPrefs.GetString(preffsName);
                var loadedStruct = JsonUtility.FromJson<T>(loadedJson);
                return loadedStruct;
            }

            return default;
        }

        private void ClearPref(string prefKeyName)
        {
            PlayerPrefs.DeleteKey(prefKeyName);
            PlayerPrefs.Save();
        }
        
        private void ClearAllPrefs()
        {
            Debug.Log("Clearing all prefs");
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            Debug.Log(SaveExists());
        }
        
        private bool SaveExists()
        {
            return PlayerPrefs.HasKey(InventoryPrefsKey);
        }
    }
}