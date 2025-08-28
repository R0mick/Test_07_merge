using System;
using _Scripts.InventorySystem.Data;

namespace _Scripts.InventorySystem.Model
{
    /// <summary>
    /// Contains info to interact with grid and merge systems
    /// </summary>
    public class InventoryItem 
    {
        private ItemDataSo _itemDataSo;
        private string _itemType;
        private int _itemLevel;
        private string _itemName;
        private int _itemWidth;
        private int _itemHeight;
        private ItemDataSo _nextLevelSoSo;
        private bool[,] _itemShape;

        private string _itemUnicId; //todo to add generation
        
        
        public ItemDataSo ItemDataSo { get => _itemDataSo; }

        public string ItemType => _itemType;

        public int ItemLevel => _itemLevel;
        
        public string ItemName { get => _itemName; }
        public int ItemWidth { get => _itemWidth;  }
        public int ItemHeight { get => _itemHeight;  }

        public ItemDataSo NextLevelSo
        {
            get => _nextLevelSoSo;
        }

        public bool[,] ItemShape 
        { 
            get => _itemShape; 
            
        }

        // scriptable creation constructor
        public InventoryItem(ItemDataSo data) //todo add stats check. throw warning if no info
        {
            _itemDataSo = data;
            _itemType = data.ItemType;
            _itemLevel = data.ItemLevel;
            _itemName = data.ItemName;
            _itemWidth = data.Width;
            _itemHeight = data.Height;
            _itemShape = data.Shape;
            _nextLevelSoSo = data.NextLevel;
            ValidateShape();
        }

        // code creation constructor
        public InventoryItem(string type, int lvl, string name, int width, int height, bool[,] shape)
        {
            _itemType = type;
            _itemLevel = lvl;
            _itemName = name;
            _itemWidth = width;
            _itemHeight = height;
            _itemShape = shape;
            ValidateShape();
        }

        private void ValidateShape()
        {
            if (_itemShape != null && 
                (_itemShape.GetLength(0) != _itemHeight || _itemShape.GetLength(1) != _itemWidth))
            {
                throw new ArgumentException(
                    $"Shape dimensions don't match item size! " +
                    $"Item Size: {_itemWidth}x{_itemHeight}, " +
                    $"Shape dimensions: {_itemShape.GetLength(1)}x{_itemShape.GetLength(0)}");
            }
        }
        
        public void Validate()
        {
            ValidateShape();
        }

        public void Upgrade() //todo merge dont work with pure model. If need we can change links on so for creation of next item instance or some struct and put link in next level.
        {
            _itemType = _nextLevelSoSo.ItemType;
            _itemLevel = _nextLevelSoSo.ItemLevel;
            _itemName = _nextLevelSoSo.ItemName;
            _itemDataSo = _nextLevelSoSo;
            _nextLevelSoSo = _nextLevelSoSo.NextLevel;
            
        }

        
    }
}