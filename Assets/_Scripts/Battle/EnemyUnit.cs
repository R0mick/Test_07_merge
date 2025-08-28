using System;
using UnityEngine;

namespace _Scripts.Battle
{
    public class EnemyUnit : MonoBehaviour
    {
        [SerializeField] private string enemyName;
        [SerializeField] private float maxHealth;
        [SerializeField] private float currentHealth;

        public string EnemyName
        {
            get => enemyName;
            set => enemyName = value;
        }

 

        public void TakeDamage(float damage)
        {
            currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
            SimpleEventManager.Instance.UnitTakeDamage(this);
        }
        
    }
}