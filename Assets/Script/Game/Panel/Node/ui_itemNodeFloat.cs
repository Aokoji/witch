using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
//针对bag的
public class ui_itemNodeFloat : UIBase,IPointerEnterHandler,IPointerExitHandler
{
    public Image icon;  //图标
    public Text codenode;   //代理数字
    public Text num;    //数量
    public GameObject shadow;   //禁用阴影
    public Transform messbarPos;  //提示位置
    public GameObject chooseTip;    //框选光标 
    public Button clickBtn;

    BagData _bagdata;
    t_Item _itemdata;

    Action<ui_itemNodeFloat> onclickAction;
    bool allowClick;
    bool isclosed;

    public t_Item getItemData() { return _itemdata; }
    public BagData getBagData() { return _bagdata; }

    public int row;
    public int col;

    public override void initData()
    {
        clickBtn.onClick.RemoveAllListeners();
        clickBtn.onClick.AddListener(() => {
            if (!allowClick) return;
            onclickAction?.Invoke(this);
        });
        isclosed = false;
    }

    public void setData(BagData data, Action<ui_itemNodeFloat> action = null)
    {
        icon.gameObject.SetActive(false);
        onclickAction = action;
        _bagdata = data;
        if (data != null)
        {
            if (data.itemType1 == (int)ITEM_TYPE.首饰)
            {
                _itemdata = Config_t_Item.getOne(_bagdata.equip.equipid);
                num.text = "";
            }
            else
            {
                _itemdata = Config_t_Item.getOne(_bagdata.id);
                num.text = data.num.ToString();
            }
        }
        shadow.SetActive(false);
        row = data.row;
        col = data.colum;
        if (data.row==0)
        {
            codenode.gameObject.SetActive(true);
            codenode.text = (data.colum + 1).ToString();
        }
        else
            codenode.gameObject.SetActive(false);
        chooseTip.gameObject.SetActive(false);
        icon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), data.icon);
        icon.gameObject.SetActive(true);
        allowClick = true;
    }
    public void setNone(int r,int c, Action<ui_itemNodeFloat> action = null)
    {
        clearData();
        onclickAction = action;
        row = r;
        col = c;
        if (row == 0)
        {
            codenode.gameObject.SetActive(true);
            codenode.text = (col + 1).ToString();
        }
        else
            codenode.gameObject.SetActive(false);
        allowClick = true;
    }
    public void setClosed()
    {//设置为不可用
        clearData();
        isclosed = true;
        shadow.SetActive(true);
        codenode.gameObject.SetActive(false);
    }

    public void clearData()
    {
        _itemdata = null;
        _bagdata = null;
        shadow.SetActive(false);
        icon.gameObject.SetActive(false);
        num.text = "";
        chooseTip.gameObject.SetActive(false);
    }

    //临时隐藏数据  显示成空格子
    public void letItemHide()
    {
        icon.gameObject.SetActive(false);
        num.text = "";
    }
    bool drag;  //设置drag状态，避免抓取显示信息
    public void letClickState(bool isdrag) { drag = isdrag; }
    //data更新了，重新显示一下mess
    public void letChangeMessBar()
    {
        if (_itemdata != null)
        {
            if (_itemdata.type1 == (int)ITEM_TYPE.首饰 && _bagdata != null)
            {
                PanelManager.Instance.showMessTipEquip(messbarPos.position, _bagdata.equip);
            }
            else
                PanelManager.Instance.showMessTip(messbarPos.position, _itemdata);
        }
    }

    public void refresh()
    {
        if (_bagdata != null)
        {
            icon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), _bagdata.icon);
            icon.gameObject.SetActive(true);
            num.text = _bagdata.num.ToString();
        }
        else if (_itemdata != null)
        {
            icon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), _itemdata.iconname);
            icon.gameObject.SetActive(true);
            num.text = "";
        }
        else
        {
            icon.gameObject.SetActive(false);
            num.text = "";
        }
        shadow.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isclosed) return;
        chooseTip.gameObject.SetActive(true);
        if (drag) return;
        if (_itemdata != null)
        {
            if (_itemdata.type1==(int)ITEM_TYPE.首饰 && _bagdata != null)
            {
                PanelManager.Instance.showMessTipEquip(messbarPos.position, _bagdata.equip);
            }
            else
                PanelManager.Instance.showMessTip(messbarPos.position, _itemdata);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isclosed) return;
        chooseTip.gameObject.SetActive(false);
        PanelManager.Instance.hideMessTip();
    }
}
