using System.Collections.Generic;
using System.Linq;
using _Scripts.Enums;
using _Scripts.InventorySystem.Data;
using _Scripts.InventorySystem.Model;
using _Scripts.InventorySystem.View;
using _Scripts.StorageSystem.View;
using UnityEngine;
using UnityEngine.UI;

namespace _Scripts
{
    public class InventoryManager : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField] private StorageUI storageUI;
        
        
        [Header("InventorySystem Links")]
        [SerializeField]private InventoryDataSo startInventoryDataSo;

        [SerializeField]private GameObject inventorySlotPrefab;
        [SerializeField]private RectTransform backgroundRectTransform;

        [SerializeField]private RectTransform slotsContainerRectTransform;
        [SerializeField]private GridLayoutGroup slotsGridLayoutGroup;
        
        [SerializeField] private GameObject itemsContainer;
        [SerializeField] private GameObject globalItemsBuffer;


        [Header("Items Links")]
        [SerializeField] private GameObject inventoryItemPrefab;

        [SerializeField] private List<ItemDataSo> itemsSo;


        private InventoryGrid _inventoryGridCurrent;

        //private readonly List<GameObject> _spawnedGrids = new ();
        private readonly List<GameObject> _allItemsGoList = new ();
        private readonly List<GameObject> _spawnedInventorySlots = new (); //todo dictionary?


        /*private void Awake()
        {
            CreateStartInventory();
        }*/


        private void OnEnable()
        {
            SimpleEventManager.Instance.OnItemMerged += RemoveItemGoFromAllItemsGoList;
        }
        
        private void OnDisable()
        {
            SimpleEventManager.Instance.OnItemMerged -= RemoveItemGoFromAllItemsGoList;
        }

        public void CreateStartInventory()
        {
             //configuring inventory-----
            //-create inventory model
            
            _inventoryGridCurrent = new InventoryGrid(startInventoryDataSo.GridName, startInventoryDataSo.SlotsCountW, startInventoryDataSo.SlotsCountH);

            //-create inventory view
            //calculate size for background and slot container
            float backgroundWidth = startInventoryDataSo.SlotsPadding * 2 + startInventoryDataSo.SlotsCountW * startInventoryDataSo.SlotEdgePixelSize + (startInventoryDataSo.SlotsCountW- 1)* startInventoryDataSo.SlotsSpacing; 
            float backgroundHeight = startInventoryDataSo.SlotsPadding * 2 + startInventoryDataSo.SlotsCountH * startInventoryDataSo.SlotEdgePixelSize + (startInventoryDataSo.SlotsCountH- 1)* startInventoryDataSo.SlotsSpacing;
            
            //configuring go's
            //-background
            backgroundRectTransform.sizeDelta = new Vector2(backgroundWidth, backgroundHeight);
            
            //Debug.Log(backgroundWidth);
            //Debug.Log(backgroundHeight);
            
            //-slot container
            slotsContainerRectTransform.sizeDelta = new Vector2(backgroundWidth, backgroundHeight);
            slotsGridLayoutGroup.cellSize = new Vector2(startInventoryDataSo.SlotEdgePixelSize, startInventoryDataSo.SlotEdgePixelSize);
            slotsGridLayoutGroup.padding.left = startInventoryDataSo.SlotsPadding;
            slotsGridLayoutGroup.padding.right = startInventoryDataSo.SlotsPadding;
            slotsGridLayoutGroup.padding.top = startInventoryDataSo.SlotsPadding;
            slotsGridLayoutGroup.padding.bottom = startInventoryDataSo.SlotsPadding;
            slotsGridLayoutGroup.spacing = new Vector2(startInventoryDataSo.SlotsSpacing, startInventoryDataSo.SlotsSpacing);

            //create slots
            for (int y = 0; y < startInventoryDataSo.SlotsCountH; y++)
            {
                for (int x = 0; x < startInventoryDataSo.SlotsCountW; x++)
                {
                    GameObject slotGo = Instantiate(inventorySlotPrefab, slotsContainerRectTransform);
                    slotGo.GetComponent<InventorySlotUI>().InitializeInventorySlotUI(_inventoryGridCurrent.GetSlot(x, y),_inventoryGridCurrent,startInventoryDataSo);
                    
                    _spawnedInventorySlots.Add(slotGo);
                }
            }
            Canvas.ForceUpdateCanvases(); //!! need to update layout on canvas before calculating corners (we can use anchored position instead) //handle placing items in default inventory from start
            //_spawnedGrids.Add(inventoryItemPrefab);
        }

        //puts item in storage by default
        public InventoryItemUI CreateInventoryItem(string itemType, int itemLvl)
        {
            var targetItem = itemsSo.Find(x => x.ItemType.Equals(itemType) && x.ItemLevel == itemLvl);
            if (targetItem != null)
            {
                InventoryItem gun = new InventoryItem(targetItem);
                GameObject itemGo = Instantiate(inventoryItemPrefab, globalItemsBuffer.transform);
                itemGo.GetComponent<InventoryItemUI>().InitializeInventoryItemUI(gun, startInventoryDataSo,itemsContainer);
                _allItemsGoList.Add(itemGo);// handle auto save in place in storage (can't find item in AllItems cause we add it after placing method)
                PlaceItemInStorageSlotManually(itemGo.GetComponent<InventoryItemUI>());

                return itemGo.GetComponent<InventoryItemUI>();
            }
            else
            {
                Debug.Log($"Item {itemType} lvl {itemLvl} is not found in itemsSo list");
                return null;
            }
        }

        public void CreateRandomItem(int lvl)
        {
            var itemsSoBylvl = itemsSo.FindAll(x => x.ItemLevel == lvl);
            var randomSo = itemsSoBylvl[Random.Range(0, itemsSoBylvl.Count)];
            CreateInventoryItem(randomSo.ItemType, lvl);
        }
        

        public void PlaceItemInStorageSlotManually(InventoryItemUI inventoryItemUi)
        {
            storageUI.PlaceItemInStorage(inventoryItemUi.gameObject, true);
        }

        public void PlaceItemOnGridManually(InventoryItemUI inventoryItemUI, Vector2Int position)
        {

            if (!TryFindSlotUI(position, out var targetSlotUi))
            {
                Debug.LogError($"Can't find slot {position.x}:{position.y} for {inventoryItemUI.GetInventoryItem().ItemName} {inventoryItemUI.GetInventoryItem().ItemLevel}. Can't place item");
                return; 
            }
            
            
            if (!_inventoryGridCurrent.CanPlaceItem(inventoryItemUI.GetInventoryItem(), position.x, position.y))
            {
                Debug.LogWarning($"Can't place item on grid \"{_inventoryGridCurrent.GridName}\" position {position.x},{position.y}" );
                return;
            }
            
            inventoryItemUI.PlaceItemOnGrid(_inventoryGridCurrent, targetSlotUi,true);
            
        }

        private bool TryFindSlotUI(Vector2Int position, out InventorySlotUI slotUI) //todo add dictionary <grid,slots list>
        {
            /*InventorySlotUI targetSlotUi = _spawnedInventorySlots.Find(slot =>
                    slot.GetComponent<InventorySlotUI>().InventorySlot.SlotX.Equals(position.x) &&
                    slot.GetComponent<InventorySlotUI>().InventorySlot.SlotY.Equals(position.y))
                .GetComponent<InventorySlotUI>();*/

            var slotGo  = _spawnedInventorySlots.Find(slot =>
            {
                var ui = slot.GetComponent<InventorySlotUI>();
                return ui.InventorySlot.SlotX == position.x && ui.InventorySlot.SlotY == position.y;
            });


            if (slotGo  == null)
            {
                slotUI = null;
                return false;
            }

            slotUI = slotGo.GetComponent<InventorySlotUI>();
            return true;

        }

        public InventoryGrid GetCurrentGrid()
        {
            return _inventoryGridCurrent;
        }

        public List<GameObject> GetSpawnedItems()
        {
            return _allItemsGoList;
        }

        public List<GameObject> GetSpawnedSlots()
        {
            return _spawnedInventorySlots;
        }

        public List<InventoryItemUI> GetItemsUIOnGrid()
        {
            var list = _allItemsGoList.FindAll(i => i.GetComponent<InventoryItemUI>().CurrentItemsPlace == ItemPlace.OnGrid).Select(go => go.GetComponent<InventoryItemUI>())
                .ToList();;
            
            return list;
        }
        
        public List<InventoryItemUI> GetItemsUIInStorage()
        {
            var list = _allItemsGoList.FindAll(i => i.GetComponent<InventoryItemUI>().CurrentItemsPlace == ItemPlace.InStorage).Select(go => go.GetComponent<InventoryItemUI>())
                .ToList();
            
            return list;
        }
        
        public List<InventoryItemUI> GetHoveringItemsUI() //handle hover in storage //todo need to fix (check itemUI Update section)
        {
            var list = _allItemsGoList.FindAll(i => i.GetComponent<InventoryItemUI>().CurrentItemsPlace == ItemPlace.Hovering).Select(go => go.GetComponent<InventoryItemUI>())
                .ToList();
            
            return list;
        }

        public void ExpandCurrentInventory(Vector2Int targetSize)
        {
            
            int x = targetSize.x;
            int y = targetSize.y;

            int currentX = _inventoryGridCurrent.GridWidth;
            int currentY = _inventoryGridCurrent.GridHeight;
            
            ExpandCurrentInventory(x-currentX, y-currentY);
        }
        
        public void ExpandCurrentInventory(int plusX, int plusY) //todo extract duplicate  code
        {
            var newWidth = _inventoryGridCurrent.GridWidth + plusX;
            var newHeight = _inventoryGridCurrent.GridHeight + plusY;
            
            
            //new expanded grid
            if (newWidth == _inventoryGridCurrent.GridWidth && newHeight == _inventoryGridCurrent.GridHeight)
            {
                Debug.Log("ExpandCurrentInventory the same width or height. Skipping..");
                return;
            }
            
            //new expanded grid
            if (newWidth <= _inventoryGridCurrent.GridWidth && newHeight <= _inventoryGridCurrent.GridHeight)
            {
                Debug.LogWarning("ExpandCurrentInventory has less or equal width or height");
                return;
            }

            if (newWidth > 5 || newHeight > 5) //todo to So
            {
                Debug.LogWarning("ExpandCurrentInventory has maximum grids");
                return;
            }
            
            
            
            //get items (start positions) from old grid
            var oldGrid = _inventoryGridCurrent;
            var itemsPositionsOnOldGrid = new Dictionary<InventoryItem, Vector2Int>(oldGrid.GetStartItemPositions());
            
            //create new grid
            var tempGrid = new InventoryGrid("Expanded grid", newWidth, newHeight);
            _inventoryGridCurrent = tempGrid;
            Debug.Log(tempGrid.GridName + ", width: " + tempGrid.GridWidth + ", height: " + tempGrid.GridHeight);
            
            
            //-create inventory view
            //calculate size for background and slot container
            float backgroundWidth = startInventoryDataSo.SlotsPadding * 2 + newWidth * startInventoryDataSo.SlotEdgePixelSize + (newWidth- 1)* startInventoryDataSo.SlotsSpacing; 
            float backgroundHeight = startInventoryDataSo.SlotsPadding * 2 + newHeight * startInventoryDataSo.SlotEdgePixelSize + (newHeight- 1)* startInventoryDataSo.SlotsSpacing;
            
            //configuring go's
            //-background
            backgroundRectTransform.sizeDelta = new Vector2(backgroundWidth, backgroundHeight);
            
            //-slot container
            slotsContainerRectTransform.sizeDelta = new Vector2(backgroundWidth, backgroundHeight);
            slotsGridLayoutGroup.cellSize = new Vector2(startInventoryDataSo.SlotEdgePixelSize, startInventoryDataSo.SlotEdgePixelSize);
            slotsGridLayoutGroup.padding.left = startInventoryDataSo.SlotsPadding;
            slotsGridLayoutGroup.padding.right = startInventoryDataSo.SlotsPadding;
            slotsGridLayoutGroup.padding.top = startInventoryDataSo.SlotsPadding;
            slotsGridLayoutGroup.padding.bottom = startInventoryDataSo.SlotsPadding;
            slotsGridLayoutGroup.spacing = new Vector2(startInventoryDataSo.SlotsSpacing, startInventoryDataSo.SlotsSpacing);
            
            //delete old slots
            foreach (var go in _spawnedInventorySlots)
            {
                go.SetActive(false);
                Destroy(go);
            }
            _spawnedInventorySlots.Clear();
            
            //create new slots
            for (int y = 0; y < newHeight; y++)
            {
                for (int x = 0; x < newWidth; x++)
                {
                    GameObject slotGo = Instantiate(inventorySlotPrefab, slotsContainerRectTransform);
                    slotGo.GetComponent<InventorySlotUI>().InitializeInventorySlotUI(tempGrid.GetSlot(x, y),tempGrid,startInventoryDataSo);
                    
                    _spawnedInventorySlots.Add(slotGo);
                }
            }
            
            //Debug.Log(_spawnedInventorySlots.Count);
            //Debug.Log(_inventoryGridCurrent.GridName + ", width: " + _inventoryGridCurrent.GridWidth + ", height: " + _inventoryGridCurrent.GridHeight);

            foreach (var pair in itemsPositionsOnOldGrid)
            {
                Debug.Log(pair.Key + " : " + pair.Value);
            }
            
            
            Canvas.ForceUpdateCanvases(); //!! need to update layout on canvas before calculating corners (we can use anchored position instead)
            
            //put (return) items on expanded grid
            foreach (var pair in itemsPositionsOnOldGrid)
            {
                var itemUI = FindItemUIByInventoryItem(pair.Key);
                
                Debug.Log(itemUI);
                Debug.Log(pair.Key + " : " + pair.Value);
                PlaceItemOnGridManually(itemUI,new Vector2Int(pair.Value.x,pair.Value.y));
            }
            
            
            //save
            SimpleEventManager.Instance.SaveGame();
            
        }

        private void RemoveItemGoFromAllItemsGoList(InventoryItemUI itemUI)
        {
            //Debug.Log(_allItemsGoList.Count);
            
            var targetGo = FindGoByInventoryItemUI(itemUI);
            if (targetGo != null)
            {
                _allItemsGoList.Remove(targetGo);
            }
            else
            {
                Debug.LogError($"Cant find itemGo in list by {itemUI}");
            }
            //Debug.Log(_allItemsGoList.Count);
        }

        private GameObject FindGoByInventoryItemUI(InventoryItemUI itemUI)
        {
            foreach (var itemGo in _allItemsGoList)
            {
                var targetItem = itemGo.GetComponent<InventoryItemUI>();
                if (targetItem.Equals(itemUI))
                {
                    return itemGo;
                }
            }
            return null;
        }
        
        private InventoryItemUI FindItemUIByInventoryItem(InventoryItem item)
        {
            foreach (var itemGo in _allItemsGoList)
            {
                var targetItemUI = itemGo.GetComponent<InventoryItemUI>();
                if (targetItemUI.GetInventoryItem().Equals(item))
                {
                    return targetItemUI;
                }
            }
            return null;
        }

        public void RemoveAllItemsFromStorage()
        {
            
            List<InventoryItemUI> toRemove = new List<InventoryItemUI>();
            foreach (var itemGo in _allItemsGoList)
            {
                var targetItemUI = itemGo.GetComponent<InventoryItemUI>();
                if (targetItemUI.CurrentItemsPlace == ItemPlace.InStorage)
                {
                    toRemove.Add(targetItemUI);
                }
            }
            
            if (toRemove.Count > 0)
            {
                foreach (var itemUI in toRemove)
                {
                    storageUI.RemoveCellContainsItem(itemUI);
                    RemoveItemGoFromAllItemsGoList(itemUI);
                    Destroy(itemUI.gameObject);
                }
               
            }

        }

        public void RemoveAllItemsFromInventory()
        {
            var items = GetItemsUIOnGrid();
            //Debug.Log(_allItemsGoList.Count);
            foreach (var itemUI in items)
            {
                var grid = itemUI.GridItemBelongsTo;
                grid.RemoveItem(itemUI.GetInventoryItem());
                RemoveItemGoFromAllItemsGoList(itemUI);
                Destroy(itemUI.gameObject);
            }
            //Debug.Log(_allItemsGoList.Count);
        }

        public void RemoveAllItemsFromGame()
        {
            RemoveAllItemsFromInventory();
            RemoveAllItemsFromStorage();
        }
        
    }
}