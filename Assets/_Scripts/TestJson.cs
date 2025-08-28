using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace _Scripts
{
    public class TestJson : MonoBehaviour
    {
        public InventoryTest inventory = new InventoryTest();

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                SaveToJsonToPreffs();
                Debug.Log("saved");
            }
            
            if (Input.GetKeyDown(KeyCode.D))
            {
                LoadFromPreffsToJson();
                Debug.Log("loaded");
            }
        }

        public void SaveToJsonToPreffs()
        {
            string inventoryToJson = JsonUtility.ToJson(inventory);

            // Сохраняем JSON строку в PlayerPrefs
            PlayerPrefs.SetString("InventoryData", inventoryToJson);
            PlayerPrefs.Save(); // Не забываем сохранять!
        }




        public void LoadFromPreffsToJson()
        {
            if (PlayerPrefs.HasKey("InventoryData"))
            {
                string loadedJson = PlayerPrefs.GetString("InventoryData");
                InventoryTest loadedInventory = JsonUtility.FromJson<InventoryTest>(loadedJson);
                inventory = loadedInventory;
            }
        }

        public void CleanCurrentPreffs(string preffsKeyName)
        {
            PlayerPrefs.DeleteKey(preffsKeyName);
            PlayerPrefs.Save();
        }
        
        public void CleanAll()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }




    [System.Serializable]
    public class InventoryTest
    {
        public int goldCoins;
        public bool isFull;
        public List<Items> itemsList = new();
        
    }


    [System.Serializable]
    public class Items
    {
        public string itemName;
        public string itemDesc;
    }

}
