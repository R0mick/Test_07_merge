using _Scripts.Battle;
using _Scripts.Enums;
using UnityEngine;
using UnityEngine.TextCore.Text;

namespace _Scripts.InventorySystem.Data
{
    [CreateAssetMenu(fileName = "New ConsumableItemData", menuName = "Inventory/ConsumableItemDataSo")]
    public class ConsumableItemDataSo:ItemDataSo
    {
        [Header("Consumable Stats")]
        [SerializeField] private float healValue;
        
        public override TargetType TargetType => TargetType.Self;
        public override ItemUseAnimationType UseAnimationType => ItemUseAnimationType.Heal;
        
        
        public override void Use(GameObject target)
        {
            var targetCharacter = target.GetComponent<PlayerUnit>();
            if (targetCharacter != null)
            {
                targetCharacter.Heal(healValue);
            }
        }

        public override float GetPowerValue()
        {
            return healValue;
        }
    }
}