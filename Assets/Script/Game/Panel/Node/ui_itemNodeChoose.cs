using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

//需要保持选定的item
public class ui_itemNodeChoose : UIBase,IPointerEnterHandler,IPointerExitHandler
{
    public Image icon;  //图标
    public Text num;    //数量
    public GameObject shadow;   //禁用阴影
    public Transform messbarPos;  //提示位置
    public GameObject chooseTip;    //框选光标 
    public Button clickBtn;

    public int nodeindex;

    bool isshadowUnUse; //是否开启阴影后禁用  默认false
    string shadowTip;

    BagData _bagdata;
    t_Item _itemdata;

    Action<ui_itemNodeChoose> onclickAction;

    public t_Item getItemData() { return _itemdata; }
    public BagData getBagData() { return _bagdata; }

    public void initData(Action<ui_itemNodeChoose> action = null)
    {
        isshadowUnUse = false;
        onclickAction = action;
        clickBtn.onClick.RemoveAllListeners();
        clickBtn.onClick.AddListener(() => {
            if (isshadowUnUse && shadow.activeSelf)
            {
                if (shadowTip != "")
                    PanelManager.Instance.showTips3(TranslateConfig.getTranslate(shadowTip));
                return;
            }
            onclickAction?.Invoke(this);
        });
    }

    public void setData(BagData data)
    {
        icon.gameObject.SetActive(false);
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
            icon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), data.icon);
            icon.gameObject.SetActive(true);
        }
        else
        {
            _itemdata = null;
            num.text = "";
        }
        shadow.SetActive(false);
        chooseTip.gameObject.SetActive(false);
    }
    public void setItemData(t_Item itdata)
    {
        _itemdata = itdata;
        icon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), _itemdata.iconname);
        icon.gameObject.SetActive(true);
        num.text = "";
        shadow.SetActive(false);
        chooseTip.gameObject.SetActive(false);
    }
    public void setFakeNum(int n)
    {
        num.text = n.ToString();
    }
    public void setFakeNumMinusOne()
    {//假装减一
        num.text = (_bagdata.num - 1).ToString();
    }

    public void refresh()
    {
        setData(_bagdata);
        drag = false;
    }
    public void letItemHide()
    {
        icon.gameObject.SetActive(false);
        num.text = "";
    }
    public void setChoose(bool ischoose)
    {
        chooseTip.gameObject.SetActive(ischoose);
    }
    public bool getChoose()
    {
        return chooseTip.activeSelf;
    }

    public void setShadow(bool isshadow)
    {
        shadow.SetActive(isshadow);
    }
    bool drag;  //设置drag状态，避免抓取显示信息
    public void letClickState(bool isdrag) { drag = isdrag; }

    public void setLockShadowUsed(bool isopen) { isshadowUnUse = isopen; }
    public void setShadowTip(string tip) { shadowTip = tip; }
    public void clearData()
    {
        _itemdata = null;
        _bagdata = null;
        shadow.SetActive(false);
        icon.gameObject.SetActive(false);
        num.text = "";
        chooseTip.gameObject.SetActive(false);
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (drag) return;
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

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_itemdata != null)
            PanelManager.Instance.hideMessTip();
    }
}
