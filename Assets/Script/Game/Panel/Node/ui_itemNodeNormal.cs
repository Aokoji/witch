using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Unity.Collections.AllocatorManager;

//普通物品ui 不可拖动
public class ui_itemNodeNormal : UIBase,IPointerEnterHandler,IPointerExitHandler
{
    public Image icon;
    public Text num;

    public GameObject shadow;
    public Transform messPos;

    Action<ui_itemNodeNormal> onclickAction;

    bool allowClick = true;


    t_Item itemdata;        //item表数据（必有
    BagData _bagdata;       //bag数据（选其一
    t_Cook cookdata;        //菜谱数据（选其一
    public int getid() { return itemdata == null ? 0 : itemdata.id; }
    public t_Item getItemData() { return itemdata; }
    public bool getAllow() { return allowClick; }
    
    public override void initData()
    {
        var btn = GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => {
            if (!allowClick) return;
            onclickAction(this);
        });
    }

    //两个set互斥
    //设置为bag类物品（有数量
    public void setBagData(BagData data, Action<ui_itemNodeNormal> click = null, bool istopNum = false)
    {
        onclickAction = click;
        _bagdata = data;
        itemdata = Config_t_Item.getOne(_bagdata.id);
        if (data == null)
        {
            //格子空
            icon.gameObject.SetActive(false);
            num.text = "";
            shadow.SetActive(false);
        }
        else
        {
            icon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), data.icon);
            icon.gameObject.SetActive(true);
            num.text = data.num.ToString();
            shadow.SetActive(false);
        }
    }
    //设置为item
    public void setItemData(int id = 0, Action<ui_itemNodeNormal> click = null)
    {
        if (id == 0)
            itemdata = null;
        else
            itemdata = Config_t_Item.getOne(id);
        onclickAction = click;
        setitem();
    }
    //设置为不开放
    public void setItemClosed()
    {
        itemdata = null;
        setShadow(true);
    }
    //设置为菜谱
    public void setCookData(t_Cook dat, Action<ui_itemNodeNormal> click = null)
    {
        cookdata = dat;
        itemdata = Config_t_Item.getOne(dat.connectid);
        onclickAction = click;
        setitem();
    }
    public t_Cook getcookdata() { return cookdata; }


    //获得item数据后公用显示方法
    void setitem()
    {
        if (itemdata == null)
        {
            //格子空
            icon.gameObject.SetActive(false);
        }
        else
        {
            icon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), itemdata.iconname);
            icon.gameObject.SetActive(true);
        }
        num.text = "";
        shadow.SetActive(false);
    }

    //当局内重新赋值（很少用
    public void resetItemData(int id)
    {
        if (id == 0)
        {
            itemdata = null;
            icon.gameObject.SetActive(false);
        }
        else
        {
            itemdata = Config_t_Item.getOne(id);
            icon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), itemdata.iconname);
            icon.gameObject.SetActive(true);
        }
        num.text = "";
        shadow.SetActive(false);
    }

    //临时改变显示数量
    public void setNumCur(int numb)
    {
        num.text = numb.ToString();
    }
    //临时改变拖动显示
    public void setDragHide()
    {
        icon.gameObject.SetActive(true);
        num.text = "";
    }

    public void refresh()
    {
        icon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), itemdata.iconname);
        icon.gameObject.SetActive(true);
        if (_bagdata == null)
            num.text = "";
        else
            num.text = _bagdata.num.ToString();
        shadow.SetActive(false);
        allowClick = true;
    }
    public void setShadow(bool isshadow)
    {
        allowClick = !isshadow;
        shadow.SetActive(isshadow);
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        if (itemdata != null)
        {
            if (itemdata.type1 == (int)ITEM_TYPE.首饰 && _bagdata != null)
            {
                PanelManager.Instance.showMessTipEquip(messPos.position, _bagdata.equip);
            }
            else
                PanelManager.Instance.showMessTip(messPos.position, itemdata);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        PanelManager.Instance.hideMessTip();
    }

}
