using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//小图标  用于简易任务显示（需要的话会有详情弹窗页面）通常不可交互
public class ui_itemNodeSmall : UIBase,IPointerEnterHandler,IPointerExitHandler
{
    public Image icon;
    public Transform messbarPos;

    t_Item _itemdata;

    Action<ui_itemNodeSmall> clickaction;    //点击事件（不一定用得上

    public t_Item getData() { return _itemdata; }
    public void initData(int id,Action<ui_itemNodeSmall> action=null)
    {
        GetComponent<Button>().onClick.AddListener(() => { clickaction?.Invoke(this); });
        clickaction = action;
        setData(id);
    }

    public void setData(int id)
    {
        if (id == 0)
        {
            _itemdata = null;
            icon.sprite = null;
        }
        else
        {
            _itemdata = Config_t_Item.getOne(id);
            icon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), _itemdata.iconname);
            icon.gameObject.SetActive(true);
        }
    }

    public void setGray(bool isgray)
    {
        icon.color = new Color(1, 1, 1, isgray ? 0.6f : 1);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_itemdata != null)
        {
            PanelManager.Instance.showMessTip(messbarPos.position, _itemdata);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        PanelManager.Instance.hideMessTip();
    }
}
