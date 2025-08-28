using System;
using System.Collections;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.Serialization;
using Image = UnityEngine.UI.Image;

namespace _Scripts.Battle
{
    public class CharacterTakeDamageAnimationController : MonoBehaviour
    {
        [FormerlySerializedAs("characterScript")] [SerializeField] private EnemyUnit enemyScript;
        [SerializeField] private Image characterImage;

        private Color _originalColor;

        private void Awake()
        {
            _originalColor = characterImage.color;
        }

        private void OnEnable()
        {
            SimpleEventManager.Instance.OnUnitTakeDamage += PlayTakeDamageAnimation;
        }
        
        private void OnDisable()
        {
            SimpleEventManager.Instance.OnUnitTakeDamage -= PlayTakeDamageAnimation;
        }



        private void PlayTakeDamageAnimation(EnemyUnit enemy)
        {
            if (enemy != enemyScript) return;
            
            StartCoroutine(TakeDamageCoroutine());
        }

        private IEnumerator TakeDamageCoroutine()
        {
            characterImage.color = Color.red;
            yield return new WaitForSeconds(0.2f);
            characterImage.color = _originalColor;
        }
    }
}