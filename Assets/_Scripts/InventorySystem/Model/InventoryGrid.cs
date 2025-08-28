using System.Collections.Generic;
using _Scripts.Inventory.Model;
using UnityEngine;

namespace _Scripts.InventorySystem.Model
{
    public class InventoryGrid
    {
        private readonly InventorySlot[,] _slots; //slots matrix
        private readonly Dictionary<InventoryItem, Vector2Int> _startItemPositions = new(); //items in current grid

        public string GridName { get; private set; }

        public int GridWidth => _slots.GetLength(0);
        public int GridHeight => _slots.GetLength(1);
        
        public InventoryGrid(string gridName,int width, int height)
        {
            GridName = gridName;
            _slots = new InventorySlot[width, height];
            
            // initialize slots
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    _slots[x, y] = new InventorySlot(x, y);
                }
            }
        }
        
        public InventorySlot GetSlot(int x, int y) => _slots[x, y];
        
        public InventoryItem GetItem(int x, int y) => _slots[x, y].Item;
        
        public bool ContainsItem(InventoryItem item) => _startItemPositions.ContainsKey(item);
        
        //return true and value (generic var position (Ve2) by key item)
        public bool TryGetItemPosition(InventoryItem item, out Vector2Int position) 
            => _startItemPositions.TryGetValue(item, out position);

        
        public Dictionary<InventoryItem, Vector2Int> GetStartItemPositions()
        {
            return new Dictionary<InventoryItem, Vector2Int>(_startItemPositions);
        }
        
        public bool CanPlaceItem(InventoryItem item, int startX, int startY) //startX and startY - top left slots of item
        {
            // fast check dimensions
            if (startX + item.ItemWidth > GridWidth || startY + item.ItemHeight > GridHeight)
                return false;
            
            // check using shape
            for (int y = 0; y < item.ItemHeight; y++)
            {
                for (int x = 0; x < item.ItemWidth; x++)
                {
                    if (item.ItemShape[y, x]) // in matrix Y then  X
                    {
                
                        var slot = _slots[startX + x, startY + y]; //add shift from top left
                        if (!slot.IsEmpty)
                            return false;
                    }
                }
            }
            return true;
        }

        public void PlaceItem(InventoryItem item, int startX, int startY)
        {
            for (int y = 0; y < item.ItemHeight; y++)     // strings
            {
                for (int x = 0; x < item.ItemWidth; x++) // rows
                {
                    if (item.ItemShape[y, x])  
                    {
                        _slots[startX + x, startY + y]. PlaceItem(item);
                    }
                }
            }
            _startItemPositions[item] = new Vector2Int(startX, startY); //add to items dict
        }

        public void RemoveItem(InventoryItem item)
        {
            if (_startItemPositions.TryGetValue(item, out var position)) //if found in dictionary return true and value (generic var position (Ve2) by key item)
            {
                for (int y = 0; y < item.ItemHeight; y++)
                {
                    for (int x = 0; x < item.ItemWidth; x++)
                    {
                        if (item.ItemShape[y, x])
                        {
                            int gridX = position.x + x;
                            int gridY = position.y + y;
                            _slots[gridX, gridY].Clear();
                        }
                    }
                }
                _startItemPositions.Remove(item);
            }
        }
        
    }
}