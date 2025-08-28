using System;
using _Scripts.Battle;
using UnityEngine;

namespace _Scripts
{
    public class BattleManager : MonoBehaviour
    {
        
        [SerializeField] private BattlePanel battlePanel;
        [SerializeField] private GameObject targetEnemy;
        [SerializeField] private GameObject targetPlayer;


        public BattlePanel BattlePanel
        {
            get => battlePanel;
            set => battlePanel = value;
        }

        public GameObject TargetEnemy
        {
            get => targetEnemy;
            set => targetEnemy = value;
        }

        public GameObject TargetPlayer
        {
            get => targetPlayer;
            set => targetPlayer = value;
        }
        
    }
}