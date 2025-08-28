using _Scripts.Inventory.Model;
using _Scripts.InventorySystem.Data;
using _Scripts.InventorySystem.Model;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _Scripts.InventorySystem.View
{
    public class InventorySlotUI : MonoBehaviour, IPointerClickHandler //todo add stats instead of flags
    {
        [Header("Dynamic fields")]
        [SerializeField] private string slotId;

        private Image _image;
        private BoxCollider2D _collider;
        
        public InventorySlot InventorySlot { get; private set; }
        public InventoryGrid InventoryGrid { get;private set; }
        
        public string SlotId
        {
            get => slotId;
            private set => slotId = value;
        }

        public void InitializeInventorySlotUI(InventorySlot slot, InventoryGrid grid, InventoryDataSo inventoryDataSo)
        {
            _image = GetComponent<Image>();
            _collider = GetComponent<BoxCollider2D>();
            
            InventorySlot = slot;
            InventoryGrid = grid;
            _image.sprite = inventoryDataSo.SlotSprite;
            SlotId = $"id_{InventorySlot.SlotX}_{InventorySlot.SlotY}";
            name = $"Slot_{InventorySlot.SlotX}_{InventorySlot.SlotY}";
            _collider.size= new Vector2(inventoryDataSo.SlotEdgePixelSize, inventoryDataSo.SlotEdgePixelSize);
            _collider.isTrigger = true;
        }
        

        private void OnTriggerStay2D(Collider2D other) //todo need to fix/refactor color check (coroutine?) and shape draw. Check overlap in itemUI by using collider shape mask? !!how to fix bug when we put 00 10 01 item near 11 -> 3 shape item covers 1 shape nad we can't take 1 shape. Create list of coliders with edge size (32) ?
        {
            
            var itemUi = other.GetComponent<InventoryItemUI>();
            if (itemUi == null) return;  //check only Items
            

            if (itemUi.IsDragging) //Highlight
            {
                
                itemUi.AddOverlappedSlot(this);

                // get center of slot
                Vector2 slotCenter = transform.position;

                // check is item overlap slot center
                var itemCollider = other;
                if (itemCollider.OverlapPoint(slotCenter))
                {

                    itemUi.AddOverlappedCenterOfSlot(this); 

                    //Debug.Log($"request from {name}");
                    var topLeftSlot = itemUi.GetItemPositionInfo(out var isFullyInInventory, out var isHighLite);

                    //Debug.Log(isHighLite.Contains(gameObject.GetComponent<InventorySlotUI>()));

                    if (topLeftSlot != null)
                    {
                        if (isFullyInInventory)
                        {
                            //Debug.Log(topLeftSlot.SlotX + ", " + topLeftSlot.SlotY);
                            //Debug.Log(InventoryGrid.CanPlaceItem(itemUi.GetInventoryItem(), topLeftSlot.SlotX,
                            //    topLeftSlot.SlotY));


                            //compare dimensions of item and grid using topLeftSlot start point. Then check if other item blocks new item by using shape. 
                            var canPlaceOnGrid = InventoryGrid.CanPlaceItem(itemUi.GetInventoryItem(),
                                topLeftSlot.InventorySlot.SlotX,
                                topLeftSlot.InventorySlot.SlotY);

                            if (canPlaceOnGrid)
                            {
                                //Debug.Log("canplace item");
                                //itemUi.CanPlaceToSlot = true;
                                itemUi.TargetSlotGo = topLeftSlot.gameObject;

                                if (isHighLite.Contains(this) && !itemUi.GetMergeCanBeActivated())
                                {
                                    SetColor(Color.green);
                                }
                                else
                                {
                                    SetColor(Color.white);
                                }
                            }
                            else
                            {
                                if(itemUi.GetMergeCanBeActivated()){}
                                //itemUi.CanPlaceToSlot = false;
                                itemUi.TargetSlotGo = null;
                                
                                if (isHighLite.Contains(this) && !itemUi.GetMergeCanBeActivated())
                                {
                                    itemUi.PreviousSlotGo = itemUi.PreviousSlotGoBackup;// handle case: item on grid -> drag item out of grid -> drag item return to grid and hove on another type item (red slots) -> drop. Must return to previous slot in grid (not into storage)
                                    SetColor(Color.red);
                                }
                                else
                                {
                                    SetColor(Color.white);
                                }

                            }
                        }
                        else //not full in inv //todo need to handle false cell in shape if item not fully in inventory
                        {
                            //itemUi.CanPlaceToSlot = false;
                            itemUi.TargetSlotGo = null;
                            itemUi.PreviousSlotGo = itemUi.PreviousSlotGoBackup;
                            SetColor(Color.white);
                        }


                    }
                    //current top left slot (can we check shape here ?)
                }
                else
                {
                    // item not overlapping slot center (Warning! don't put any flags here)
                    SetColor(Color.white);
                    itemUi.RemoveOverlappedCenterOfSlot(this);
                }
            }
            else //place
            {
                {
                    //Debug.Log("drop (in slot)");
                    SetColor(Color.white);
                    var topLeftSlot =
                        itemUi.GetItemPositionInfo(out bool isFullyInInventory, out var ishighLite);

                    var wqe = ishighLite;

                    if (topLeftSlot != null && isFullyInInventory)
                    {
                        itemUi.PlaceItemOnGrid(InventoryGrid, topLeftSlot,false);
                    }
                }
            }
        }


        private void SetColor(Color color)
        {
            _image.color = color;
        }

        public void ResetColor()
        {
            SetColor(Color.white);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            var itemUi = other.GetComponent<InventoryItemUI>();
            if (itemUi != null)
            {
                itemUi.RemoveOverlappedSlot(this);
                itemUi.RemoveOverlappedCenterOfSlot(this); //fix bug with removing overlapped slot when exit slot center
                _image.color = Color.white;
            }
        }


        //test
        public void OnPointerClick(PointerEventData eventData)
        {
            Debug.Log($"Slot position in grid (model) x {InventorySlot.SlotX} y {InventorySlot.SlotY}");
            Debug.Log($"Slot isEmpty = {InventorySlot.IsEmpty}");
            Debug.Log($"Item occupies slot = {(InventorySlot.Item == null ? "NULL" : "NOT NULL")}");
            Debug.Log($"Grid = {InventoryGrid}");
            Debug.Log($"get slot info from grid = {InventoryGrid.GetSlot(InventorySlot.SlotX,InventorySlot.SlotY)}");
        }
        
    }
}