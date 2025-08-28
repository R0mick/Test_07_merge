using System.Globalization;
using _Scripts.InventorySystem.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Scripts.Popup
{
    public class Popup : MonoBehaviour
    {
        [SerializeField] private GameObject contentParent;
        [SerializeField] private Image itemImage;
        [SerializeField] private TMP_Text itemLabel;
        [SerializeField] private TMP_Text itemLvl;
        [SerializeField] private TMP_Text itemStatValue;


        private void OnEnable()
        {
            SimpleEventManager.Instance.OnItemClicked += ShowPopup;
            //SimpleEventManager.Instance.OnBackingPanelClicked += HidePopup();
        }
        
        private void OnDisable()
        {
            SimpleEventManager.Instance.OnItemClicked -= ShowPopup;
            //SimpleEventManager.Instance.OnBackingPanelClicked -= HidePopup();
        }


        private void ShowPopup(ItemDataSo itemSo)
        {
            
            
            itemImage.sprite = itemSo.Sprite;
            itemImage.SetNativeSize();
            itemLabel.text = itemSo.ItemName;
            itemLvl.text = "ур. (" + itemSo.ItemLevel+ ")";
            itemStatValue.text = itemSo.GetPowerValue().ToString(CultureInfo.InvariantCulture);
            
            
            contentParent.SetActive(true);
            
        }

        public void HidePopup()
        {
            contentParent.SetActive(false);
        }
    }
    
    
    
}