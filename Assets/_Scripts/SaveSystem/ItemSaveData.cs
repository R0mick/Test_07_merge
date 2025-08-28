using System;
using _Scripts.Enums;
using UnityEngine;
using UnityEngine.Serialization;

namespace _Scripts.SaveSystem
{
    /// <summary>
    /// DTO (Data Transfer Object)
    /// </summary>
    [Serializable]
    public struct ItemSaveData 
    {
        public string itemType;
        public int itemLvl;
        public ItemPlace itemPlace;
        public Vector2Int topLeftPositionOnGrid; //use unity ve2 !! (-1,-1) if in storage
        //public int slotId; //todo add storage slot id?  (-1) if on grid


        public ItemSaveData(string itemType, int itemLvl,ItemPlace itemPlace, Vector2Int topLeftPositionOnGrid)
        {
            this.itemType = itemType;
            this.itemLvl = itemLvl;
            this.itemPlace = itemPlace;
            this.topLeftPositionOnGrid = topLeftPositionOnGrid;
        }
    }
}