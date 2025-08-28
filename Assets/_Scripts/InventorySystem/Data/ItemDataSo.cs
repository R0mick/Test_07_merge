using System.Collections.Generic;
using _Scripts.Enums;
using UnityEngine;
using UnityEngine.Serialization;

namespace _Scripts.InventorySystem.Data
{
    
    
    public abstract class ItemDataSo: ScriptableObject
    {
        
        [Header("Stats")]
        [SerializeField] private string itemType;
        [SerializeField] private int itemLevel;
        [SerializeField] private string itemName;
        [SerializeField] private float cooldown;
        [SerializeField] private bool isClickable;
        
        
        [Header("Tech")]
        [SerializeField] private int width;
        [SerializeField] private int height;
        [SerializeField] private Sprite sprite;
        
        
        [Header("Next level")]
        [SerializeField] private ItemDataSo nextLevel;
        
        [SerializeField, HideInInspector] private List<bool> shapeData = new List<bool>();

        public abstract TargetType TargetType { get; }
        public abstract ItemUseAnimationType UseAnimationType { get; }

        public string ItemType => itemType;

        public int ItemLevel => itemLevel;
        
        public string ItemName => itemName;

        public float Cooldown
        {
            get => cooldown;
            set => cooldown = value;
        }

        public bool IsClickable
        {
            get => isClickable;
            set => isClickable = value;
        }


        public int Width => width;

        public int Height => height;

        public Sprite Sprite => sprite;

        public ItemDataSo NextLevel => nextLevel;

        
        public List<bool> ShapeData => shapeData;

        public bool[,] Shape
        {
            get
            {
                var array = new bool[Height, Width];
                for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    array[y, x] = shapeData[y * Width + x];
                return array;
            }
        }

        public abstract void Use(GameObject target);
        public abstract float GetPowerValue();
        
    }
}