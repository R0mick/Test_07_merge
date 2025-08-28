

using System.Collections.Generic;
using _Scripts.Inventory.Model;
using _Scripts.InventorySystem.Model;

namespace _Scripts.StorageSystem.Model
{
    public class Storage
    {
        private readonly List<StorageCell> _storageCellList = new ();


        public void AddStorageCell(out StorageCell lootStorageCell)
        {
            lootStorageCell = new StorageCell();
            _storageCellList.Add(lootStorageCell);
        }

        public void RemoveStorageCell(StorageCell lootStorageCell)
        {
            _storageCellList.Remove(lootStorageCell);
        }

        public List<StorageCell> GetStorageCellsList()
        {
            return _storageCellList;
        }

        public void RemoveItemFromStorageCell(InventoryItem item)
        {
            var cell = _storageCellList.Find(x => x.Item == item);
            cell.Clear();
        }
    }
}