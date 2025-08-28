using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Scripts.Battle
{
    public class PlayerUnit : MonoBehaviour
    {
        [SerializeField] private string playerName;
        [SerializeField] private float maxHealth;
        [SerializeField] private float currentHealth;
        [SerializeField] private Image healthBar;
        [SerializeField] private TMP_Text healthText;

        public string PlayerName
        {
            get => playerName;
            set => playerName = value;
        }

        private void Start()
        {
            healthBar.fillAmount = currentHealth / maxHealth;
            healthText.text = currentHealth.ToString();
        }

        
        public void Heal(float healAmount)
        {
            currentHealth = Mathf.Clamp(currentHealth + healAmount, 0, maxHealth);
            healthBar.fillAmount = currentHealth / maxHealth;
            healthText.text = currentHealth.ToString();
            
            SimpleEventManager.Instance.UnitHeals(this);
        }
    }
}