using System;
using System.Collections;
using _Scripts.InventorySystem;
using _Scripts.InventorySystem.Data;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _Scripts.Battle
{
    public class BattleItem : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] Image cooldownImage;
        
        private ItemDataSo _itemDataSo;
        private BattleManager _battleManager;


        private bool _isClickable;
        private float _cooldownTime;
        private bool _isOnCooldown;

        private Coroutine _cooldownCoroutine;
        private Coroutine _autoUseCoroutine;

        public void Initialize(ItemDataSo itemDataSo, BattleManager battleManager)
        {
            Debug.Log("Initialize");
            Debug.Log("itemDataSo: " + itemDataSo);
            
            _itemDataSo = itemDataSo;
            _isClickable = itemDataSo.IsClickable;
            _cooldownTime = itemDataSo.Cooldown;
            _battleManager = battleManager;

            var image = GetComponent<Image>();
            image.sprite = itemDataSo.Sprite;
            image.SetNativeSize();
            
            ActivateAutoUse();
        }

        private void OnDisable()
        {
            if (_cooldownCoroutine != null)
                StopCoroutine(_cooldownCoroutine);

            if (_autoUseCoroutine != null)
                StopCoroutine(_autoUseCoroutine);
        }

        private void ActivateAutoUse()
        {
            if (!_isClickable)
            {
                _autoUseCoroutine = StartCoroutine(AutoUseCoroutine());
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_itemDataSo.IsClickable)
            {
                Debug.Log(gameObject.name + " is not clickable");
                return;
            }

            UseItemManual();

        }

        private void UseItemManual()
        {
            if (!_isOnCooldown)
            {
                Debug.Log($"Use item: {_itemDataSo.ItemName} mode:auto target:{GetTarget()}");
                _itemDataSo.Use(GetTarget());
                SimpleEventManager.Instance.ItemUseAnimation(this.gameObject, _itemDataSo.UseAnimationType);
                ActivateCooldown();
            }
        }

        private GameObject GetTarget()
        {
            switch (_itemDataSo.TargetType)
            {
                case TargetType.Self:
                    return _battleManager.TargetPlayer;
                case TargetType.Enemy:
                    return _battleManager.TargetEnemy;
                default:
                    return null;
            }
        }

        private void ActivateCooldown()
        {
            _isOnCooldown = true;
            PlayCooldown();
            _cooldownCoroutine = StartCoroutine(CooldownCoroutine());
            
        }

        private IEnumerator CooldownCoroutine()
        {
            yield return new WaitForSeconds(_cooldownTime);
            _isOnCooldown = false;
        }

        private IEnumerator AutoUseCoroutine()
        {
            while (true)
            {
                if (!_isOnCooldown)
                {
                    Debug.Log($"Use item: {_itemDataSo.ItemName} mode:auto target:{GetTarget()}");
                    _itemDataSo.Use(GetTarget());
                    SimpleEventManager.Instance.ItemUseAnimation(gameObject, _itemDataSo.UseAnimationType);
                    ActivateCooldown();
                }
                yield return new WaitForSeconds(0.1f);
            }
        }
        
        //cooldown animation

        private Tween _tween;

        private void PlayCooldown()
        {
            KillCurrentTween();
            cooldownImage.fillAmount = 1; 
            _tween = cooldownImage.DOFillAmount(0f, _cooldownTime).SetEase(Ease.Linear).Play();
        }

        
        
        private bool InAnimation() => _tween != null && _tween.IsActive();

        private void KillCurrentTween()
        {
            if (InAnimation())
            {
                _tween.Kill();
            }
        }


    }
}