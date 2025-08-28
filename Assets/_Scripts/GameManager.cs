using _Scripts.StorageSystem.View;
using UnityEngine;

namespace _Scripts
{
    public class GameManager : MonoBehaviour
    {
        [Header("Managers links")] [SerializeField]
        private InventoryManager inventoryManager;

        [SerializeField] private StorageUI storageUI;

        [Header("Game data")] [SerializeField] private int itemsInStartRoll;
        [SerializeField] private int round;
        [SerializeField] private int maxReRollsForRound;
        [SerializeField] private int currentReRollsDoneInRound;
        [SerializeField] private int itemsInRoll;


        public int Round
        {
            get => round;
            set => round = value;
        }

        public int MaxReRollsForRound
        {
            get => maxReRollsForRound;
            set => maxReRollsForRound = value;
        }

        public int CurrentReRollsDoneInRound
        {
            get => currentReRollsDoneInRound;
            set => currentReRollsDoneInRound = value;
        }

        public int ItemsInRoll
        {
            get => itemsInRoll;
            set => itemsInRoll = value;
        }

        private void OnEnable()
        {
            SimpleEventManager.Instance.OnToBattleClicked += ToBattle;
        }

        private void OnDisable()
        {
            SimpleEventManager.Instance.OnToBattleClicked -= ToBattle;
        }

        private void Start()
        {
            //check load if exist -> load game condition, else -> start new

            inventoryManager.CreateStartInventory();
            if (SimpleEventManager.Instance.SaveExistRequest())
            {
                SimpleEventManager.Instance.LoadGame();
            }
            else
            {
                CreateStartItems();
            }
            
            
        }

        private void CreateStartItems()
        {
            inventoryManager.CreateInventoryItem("pistol", 1);
            inventoryManager.CreateInventoryItem("gun", 1);
            inventoryManager.CreateInventoryItem("coffee", 1);
        }


        private void ToBattle()
        {

            //implement game sequence in future
        }
    }
}