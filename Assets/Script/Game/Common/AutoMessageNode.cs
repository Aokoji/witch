using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AutoMessageNode : UIBase, IPointerEnterHandler, IPointerExitHandler
{
    public Image icon;
    public Transform messpos;

    t_Item _data;


    public void setData(int itemid)
    {
        _data = Config_t_Item.getOne(itemid);
        icon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), _data.iconname);
        PanelManager.Instance.hideMessTip();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_data != null)
        {
            PanelManager.Instance.showMessTip(messpos.position, _data);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        PanelManager.Instance.hideMessTip();
    }
}
