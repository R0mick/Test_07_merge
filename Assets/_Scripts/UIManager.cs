using System;
using _Scripts.InventorySystem.View;
using UnityEngine;
using UnityEngine.SceneManagement;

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
            SimpleEventManager.Instance.OnItemDropped += ItemNotDragging;
            SimpleEventManager.Instance.OnItemIsOnPosition += ItemNotDragging; //todo to handle this

        }

        private void OnDisable()
        {
            SimpleEventManager.Instance.OnItemDragging -= ItemDragging;
            SimpleEventManager.Instance.OnItemDropped -= ItemNotDragging;
            SimpleEventManager.Instance.OnItemIsOnPosition -= ItemNotDragging;

        }

        public void ExpandInventoryByX()
        {
            if (_isItemDragging) return;
            inventoryManager.ExpandCurrentInventory(1, 0);
            
        }

        public void ExpandInventoryByY()
        {
            if (_isItemDragging) return;
            inventoryManager.ExpandCurrentInventory(0, 1);
        }

        public void ReRollStorage()
        {
            
            Debug.Log(_isItemDragging);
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
            
            //save
            SimpleEventManager.Instance.SaveGame();
        }

        public void SwitchUIToBattle()
        {
            SimpleEventManager.Instance.ToBattleClicked();
            
            mergeUIContentParent.SetActive(false);
            battleUIContentParent.SetActive(true);
            
            battleManager.BattlePanel.PrepareBattlePanel();
            
        }

        public void ResetGame()
        {
            SimpleEventManager.Instance.ClearSaveData();
            SceneManager.LoadScene("SampleScene");
        }

        private void ItemDragging(InventoryItemUI inventoryItemUI) //todo make better mechanism
        {
            _isItemDragging = true;
        }

        private void ItemNotDragging(InventoryItemUI inventoryItemUI)
        {
            _isItemDragging = false;
        }
    }
}