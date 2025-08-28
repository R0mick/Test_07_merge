using System;
using _Scripts.InventorySystem.View;
using UnityEngine;

namespace _Scripts
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private InventoryManager inventoryManager;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private BattleManager battleManager;

        [SerializeField] private GameObject mergeUIContentParent;
        [SerializeField] private GameObject battleUIContentParent;

        private bool _isItemDragging;
        

        private void OnEnable()
        {
            SimpleEventManager.Instance.OnItemDragging += ItemDragging;
            SimpleEventManager.Instance.OnItemIsOnPosition += ItemOnPosition;

        }

        private void OnDisable()
        {
            SimpleEventManager.Instance.OnItemDragging -= ItemDragging;
            SimpleEventManager.Instance.OnItemIsOnPosition -= ItemOnPosition;

        }

        public void ExpandInventoryByX()
        {
            if (_isItemDragging) return;
            inventoryManager.ExpandInventory(1, 0);
        }

        public void ExpandInventoryByY()
        {
            if (_isItemDragging) return;
            inventoryManager.ExpandInventory(0, 1);
        }

        public void ReRollStorage()
        {
            if (_isItemDragging) return;

            //reroll if we can
            if (gameManager.CurrentReRollsDoneInRound < gameManager.MaxReRollsForRound)
            {
                inventoryManager.RemoveAllItemsFromStorage();

                for (int i = 0; i < gameManager.ItemsInRoll; i++)
                {
                    inventoryManager.CreateRandomItem(1);
                }

                gameManager.CurrentReRollsDoneInRound++;
            }
        }

        public void SwitchUIToBattle()
        {
            SimpleEventManager.Instance.ToBattleClicked();
            
            mergeUIContentParent.SetActive(false);
            battleUIContentParent.SetActive(true);
            
            battleManager.BattlePanel.PrepareBattlePanel();
            
            //add maneken hp    
            //add fill animation to maneken and player hp
            //cooldown animation on weapon
            //shoot and take damage animation      
        }

        private void ItemDragging(InventoryItemUI inventoryItemUI) //todo make better mechanism
        {
            _isItemDragging = true;
        }

        private void ItemOnPosition(InventoryItemUI inventoryItemUI)
        {
            _isItemDragging = false;
        }
    }
}