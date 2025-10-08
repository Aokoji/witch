using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class ui_itemNodeEquip : UIBase, IPointerEnterHandler, IPointerExitHandler
{
    public Image icon;  //图标
    public Transform messbarPos;  //提示位置
    public Button clickBtn;

    BagData _data;
    t_Item _itemdata;
    ITEM_T2 equiptype;

    Action<ui_itemNodeEquip> onclickAction;
    public BagData getBagdata() { return _data; }
    public ITEM_T2 getEquipType() { return equiptype; }
    public void initData(Action<ui_itemNodeEquip> action, ITEM_T2 t2)
    {
        equiptype = t2;
        initData(action);
    }
    public void initData(Action<ui_itemNodeEquip> action)
    {
        onclickAction = action;
        clickBtn.onClick.RemoveAllListeners();
        clickBtn.onClick.AddListener(() => {
            onclickAction?.Invoke(this);
        });
        icon.gameObject.SetActive(false);
    }
    public void setData(BagData dat)
    {
        _data = dat;
        if (_data != null && _data.id>0)
        {
            _itemdata = Config_t_Item.getOne(_data.equip.equipid);
            icon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), _itemdata.iconname);
            icon.gameObject.SetActive(true);
        }
        else
        {
            _itemdata = null;
            icon.gameObject.SetActive(false);
        }
    }
    public void refresh()
    {
        setData(_data);
    }
    public void takeOffEquip()
    {
        _data = null;
        _itemdata = null;
        icon.gameObject.SetActive(false);
        PlayerManager.Instance.takeEquip(null, equiptype);
    }
    public void takeOnEquip(BagData dat)
    {
        _data = dat;
        _itemdata = Config_t_Item.getOne(_data.equip.equipid);
        icon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), _itemdata.iconname);
        icon.gameObject.SetActive(true);
        PlayerManager.Instance.takeEquip(_data, equiptype);
    }
    //data更新了，重新显示一下mess
    public void letChangeMessBar() { PanelManager.Instance.showMessTipEquip(messbarPos.position, _data.equip); }
    public void letItemHide()
    {
        icon.gameObject.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_data != null)
            PanelManager.Instance.showMessTipEquip(messbarPos.position, _data.equip);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (_data != null)
            hideMesstip();
    }
    public void hideMesstip()
    {
        PanelManager.Instance.hideMessTip();
    }
}
