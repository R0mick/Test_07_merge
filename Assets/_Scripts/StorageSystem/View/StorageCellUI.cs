using _Scripts.Enums;
using _Scripts.InventorySystem.View;
using _Scripts.StorageSystem.Model;
using UnityEngine;

namespace _Scripts.StorageSystem.View
{
    public class StorageCellUI : MonoBehaviour
    {
        private Transform _transform;
        private BoxCollider2D _collider;
        private StorageCell _storageCell;
        private Storage _storage;

        public StorageCell StorageCell
        {
            get => _storageCell;
            set => _storageCell = value;
        }

        private void Awake()
        {
            _transform = transform;
            _collider  = _transform.GetComponent<BoxCollider2D>();
        }

        private void OnTriggerStay2D(Collider2D other)
        {

            var itemUi = other.GetComponent<InventoryItemUI>();
            if (itemUi == null) return;

            if (itemUi.IsDragging)
            {
                itemUi.IsOverlappingStorageCell = true;
            }

            if (itemUi.CurrentItemsPlace != ItemPlace.InStorage)
            {
                if (itemUi.IsOnPosition)
                {
                    itemUi.CurrentItemsPlace = ItemPlace.InStorage;
                    other.transform.SetParent(gameObject.transform);
                }
            }
            

        }
        
        private void OnTriggerExit2D(Collider2D other)
        {
            

            var itemUi = other.GetComponent<InventoryItemUI>();
            if (itemUi == null) return;

            if (itemUi.IsDragging)
            {
                itemUi.IsOverlappingStorageCell = false;
            }

        }

        public void Initialize(Storage storage)
        {
            _storage = storage;
        }
        
        /*public Transform GetTransform()
        {
            return _transform;
        }*/

        public void CreateCellAndAssign()
        {
            if (_storageCell != null)
            {
                Debug.LogWarning("StorageCell already assigned");   
            }
            else
            {
                //Debug.Log(_storage);
                _storage.AddStorageCell(out _storageCell); //cool
            }
        }
        
    }
}