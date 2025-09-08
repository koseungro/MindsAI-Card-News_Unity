using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class SelectableSupporter : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public bool isEnter;
    public bool isPress;

    public UnityEvent onNormal;
    public UnityEvent onHighlight;
    public UnityEvent onPressed;

    public void OnPointerEnter(PointerEventData eventData)
    {
        isEnter = true;

        if (onHighlight != null)
            onHighlight.Invoke();
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        isPress = true;

        if (onPressed != null)
            onPressed.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPress = false;

        if (isEnter)
        {
            if (onHighlight != null)
                onHighlight.Invoke();
        }
        else
        {
            if (onNormal != null)
                onNormal.Invoke();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isEnter = false;

        if (onNormal != null)
            onNormal.Invoke();
    }
}
