using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_shopPay : UIBase
{
    public Button bgback;
    public Button confirm;
    public Button plusbtn;
    public Button minusbtn;

    public Text buycount;
    public Text titlebuy;
    public Text costtxt;

    string transTitle;
    Action closeAction;
    Action buycallback;//买了才会调
    int spendsum;
    int curbuy; //购买数量
    t_Item _data;
    public void initData(Action cloaction,Action buyback)
    {
        buycallback = buyback;
        closeAction = cloaction;
        bgback.onClick.AddListener(onclose);
        confirm.onClick.AddListener(buyconfirmAction);
        plusbtn.onClick.AddListener(plusAction);
        minusbtn.onClick.AddListener(minusAction);
        transTitle = "";
        gameObject.SetActive(false);
    }

    public void setData(t_Item data)
    {
        if (transTitle == "")
            transTitle = TranslateConfig.getTranslate(ConfigConst.txt_shopPop2TitleBuy);
        _data = data;
        titlebuy.text = string.Format(transTitle, TranslateConfig.getTranslate(_data.sname));
        curbuy = 1;
        resetShowData();
        gameObject.SetActive(true);
    }

    void resetShowData()
    {
        spendsum = curbuy * _data.sale;
        buycount.text = curbuy.ToString();
        costtxt.text = spendsum.ToString();
    }

    void plusAction()
    {
        curbuy++;
        if (curbuy >= 99)
            curbuy = 99;
        resetShowData();
    }
    void minusAction()
    {
        if (curbuy == 1) return;
        curbuy--;
        resetShowData();
    }
    void buyconfirmAction()
    {
        int c = BagManager.Instance.getBagCoin();
        if (c<spendsum)
        {//货币不足
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_moneyNotEnough));
            return;
        }
        if (BagManager.Instance.getBagAddItemFull(_data.id))
        {//背包已满
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_error_BagFull));
            return;
        }
        if (BagManager.Instance.payCoin(spendsum))
        {
            BagManager.Instance.getItemBag(_data.id, curbuy, true);
            PanelManager.Instance.showTips3(string.Format(transTitle, TranslateConfig.getTranslate(_data.sname) + "x" + curbuy));
            buycallback?.Invoke();
        }
        else
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_error_BuyFalse));
    }
    void onclose()
    {
        gameObject.SetActive(false);
        closeAction?.Invoke();
    }
}
