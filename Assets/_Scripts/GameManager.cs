using System;
using System.Collections.Generic;
using System.Linq;
using _Scripts.Inventory;
using _Scripts.Inventory.Model;
using _Scripts.InventorySystem.Model;
using _Scripts.InventorySystem.View;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace _Scripts
{
    public class GameManager : MonoBehaviour
    {
        [Header("Managers links")] 
        [SerializeField] private InventoryManager inventoryManager;
        [SerializeField] private StorageUI storageUI;

        [Header("Game data")] 
        [SerializeField] private int itemsInStartRoll;
        [SerializeField] private int round;
        [SerializeField] private int maxReRollsForRound;
        [SerializeField] private int currentReRollsDoneInRound;
        [SerializeField] private int itemsInRoll;


        public int Round
        {
            get => round;
            set => round = value;
        }

        public int MaxReRollsForRound
        {
            get => maxReRollsForRound;
            set => maxReRollsForRound = value;
        }

        public int CurrentReRollsDoneInRound
        {
            get => currentReRollsDoneInRound;
            set => currentReRollsDoneInRound = value;
        }

        public int ItemsInRoll
        {
            get => itemsInRoll;
            set => itemsInRoll = value;
        }

        private void OnEnable()
        {
            SimpleEventManager.Instance.OnToBattleClicked += ToBattle;
        }
        
        private void OnDisable()
        {
            SimpleEventManager.Instance.OnToBattleClicked -= ToBattle;
        }


        private void Update()
        {
            /*
            if (Input.GetKeyDown(KeyCode.X))
            {
                PrintGrid(inventoryManager.GetCurrentGrid());
            }
            
            if (Input.GetKeyDown(KeyCode.Z))
            {
                inventoryManager.ExpandInventory(4,3);
            }
            
            if (Input.GetKeyDown(KeyCode.B))
            {
                var itemsList = inventoryManager.GetSpawnedItems();

                var itemUIGo = itemsList.First(item =>
                    item.GetComponent<InventoryItemUI>().GetInventoryItem().ItemType.Equals("gun"));

                Debug.Log(itemUIGo.name);
                
                inventoryManager.PlaceItemOnGridManually(itemUIGo.GetComponent<InventoryItemUI>(), new Vector2Int(0,0));
            }
            */

          
        }

        
        private void Start()
        {
            for (int i = 0; i < itemsInStartRoll; i++)
            {
                inventoryManager.CreateRandomItem(1);
            }
            /*inventoryManager.CreateInventoryItem("gun",1);
            inventoryManager.CreateInventoryItem("gun",1);
            inventoryManager.CreateInventoryItem("gun",1);
            inventoryManager.CreateInventoryItem("pistol",1);
            inventoryManager.CreateInventoryItem("pistol",1);
            inventoryManager.CreateInventoryItem("coffee",1);*/
            
            
        }


        private void ToBattle()
        {

            /*var items = inventoryManager.GetItemsUIOnGrid();

            foreach (var item in items)
            {
                Debug.Log(item.name);
            }*/

            //start battle coroutine
        }
    }
}