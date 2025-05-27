using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class GraphDragger : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public ScrollRect scrollRect;

    public void OnPointerDown(PointerEventData eventData)
    {
        scrollRect.enabled = false;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        scrollRect.enabled = true;
    }
}
