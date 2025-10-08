using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class ui_shopList_ScrollBar : UIBase,IPointerEnterHandler,IPointerExitHandler
{
    public GameObject highlight;
    public GameObject graylight;    //ÖÃ»Ò
    public GameObject underline;
    public AutoMessageNode willSale;
    public AutoMessageNode paycion;
    public Text sname;
    public Text havenum;
    public Text saleSpend;
    public Button clickBtn;

    public GameObject limitFather;  //¸¸¼¶£¨°üº¬×Ô¶¯·­Òë
    public Text limitNum;//ÏÞ¹º

    t_Item _data;
    public t_Item getdata() { return _data; }
    Action<ui_shopList_ScrollBar> onclick;

    string havetextTranslate;
    public override void initData()
    {
        clickBtn.onClick.AddListener(clickAction);
        highlight.SetActive(false);
        graylight.SetActive(false);
        underline.SetActive(true);
    }

    public void setData(int itemid,string havetrans,Action<ui_shopList_ScrollBar> clickact,int limitcount=-1)
    {
        onclick = clickact;
        _data = Config_t_Item.getOne(itemid);
        sname.text = TranslateConfig.getTranslate(_data.sname);
        havetextTranslate = havetrans;
        willSale.setData(itemid);
        paycion.setData(ConfigConst.commonCoinID);
        refreshHave();
        saleSpend.text = _data.sale.ToString();
        //ÏÞ¹º£¨Ê£Óà
        if (limitcount == -1)
            limitFather.SetActive(false);
        else
        {
            limitFather.SetActive(true);
            limitNum.text = limitcount.ToString();
            if (limitcount == 0)
            {//²»¿É¹ºÂò£¬ÖÃ»Ò
                graylight.SetActive(true);
            }
        }
    }
    public void refreshHave()
    {
        var bag = BagManager.Instance.getBagItemByID(_data.id);
        if (bag == null)
            havenum.text = string.Format(havetextTranslate, "0");
        else
            havenum.text = string.Format(havetextTranslate, bag.num);
    }

    void clickAction()
    {
        if (graylight.activeSelf)
        {
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_error_BuyLimit));
            return;
        }
        onclick?.Invoke(this);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!graylight.activeSelf)
        {
            highlight.SetActive(true); underline.SetActive(false);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!graylight.activeSelf)
        {
            highlight.SetActive(false); underline.SetActive(true);
        }
    }
}
