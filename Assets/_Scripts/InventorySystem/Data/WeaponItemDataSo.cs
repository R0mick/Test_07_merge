using _Scripts.Battle;
using _Scripts.Enums;
using UnityEngine;

namespace _Scripts.InventorySystem.Data
{
    [CreateAssetMenu(fileName = "New WeaponData", menuName = "Inventory/WeaponItemDataSo")]
    public class WeaponItemDataSo:ItemDataSo
    {
        [Header("Weapon Stats")]
        [SerializeField] private float damage;

        public override TargetType TargetType => TargetType.Enemy;
        public override ItemUseAnimationType UseAnimationType => ItemUseAnimationType.Shoot;
        
        
        public float Damage => damage;
        
        public override void Use(GameObject target)
        {
            var targetCharacter = target.GetComponent<EnemyUnit>();
            if (targetCharacter != null)
            {
                targetCharacter.TakeDamage(damage);
            }
        }

        public override float GetPowerValue()
        {
            return damage;
        }
    }
}