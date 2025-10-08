using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ui_itemNodeQuest : UIBase,IPointerEnterHandler,IPointerExitHandler
{
    public Transform messPos;

    t_Item itemdata;

    public void setData()
    {

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (itemdata != null)
        {
            PanelManager.Instance.showMessTip(messPos.position, itemdata);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        PanelManager.Instance.hideMessTip();
    }
}
