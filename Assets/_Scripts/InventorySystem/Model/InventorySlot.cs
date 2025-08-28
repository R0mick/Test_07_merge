using System;
using _Scripts.InventorySystem.Model;

namespace _Scripts.Inventory.Model
{
    public class InventorySlot
    {
        public int SlotX { get; private set; }
        public int SlotY { get; private set; }
        public InventoryItem Item { get; private set; }
        public bool IsEmpty => Item == null;
        
        //todo add enabled/disabled and integrate check in canPlace in grid (shape mask for inventory?)

        public InventorySlot(int x, int y)
        {
            SlotX = x;
            SlotY = y;
        }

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