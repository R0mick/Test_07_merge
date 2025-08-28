using System;
using System.Collections.Generic;
using _Scripts.InventorySystem.View;
using UnityEngine;

namespace _Scripts.Battle
{
    public class BattlePanel : MonoBehaviour
    {
        [Header("Links")] 
        [SerializeField] private InventoryManager inventoryManager;
        [SerializeField] private BattleManager battleManager;
        [SerializeField] private GameObject itemsPanel;
        [SerializeField] private GameObject battleItemPrefab;

        [Header("Dynamic fields")] [SerializeField]
        private List<BattleItem> battleItems;



        public void PrepareBattlePanel()
        {
            spawnBattleItemsOnPanel();
        }

        private void spawnBattleItemsOnPanel()

        {
            var itemsOnGrid = inventoryManager.GetItemsUIOnGrid();
            
            Debug.Log(itemsOnGrid.Count);
            
            if (itemsOnGrid.Count >= 0)
            {
                foreach (var itemUI in itemsOnGrid)
                {
                    SpawnBattleItem(itemUI);
                }
            }
            else
            {
                Debug.Log("No items on the grid");
            }
        }
        
        private void SpawnBattleItem(InventoryItemUI inventoryItemUI)
        {

            var battleItemGo = Instantiate(battleItemPrefab, itemsPanel.transform);
            battleItemGo.GetComponent<BattleItem>()
                .Initialize(inventoryItemUI.GetInventoryItem().ItemDataSo, battleManager);
            battleItems.Add(battleItemGo.GetComponent<BattleItem>());



        }
    }

}