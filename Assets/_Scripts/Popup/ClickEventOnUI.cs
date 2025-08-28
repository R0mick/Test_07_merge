using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace _Scripts.UIElements
{
    public class ClickEventOnUI : MonoBehaviour,IPointerClickHandler
    {
        public UnityEvent onClick;
        
        public void OnPointerClick(PointerEventData eventData)
        {
            onClick?.Invoke();
        }
    }
}