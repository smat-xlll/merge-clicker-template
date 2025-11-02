using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ClickPanel : MonoBehaviour, IPointerClickHandler
{
    public Action onClicked;

    public void SetActive(bool active)
    {
        gameObject.SetActive(active);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        onClicked?.Invoke();
    }
}
