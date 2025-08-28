
using System.Collections;
using _Scripts.Enums;
using UnityEngine;
using UnityEngine.UI;

namespace _Scripts.Battle
{
    public class UseItemAnimationController : MonoBehaviour
    {
        [SerializeField] private GameObject shootEffectGo;
        [SerializeField] private GameObject healImageEffectGo;
        
        
        private void OnEnable()
        {
            SimpleEventManager.Instance.OnItemUseAnimation += PlayAnimation;
        }
        
        private void OnDisable()
        {
            SimpleEventManager.Instance.OnItemUseAnimation -= PlayAnimation;
        }



        
        private void PlayAnimation(GameObject battleItemGo, ItemUseAnimationType animationType)
        {
            if(gameObject != battleItemGo) return;
            
            switch (animationType)
            {
                case ItemUseAnimationType.Heal:
                {
                    StartCoroutine(HealAnimationCoroutine());
                    break;
                }
                case ItemUseAnimationType.Shoot:
                {
                    StartCoroutine(ShootAnimationCoroutine());
                    break;
                }
            }
            
        }

        private IEnumerator HealAnimationCoroutine()
        {
            healImageEffectGo.SetActive(true);
            yield return new WaitForSeconds(0.5f);
            healImageEffectGo.SetActive(false);
        }
        
        private IEnumerator ShootAnimationCoroutine()
        {
            shootEffectGo.SetActive(true);
            yield return new WaitForSeconds(0.5f);
            shootEffectGo.SetActive(false);
        }
    }
}