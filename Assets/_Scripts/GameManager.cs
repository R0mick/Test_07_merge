using System;
using System.Collections.Generic;
using System.Linq;
using _Scripts.Inventory;
using _Scripts.Inventory.Model;
using _Scripts.InventorySystem.Model;
using _Scripts.InventorySystem.View;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngine.UIElements;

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
            for (int i = 0; i < itemsInStartRoll; i++)
            {
                inventoryManager.CreateRandomItem(1);
            }
        }


        private void ToBattle()
        {

            //implement game sequence in future
        }
    }
}