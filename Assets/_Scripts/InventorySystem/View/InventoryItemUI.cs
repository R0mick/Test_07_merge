using System.Collections.Generic;
using System.Linq;
using _Scripts.Enums;
using _Scripts.InventorySystem.Data;
using _Scripts.InventorySystem.Model;
using _Scripts.StorageSystem.View;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _Scripts.InventorySystem.View
{
    public class InventoryItemUI : MonoBehaviour, IDragHandler, IEndDragHandler, IPointerClickHandler, IBeginDragHandler
    {
        
        //technical
        private InventoryItem _inventoryItem;
        private readonly float _mouseChasingSpeed = 50f; //20
        private readonly float _returnOnPositionSpeed = 20f; //20
        private RectTransform _rectTransform;
        private Vector2 _targetMousePosition;
        private Coroutine _returnCoroutine;
        private GameObject _itemsContainer;
        //private GameObject _itemInventoryBuffer;

        [Header("Dynamic fields")] 
        [SerializeField] private bool isDragging;

        [SerializeField] private ItemPlace currentItemsPlace; //todo storage by default now (can add some buffer if we create item)
        /*[SerializeField] private bool isItemOnGrid;
        [SerializeField] private bool isItemInStorage;*/
        [SerializeField] private bool isOnPosition;

        //[SerializeField] private bool canPlaceToSlot;
        [SerializeField] private GameObject targetSlotGo;
        [SerializeField] private GameObject previousSlotGo; //current top left position slot 
        [SerializeField] private GameObject previousSlotGoBackup;

        //[SerializeField] private bool canPlaceToStorageCell;
        [SerializeField] private GameObject targetStorageGo;
        [SerializeField] private GameObject previousStorageCellGo;
        

        public InventoryItem GetInventoryItem() => _inventoryItem;

        public bool IsDragging
        {
            get => isDragging;
            set => isDragging = value;
        }

        public ItemPlace CurrentItemsPlace
        {
            get => currentItemsPlace;
            set => currentItemsPlace = value;
        }

        /*public bool IsItemOnGrid
        {
            get => isItemOnGrid;
            set => isItemOnGrid = value;
        }*/

        /*public bool IsItemInStorage
        {
            get => isItemInStorage;
            set => isItemInStorage = value;
        }*/

        public bool IsOnPosition
        {
            get => isOnPosition;
            set => isOnPosition = value;
        }

        public GameObject TargetSlotGo
        {
            get => targetSlotGo;
            set => targetSlotGo = value;
        }

        public GameObject PreviousSlotGo
        {
            get => previousSlotGo;
            set => previousSlotGo = value;
        }

        public GameObject PreviousSlotGoBackup
        {
            get => previousSlotGoBackup;
            set => previousSlotGoBackup = value;
        }

        public GameObject TargetStorageGo
        {
            get => targetStorageGo;
            set => targetStorageGo = value;
        }

        public GameObject PreviousStorageCellGo
        {
            get => previousStorageCellGo;
            set => previousStorageCellGo = value;
        }


        public InventoryGrid GridItemBelongsTo { get; set; }

        public StorageUI ActualStorageUI { get; set; }

        private readonly List<InventorySlotUI> _currentOverlappedCenterOfSlots = new();

        public bool IsOverlappingStorageCell { get; set; }
        
        private readonly List<InventorySlotUI> _overlappedSlots = new(); //check is item is located within the inventory boundaries

        private bool _mergeCanBeActivated;

        public void InitializeInventoryItemUI(InventoryItem item, InventoryDataSo inventoryDataSo,
            GameObject itemContainer)
        {
            //set name and sprite
            _inventoryItem = item;
            gameObject.name = item.ItemType+"_"+item.ItemLevel;
            GetComponent<Image>().sprite = item.ItemDataSo.Sprite;

            //configure rt size
            Vector2 size = new Vector2(
                item.ItemDataSo.Width * inventoryDataSo.SlotEdgePixelSize +
                (item.ItemDataSo.Width - 1) * inventoryDataSo.SlotsSpacing,
                item.ItemDataSo.Height * inventoryDataSo.SlotEdgePixelSize +
                (item.ItemDataSo.Height - 1) * inventoryDataSo.SlotsSpacing);
            _rectTransform.sizeDelta = size;

            //configure collider
            var col = GetComponent<BoxCollider2D>();
            col.size = size;
            col.isTrigger = true;

            //configure rb
            var rb = gameObject.GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = true;

            //set containers
            _itemsContainer = itemContainer;
            //_itemInventoryBuffer = itemBuffer;

            //add and init merge component
            var mergeUI = gameObject.AddComponent<MergeUI>();
            mergeUI.Initialize(this, gameObject.GetComponent<Image>());
            mergeUI.OriginalColor = GetComponent<Image>().color;
        }

        public void UpdateViewAfterMerge()
        {
            gameObject.name = _inventoryItem.ItemType+"_"+_inventoryItem.ItemLevel;;
            gameObject.GetComponent<Image>().sprite = _inventoryItem.ItemDataSo.Sprite;
            Debug.Log($"UpdateViewAfterMerge {gameObject.GetInstanceID()}");
            
            //todo to change on unic icon
            Image image = GetComponent<Image>();
            if (_inventoryItem.ItemLevel == 2)
            {
                image.color = Color.cyan;
                GetComponent<MergeUI>().OriginalColor =  Color.cyan;
            }

            if (_inventoryItem.ItemLevel == 3)
            {
                image.color = Color.magenta;
                GetComponent<MergeUI>().OriginalColor =  Color.magenta;
            }

        }


        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _targetMousePosition = _rectTransform.anchoredPosition;
        }

        private void OnEnable()
        {
            SimpleEventManager.Instance.OnSetMergeCanBeActivated += SetMergeCanBeActivated;
        }
        
        private void OnDisable()
        {
            SimpleEventManager.Instance.OnSetMergeCanBeActivated -= SetMergeCanBeActivated;
        }

        private void SetMergeCanBeActivated(InventoryItemUI inventoryItemUI, bool isActive)
        {
            if (inventoryItemUI.Equals(this))
            {
                _mergeCanBeActivated = isActive;
                Debug.Log("set merge be activated in item");
            }
        }

        public bool GetMergeCanBeActivated()
        {
            return _mergeCanBeActivated;
        }

        private void Update()
        {

            if (IsDragging)
            {
                MovingTowardsMouse();

                if (!_currentOverlappedCenterOfSlots.Any())
                {
                    TargetSlotGo = null;
                    targetStorageGo = ActualStorageUI.gameObject;
                }

                if (!_overlappedSlots.Any())
                {
                    previousSlotGo = null;
                }
            }
            else
            {
                if (isOnPosition) return;
                if(_mergeCanBeActivated) return;
                
                //Debug.Log("return");
                
                if (TargetSlotGo != null)  
                {
                    MoveToGo(TargetSlotGo);

                }
                else if (PreviousSlotGo != null)
                {
                    MoveToGo(PreviousSlotGo);
                    PlaceItemOnGrid(GridItemBelongsTo, PreviousSlotGo.GetComponent<InventorySlotUI>(),false); 

                }
                else if (PreviousStorageCellGo != null)
                {
                    MoveToGo(PreviousStorageCellGo);
                }
                else if (TargetStorageGo != null)
                {
                    MoveToGo(TargetStorageGo);
                    ActualStorageUI.PlaceItemInStorage(gameObject, false); //todo need to handle move/place ongrid/instorage. need to place -> then move -> on position (blocks move)?
                }

            }
            
        }
        

        private void MovingTowardsMouse()
        {
            //move object center towards mouse
            _rectTransform.position = Vector2.Lerp(
                _rectTransform.position,
                _targetMousePosition,
                _mouseChasingSpeed * Time.deltaTime
            );
        }

        float _movingDistance;

        private void MoveToGo(GameObject targetGo)
        {


            if (targetGo.GetComponent<InventorySlotUI>())
            {
                //Debug.Log("moving to slot");
                Vector2 targetCorner = GetWorldTopLeft(targetGo.GetComponent<RectTransform>());
                Vector2 myCorner = GetWorldTopLeft(_rectTransform);

                Vector2 offset = targetCorner - myCorner;
                Vector2 targetPosition = (Vector2)_rectTransform.position + offset;

                _movingDistance = Vector2.Distance(myCorner, targetCorner);

                _rectTransform.position = Vector2.Lerp(_rectTransform.position, targetPosition,
                    _returnOnPositionSpeed * Time.deltaTime);
            }
            else
            {
                _movingDistance = Vector2.Distance(targetGo.transform.position, gameObject.transform.position);
                _rectTransform.position = Vector2.Lerp(_rectTransform.position, targetGo.transform.position,
                    _returnOnPositionSpeed * Time.deltaTime);
            }

            if (_movingDistance < 0.5f)
            {
                Debug.Log("moving on position");
                isOnPosition = true;

                Debug.Log("On position");
                SimpleEventManager.Instance.ItemIsOnPosition(this);
            }
        }

        Vector2 GetWorldTopLeft(RectTransform rt)
        {
            Vector3[] corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            return corners[1];
        }


        public void OnBeginDrag(PointerEventData eventData)
        {

            transform.SetParent(ActualStorageUI.GlobalBufferGo.transform);


            //_currentOverlappedCenterOfSlots.Clear(); 
            if (CurrentItemsPlace == ItemPlace.OnGrid)
            {
                GridItemBelongsTo.RemoveItem(_inventoryItem); //needed cause we place item in this grid position if drop.
                CurrentItemsPlace = ItemPlace.Hovering;
            }

            if (CurrentItemsPlace == ItemPlace.InStorage)
            {
                CurrentItemsPlace = ItemPlace.Hovering;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            IsDragging = true;
            isOnPosition = false;
            _targetMousePosition = eventData.position;
            SimpleEventManager.Instance.ItemDragging(this);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            IsDragging = false;
            SimpleEventManager.Instance.ItemDropped(this);
            Debug.Log("end drag");

        }


        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsDragging)
            {
                SimpleEventManager.Instance.ItemClicked(_inventoryItem.ItemDataSo);
            }
        }



        public void AddOverlappedCenterOfSlot(InventorySlotUI slot)
        {
            if (!_currentOverlappedCenterOfSlots.Contains(slot))
            {
                _currentOverlappedCenterOfSlots.Add(slot);
            }
        }

        public void RemoveOverlappedCenterOfSlot(InventorySlotUI slot)
        {
            if (_currentOverlappedCenterOfSlots.Contains(slot))
            {
                _currentOverlappedCenterOfSlots.Remove(slot);
            }
        }
        
        public void AddOverlappedSlot(InventorySlotUI slot)
        {
            if (!_overlappedSlots.Contains(slot))
            {
                _overlappedSlots.Add(slot);
            }
        }

        public void RemoveOverlappedSlot(InventorySlotUI slot)
        {
            if (_overlappedSlots.Contains(slot))
            {
                _overlappedSlots.Remove(slot);
            }
        }

        public InventorySlotUI GetItemPositionInfo(out bool isFullyInInventory,
            out List<InventorySlotUI> highlightList)
        {

            isFullyInInventory = false;
            highlightList = new();

            if (_currentOverlappedCenterOfSlots.Count == 0)
            {
                return null;
            }

            //get top left slot from sorted slots list
            var topLeftSloInOverlapped = _currentOverlappedCenterOfSlots
                .OrderBy(slot => slot.InventorySlot.SlotY)
                .ThenBy(slot => slot.InventorySlot.SlotX)
                .First();

            //Debug.Log(topLeftSlot.InventorySlot.SlotX + " " + topLeftSlot.InventorySlot.SlotY);


            //count true elements in shape and add to true elements list
            List<Vector2Int> trueElementsPositionsList = GetTrueElementsPositions(_inventoryItem);
            int trueElementsInShapeCount = trueElementsPositionsList.Count;



            //count shifted elements contains in sorted list
            Vector2Int shapeShift = new Vector2Int(topLeftSloInOverlapped.InventorySlot.SlotX,
                topLeftSloInOverlapped.InventorySlot.SlotY);
            int matchedElementsCount = 0;
            //var shiftedTrueElementsPositionsList = new List<Vector2Int>();

            foreach (var elementPosition in trueElementsPositionsList)
            {
                var shiftedElement =
                    new Vector2Int(elementPosition.x + shapeShift.x, elementPosition.y + shapeShift.y);

                //find slot in list using item shape coordinates + shift (topLeftSlot)
                var targetSlot = _currentOverlappedCenterOfSlots.FirstOrDefault(slot =>
                    slot.InventorySlot.SlotX == shiftedElement.x &&
                    slot.InventorySlot.SlotY == shiftedElement.y);

                if (targetSlot != null)
                {
                    matchedElementsCount++;
                    highlightList.Add(targetSlot);
                }
            }



            //Debug.Log(matchedElementsCount);

            //Debug.Log("higlite count: "+ highlightList.Count);
            var tempList = new List<InventorySlotUI>();
            tempList.AddRange(highlightList);

            foreach (var slot in tempList)
            {
                //Debug.Log(slot.InventorySlot.SlotX + " " + slot.InventorySlot.SlotY);
            }

            isFullyInInventory = trueElementsInShapeCount == matchedElementsCount;
            //Debug.Log(isFullyInInventory);

            return topLeftSloInOverlapped;

        }

        private List<Vector2Int> GetTrueElementsPositions(InventoryItem item)
        {
            var positions = new List<Vector2Int>();

            for (int y = 0; y < item.ItemHeight; y++)
            {
                for (int x = 0; x < item.ItemWidth; x++)
                {
                    if (item.ItemShape[y, x])
                    {
                        positions.Add(new Vector2Int(x, y));
                    }
                }
            }

            return positions;
        }

        /// <summary>
        /// Place InventoryItem model from itemUI on grid model.  
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="topLeftSlot"></param>
        /// <param name="isPlaceManually"></param>
        public void PlaceItemOnGrid(InventoryGrid grid, InventorySlotUI topLeftSlot, bool isPlaceManually) //todo add place without animation
        {
            if (!grid.CanPlaceItem(_inventoryItem, topLeftSlot.InventorySlot.SlotX, topLeftSlot.InventorySlot.SlotY))
            {
                return;
            }
            
            if (isPlaceManually) //teleport on position ( todo (we can use anchored position (need to configure item and slot for this))
            {
                //take
                if (CurrentItemsPlace== ItemPlace.OnGrid)
                {
                    GridItemBelongsTo.RemoveItem(_inventoryItem);
                    //CurrentItemsPlace = ItemPlace.OnGrid;
                }

                /*if (CurrentItemsPlace == ItemPlace.InStorage) //if it will be need to update storage values
                {
                    CurrentItemsPlace = ItemPlace.InStorage;
                }*/
                
                
                //move
                Vector2 targetCorner = GetWorldTopLeft(topLeftSlot.GetComponent<RectTransform>());
                Vector2 myCorner = GetWorldTopLeft(_rectTransform);
                Vector2 offset = targetCorner - myCorner;
                _rectTransform.position += (Vector3)offset;
                
                Debug.Log(targetCorner);
                Debug.Log(myCorner);
                Debug.Log(offset);
                Debug.Log(_rectTransform.position);
                
                
                //drop
                SimpleEventManager.Instance.ItemDropped(this);
                isOnPosition = true;
                SimpleEventManager.Instance.ItemIsOnPosition(this);
                
                
            }
            

            Debug.Log("item placed on grid (new place)");
            previousStorageCellGo = null;
            targetStorageGo = null;
            previousSlotGo = topLeftSlot.gameObject;
            previousSlotGoBackup = previousSlotGo;
            
            grid.PlaceItem(_inventoryItem, topLeftSlot.InventorySlot.SlotX, topLeftSlot.InventorySlot.SlotY);
            CurrentItemsPlace = ItemPlace.OnGrid;
            GridItemBelongsTo = grid;

            transform.SetParent(_itemsContainer.transform);

            //CanPlaceToSlot = false; //clean flag after placing item
            CleanOverlappedSlots();
            //Debug.Log(_currentOverlappedCenterOfSlots.Count);
            SimpleEventManager.Instance.ItemPlacedOnGridManually(this);
            
            //save
            SimpleEventManager.Instance.SaveGame();

            
        }
        
        private void CleanOverlappedSlots()
        {
            foreach (var slot in _currentOverlappedCenterOfSlots)
            {
                slot.ResetColor();
            }

            _currentOverlappedCenterOfSlots.Clear();
        }
    }
}