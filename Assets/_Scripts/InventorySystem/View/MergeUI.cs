using System;
using System.Collections.Generic;
using System.Linq;
using _Scripts.InventorySystem.Model;
using UnityEngine;
using UnityEngine.UI;

namespace _Scripts.InventorySystem.View
{
    public class
        MergeUI : MonoBehaviour //todo separate merge logic in system/manager (canmerge/merge). detect logic stays here
    {
        private InventoryItemUI _inventoryItemUI;
        //private InventoryItem _inventoryItem;
        private Image _image;

        public Color OriginalColor { get; set; } //todo to change on unic sprites

        private InventoryItemUI _mergeTarget;

        private bool _hasMerged;

        [SerializeField]private bool mergeChecker;

        private Collider2D _itemCollider2D;
        private void Awake()
        {
            _itemCollider2D = GetComponent<Collider2D>();
        }

        private void OnEnable()
        {
            SimpleEventManager.Instance.OnItemIsOnPosition += OnItemIsOnPosition;
            SimpleEventManager.Instance.OnItemDropped += TryMergeOnDrop;
        }
        
        private void OnDisable()
        {
            SimpleEventManager.Instance.OnItemIsOnPosition += OnItemIsOnPosition;
            SimpleEventManager.Instance.OnItemDropped -= TryMergeOnDrop;
        }
        
        
        private float CalculateOverlapArea(Collider2D colliderA, Collider2D colliderB)
        {
            // Получаем границы обоих коллайдеров
            Bounds boundsA = colliderA.bounds;
            Bounds boundsB = colliderB.bounds;
    
            // Вычисляем пересечение bounds
            if (boundsA.Intersects(boundsB))
            {
                // Находим минимальные и максимальные координаты пересечения
                float minX = Mathf.Max(boundsA.min.x, boundsB.min.x);
                float maxX = Mathf.Min(boundsA.max.x, boundsB.max.x);
                float minY = Mathf.Max(boundsA.min.y, boundsB.min.y);
                float maxY = Mathf.Min(boundsA.max.y, boundsB.max.y);
        
                // Вычисляем площадь пересечения
                float width = Mathf.Max(0, maxX - minX);
                float height = Mathf.Max(0, maxY - minY);
        
                float overlapAreaInUnits =  width * height;
                
                float maxPossibleArea = boundsA.size.x * boundsA.size.y;
        
                float overlapAreaInPercent =   overlapAreaInUnits / maxPossibleArea * 100;
                
                return overlapAreaInPercent;
            }
    
            return 0f;
        }
        
        private readonly Dictionary<InventoryItemUI, float> _overlappedTargets = new();
        private readonly Dictionary<InventoryItemUI, float> _mergeTargets = new();

        private void
            OnTriggerStay2D(
                Collider2D other) // todo stops when item stop moving. Also works in  To change on Physics2D overlap/raycast (in update) !!we can check overlaps here, but filter etc in update). Check variants with colider or without (object size?). this system can be used for inv. slots + not ful elements highlight in inventory
        {
            //Debug.Log(gameObject.GetHashCode());

            var otherItemUi = other.GetComponent<InventoryItemUI>();
            if (otherItemUi != null && otherItemUi != _inventoryItemUI)
            {
                if (_inventoryItemUI.IsDragging)
                {
                    mergeChecker = true;
                    Debug.Log(gameObject.GetHashCode());


                    //add new or update
                    _overlappedTargets[otherItemUi] = CalculateOverlapArea(_itemCollider2D, other);

                    Debug.Log(_overlappedTargets.Count.ToString());

                    foreach (var oTarget in _overlappedTargets)
                    {
                        Debug.Log("area for " + oTarget.Key + ", " + oTarget.Value);

                        if (CanMerge(oTarget.Key) && oTarget.Value > 15)
                        {
                            //pair.Key.GetComponent<MergeUI>().SetMergeVisual();
                            _mergeTargets[oTarget.Key] = oTarget.Value;

                            Debug.Log("merge targets in loop" + _mergeTargets.Count());

                            _mergeTarget = _mergeTargets.OrderByDescending(t => t.Value).FirstOrDefault().Key;

                            foreach (var mTarget in _mergeTargets)
                            {
                                if (mTarget.Key == _mergeTarget)
                                {
                                    _mergeTarget.GetComponent<MergeUI>().SetMergeVisual();
                                    SimpleEventManager.Instance.SetMergeCanBeActivated(_inventoryItemUI, true);
                                }
                                else
                                {
                                    mTarget.Key.GetComponent<MergeUI>().ResetVisual();
                                }
                            }
                        }
                    }
                }
            }
        }



        private void OnTriggerExit2D(Collider2D other)
        {
            var otherItemUi = other.GetComponent<InventoryItemUI>();
            if (otherItemUi != null && otherItemUi != _inventoryItemUI)
            {
                if (_inventoryItemUI.IsDragging)
                {
                    _overlappedTargets[otherItemUi] = 0;
                    _mergeTargets.Remove(otherItemUi);
                    if (_mergeTarget != null)
                    {
                        _mergeTarget.GetComponent<MergeUI>().ResetVisual();
                        _mergeTarget = null;
                        SimpleEventManager.Instance.SetMergeCanBeActivated(_inventoryItemUI, false);
                    }
                    
                    Debug.Log("merge targets on exit "+ _mergeTargets.Count());
                    Debug.Log($"Перекрытие с {other.name}: {_overlappedTargets[otherItemUi]} units²");
                }
            }
        }


        private void TryMergeOnDrop(InventoryItemUI inventoryItemUI)
        {
            if (!mergeChecker) return;
            Debug.Log($"no drag section invoked for {gameObject.GetHashCode()}");
            if (_mergeTarget != null)
            {
                if (!_hasMerged)
                {
                    Debug.Log(gameObject.GetHashCode());
                    //Debug.Log($"merge {_mergeTarget.gameObject.GetHashCode()}");
                    _hasMerged = true;
                    Merge(_mergeTarget);
                }
            }

        }



        public void Initialize(InventoryItemUI inventoryItemUI, Image image)
        {
            _inventoryItemUI = inventoryItemUI;
            //_inventoryItem = inventoryItem;
            _image = image;
            
        }

        private bool CanMerge(InventoryItemUI otherInventoryItemUi)
        {
            var otherInventoryItem = otherInventoryItemUi.GetInventoryItem();

            Debug.Log("other item type: "+ otherInventoryItem.ItemType);
            Debug.Log("this item type: "+ _inventoryItemUI.GetInventoryItem().ItemType);
            
            
            if (otherInventoryItem.ItemType.Equals(_inventoryItemUI.GetInventoryItem().ItemType) && otherInventoryItem.ItemLevel.Equals(_inventoryItemUI.GetInventoryItem().ItemLevel))
            {
                if (otherInventoryItem.NextLevelSo != null)
                {
                    return true;
                }
            }

            return false;
        }

        private void Merge(InventoryItemUI otherInventoryItemUi)
        {
            Debug.Log("Merge called");

            var otherInventoryItem = otherInventoryItemUi.GetInventoryItem();
            
            otherInventoryItemUi.GetComponent<MergeUI>().ResetVisual();

            otherInventoryItem.Upgrade(); //upgrade name/id/nextLevelSo

            otherInventoryItemUi.UpdateViewAfterMerge();
            
            SimpleEventManager.Instance.ItemMerged(_inventoryItemUI);

            Destroy(gameObject);

            SimpleEventManager.Instance.SaveGame();
        }

        private void OnItemIsOnPosition(InventoryItemUI itemUi)
        {
            if (itemUi.Equals(_inventoryItemUI))
            {
                mergeChecker = false;
            }

            _overlappedTargets.Clear();
        }
        
        public void SetMergeVisual()
        {
            _image.color = Color.green;
        }
        
        public void ResetVisual()
        {
            _image.color = OriginalColor;
        }
    }
}