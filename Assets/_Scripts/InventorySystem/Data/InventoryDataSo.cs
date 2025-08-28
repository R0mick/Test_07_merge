using UnityEngine;

namespace _Scripts.InventorySystem.Data
{
    [CreateAssetMenu(fileName = "New InventoryDataSo", menuName = "Inventory/InventoryDataSo")]
    public class InventoryDataSo:ScriptableObject
    {

        [SerializeField] private Sprite slotSprite;
        [SerializeField] private Sprite backgroundSprite;
        [SerializeField] private string gridName;
        [SerializeField] private int slotsCountW;
        [SerializeField] private int slotsCountH;
        [SerializeField] private int slotEdgePixelSize;
        [SerializeField] private int slotsPadding;
        [SerializeField] private int slotsSpacing;

        public Sprite SlotSprite => slotSprite;

        public Sprite BackgroundSprite => backgroundSprite;
        
        public string GridName => gridName;

        public int SlotsCountW => slotsCountW;

        public int SlotsCountH => slotsCountH;

        public int SlotEdgePixelSize => slotEdgePixelSize;

        public int SlotsPadding => slotsPadding;

        public int SlotsSpacing => slotsSpacing;
    }
}