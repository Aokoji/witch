using customEvent;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//主页面快捷栏
public class ui_itemNode : UIBase,IPointerEnterHandler,IPointerExitHandler
{
    public Image icon;
    public Text codenode;
    public Text num;
    public GameObject imgbase;
    public GameObject shadow;
    public Transform messPos;

    BagData _data;
    t_Item _itemdata;

    public int col;
    public void setData(BagData data,int c)
    {
        col = c;
        codenode.text = (col + 1).ToString();
        codenode.gameObject.SetActive(true);
        imgbase.SetActive(true);
        shadow.SetActive(false);
        EventAction.Instance.AddEventGather<int>(eventType.onChangeBottomBar, onchanged);
        GetComponent<Button>().onClick.AddListener(onclick);
        refresh(data);
    }
    void onchanged(int index)
    {
        shadow.SetActive(col == index);
        imgbase.SetActive(col != index);
    }
    void onclick()
    {
        EventAction.Instance.TriggerAction<int>(eventType.onChangeBottomBar, col);
    }
    public void refresh(BagData data)
    {
        _data = data;
        if (data == null)
        {
            _itemdata = null;
            num.text = "";
            icon.gameObject.SetActive(false);
        }
        else
        {
            if (_data.itemType1 == (int)ITEM_TYPE.首饰)
            {
                _itemdata = Config_t_Item.getOne(_data.equip.equipid);
                num.text = "";
            }
            else
            {
                _itemdata = Config_t_Item.getOne(_data.id);
                num.text = data.num.ToString();
            }
            icon.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), data.icon);
            icon.gameObject.SetActive(true);
        }
    }

    private void OnDestroy()
    {
        EventAction.Instance.RemoveAction<int>(eventType.onChangeBottomBar, onchanged);
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_data != null)
        {
            if (_data.itemType1 == (int)ITEM_TYPE.首饰)
                PanelManager.Instance.showMessTipEquip(messPos.position, _data.equip);
            else
                PanelManager.Instance.showMessTip(messPos.position, _itemdata);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_data != null)
        {
            PanelManager.Instance.hideMessTip();
        }
    }
}
