using _Scripts.Inventory.Model;
using _Scripts.InventorySystem.Model;

namespace _Scripts.StorageSystem.Model
{
    public class StorageCell
    {
        public InventoryItem Item { get; private set; }
        public bool IsEmpty => Item == null;
        

        public void PlaceItem(InventoryItem item)
        {
            Item = item;
        }

        public void Clear()
        {
            Item = null;
        }
    }
}