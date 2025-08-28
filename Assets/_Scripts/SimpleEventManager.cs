using System;
using _Scripts.Battle;
using _Scripts.Enums;
using _Scripts.InventorySystem.Data;
using _Scripts.InventorySystem.Model;
using _Scripts.InventorySystem.View;
using UnityEngine;

namespace _Scripts
{
    public class SimpleEventManager:MonoBehaviour
    {
        public static SimpleEventManager Instance;
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
        
        public event Action<InventoryItemUI> OnItemIsOnPosition;
        public void ItemIsOnPosition(InventoryItemUI itemUi)
        {
            OnItemIsOnPosition?.Invoke(itemUi);
        }
        
        public event Action<InventoryItemUI, bool> OnSetMergeCanBeActivated;
        public void SetMergeCanBeActivated(InventoryItemUI itemUi, bool isActive)
        {
            OnSetMergeCanBeActivated?.Invoke(itemUi, isActive);
        }
        
        public event Action<InventoryItemUI> OnItemDragging;
        
        public void ItemDragging(InventoryItemUI itemUi)
        {
            OnItemDragging?.Invoke(itemUi);
        }
        
        public event Action<InventoryItemUI> OnItemDropped;
        public void ItemDropped(InventoryItemUI itemUi)
        {
            OnItemDropped?.Invoke(itemUi);
        }
        
        
        public event Action<InventoryItemUI> OnItemMerged;
        public void ItemMerged(InventoryItemUI itemUI)
        {
            OnItemMerged?.Invoke(itemUI);
        }
        
        public event Action<InventoryItemUI> OnItemPlacedOnGridManually;
        public void ItemPlacedOnGridManually(InventoryItemUI itemUI)
        {
            OnItemPlacedOnGridManually?.Invoke(itemUI);
        }
        
        public event Action<ItemDataSo> OnItemClicked;
        public void ItemClicked(ItemDataSo itemSo)
        {
            OnItemClicked?.Invoke(itemSo);
            
            
        }
        
        public event Action OnToBattleClicked;
        public void ToBattleClicked()
        {
            OnToBattleClicked?.Invoke();
        }
        
        
        public event Action<GameObject, ItemUseAnimationType> OnItemUseAnimation;
        public void ItemUseAnimation(GameObject item, ItemUseAnimationType animationType)
        {
            OnItemUseAnimation?.Invoke(item, animationType);
        }
        
        public event Action<EnemyUnit> OnUnitTakeDamage;
        public void UnitTakeDamage(EnemyUnit enemyUnit)
        {
            OnUnitTakeDamage?.Invoke(enemyUnit);
        }

        public event Action<PlayerUnit> OnUnitHeals; //todo to refactor character system
        public void UnitHeals(PlayerUnit playerUnit)
        {
            OnUnitHeals?.Invoke(playerUnit);
        }
        
        
        public event Action OnSaveGame;
        public void SaveGame()
        {
            OnSaveGame?.Invoke();
        }
        
        public event Action OnLoadGame;
        public void LoadGame()
        {
            OnLoadGame?.Invoke();
        }
        
        public event Action OnClearSaveData;
        public void ClearSaveData()
        {
            OnClearSaveData?.Invoke();
        }
        
        public event Func<bool> OnSaveExistRequest;
        public bool SaveExistRequest()
        {
            return OnSaveExistRequest != null && OnSaveExistRequest.Invoke();
        }
    }
}