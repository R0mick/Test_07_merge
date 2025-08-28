using System.Collections.Generic;
using System.Linq;
using _Scripts.InventorySystem.Model;
using _Scripts.InventorySystem.View;
using _Scripts.StorageSystem.Model;
using UnityEngine;
using UnityEngine.UI;

namespace _Scripts.StorageSystem.View //todo to fix merge from cell to cell (need to delete cell) ||||  to fix -> if merging - not highlight inv slots
{
    public class StorageUI : MonoBehaviour
    {
        [Header("Links")]
        [SerializeField] private GameObject storageCellPrefab;
        //[SerializeField] private GameObject storageBuffer;
        [SerializeField] private GameObject storageCellContainer;
        [SerializeField] private GameObject globalItemBuffer;
        
        
        [Header("Tech")]
        [SerializeField] private GameObject background;
        [SerializeField] private GameObject storageContainer;
        [SerializeField] private GridLayoutGroup gridLayoutGroup;
        
        
        [Header("Dynamic fields")]
        [SerializeField] private List<StorageCellUI> storageCellsUIList;
        

        private Storage _storage;


        public Storage Storage
        {
            get => _storage;
            set => _storage = value;
        }
        
        //public GameObject StorageBufferGo => storageBuffer;
        
        public GameObject GlobalBufferGo => globalItemBuffer;


        private void Awake()
        {
            Initialize();
        }

        private void OnEnable()
        {
            SimpleEventManager.Instance.OnItemMerged += RemoveCellContainsItem;
            SimpleEventManager.Instance.OnItemPlacedOnGridManually += RemoveCellContainsItem;
        }
        
        private void OnDisable()
        {
            SimpleEventManager.Instance.OnItemMerged -= RemoveCellContainsItem;
            SimpleEventManager.Instance.OnItemPlacedOnGridManually -= RemoveCellContainsItem;
        }

        private void Initialize()
        {
            _storage = new Storage();
            UpdateStorageVisuals();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            var itemUi = other.GetComponent<InventoryItemUI>();
            if (itemUi == null) return;

            if (itemUi.IsDragging)
            {
                itemUi.PreviousStorageCellGo = null;
                //itemUi.TargetStorageGo = gameObject;
                //itemUi.transform.SetParent(globalItemBuffer.transform);

                RemoveCellContainsItem(other.GetComponent<InventoryItemUI>());
                UpdateStorageVisuals();
            }
        }

        public void PlaceItemInStorage(GameObject itemGo, bool isPlaceManually)
        {
            //Debug.Log($"Place item {itemGo.name} in storage");

            var cellUIScript = GetEmptyCellUI();
            var cellUIGo = cellUIScript.gameObject;
            
            Debug.Log($"placing {itemGo.GetComponent<InventoryItemUI>().name} to cell {cellUIGo.name}");

            if (isPlaceManually)
            {
                itemGo.transform.SetParent(cellUIGo.transform);
                itemGo.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            }

            cellUIScript.StorageCell.PlaceItem(itemGo.GetComponent<InventoryItemUI>().GetInventoryItem());
            var itemGoScript = itemGo.GetComponent<InventoryItemUI>();
            itemGoScript.PreviousStorageCellGo = cellUIGo;
            itemGoScript.TargetStorageGo = null;
            itemGoScript.PreviousSlotGo = null;
            itemGoScript.PreviousSlotGoBackup = null;
            //itemGoScript.IsItemInStorage = true;
            itemGoScript.ActualStorageUI = this;

            UpdateStorageVisuals();
            
            //save
            SimpleEventManager.Instance.SaveGame();
        }
        

        private StorageCellUI GetEmptyCellUI()
        {
            //var cellsList = _storage.GetLootStorageCellsCellList();
            
            StorageCellUI cellUIScript;
            
            if (!storageCellsUIList.Any(x => x.StorageCell.IsEmpty))
            {
                Debug.Log("no empty cells - create");
                var cellUIGo = Instantiate(storageCellPrefab, storageCellContainer.transform);
                cellUIScript = cellUIGo.GetComponent<StorageCellUI>();
                cellUIScript.Initialize(_storage);
                cellUIScript.CreateCellAndAssign();
                storageCellsUIList.Add(cellUIScript);
            }
            else
            {
                cellUIScript = storageCellsUIList.First(x => x.StorageCell.IsEmpty);
            }
            return cellUIScript;
        }

        public void RemoveCellContainsItem(InventoryItemUI itemUI)
        {
            var cellUI = storageCellsUIList.Find(x => x.StorageCell.Item == itemUI.GetInventoryItem());
            if (cellUI != null)
            {
                _storage.RemoveStorageCell(cellUI.StorageCell);
                storageCellsUIList.Remove(cellUI);
                Destroy(cellUI.gameObject);
            }
        }

        private void UpdateStorageVisuals() //todo to scriptable ?
        {
            var backRect = background.GetComponent<RectTransform>();
            var size = backRect.sizeDelta;
            var cellCount = storageCellsUIList.Count;
            var padding = gridLayoutGroup.padding;
            var spacing = gridLayoutGroup.spacing;
            var newSize = new Vector2(gridLayoutGroup.cellSize.x * 3 + (padding.left *2) + (spacing.x *2) , size.y);

            if (cellCount <= 3)
            {
                backRect.sizeDelta = newSize;
            }
            else
            {
                backRect.sizeDelta = new Vector2(gridLayoutGroup.cellSize.x * cellCount + (padding.left * (cellCount-1)) + (spacing.x *cellCount), size.y);
            }
        }
    }
}