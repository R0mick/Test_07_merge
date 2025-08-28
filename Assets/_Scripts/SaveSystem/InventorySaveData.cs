using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Scripts.SaveSystem
{
    [Serializable]
    public class InventorySaveData
    {
        public Vector2Int inventorySize;
        public List<ItemSaveData> savedItems = new ();
    }
}