using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonPressHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Action btnpressdown;
    public Action btnpressup;
    public void OnPointerDown(PointerEventData eventData)
    {
        btnpressdown?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        btnpressup?.Invoke();
    }
}
