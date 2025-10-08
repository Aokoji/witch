using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopNormalPanel : PanelBase
{
    public Button bgback;
    public Button backbtn;

    public UITool_ScrollView scroll;
    public GameObject childPrefab;
    public UI_shopPay buySecondPop;

    public Text txtCoinnum;


    List<ui_shopList_ScrollBar> saleItemsDic;
    ui_shopList_ScrollBar curBuying;
    shopSaver_Cdata curshopdata;

    SHOPTYPE curtyp;
    public override void init()
    {
        base.init();
        curtyp = (SHOPTYPE)message[0];
        bgback.onClick.AddListener(commonClose);
        backbtn.onClick.AddListener(commonClose);
        childPrefab.SetActive(false);
        saleItemsDic = new List<ui_shopList_ScrollBar>();
        buySecondPop.initData(buyPopClose, buyrefresh);
        //拿数据
        curshopdata = ShopManager.Instance.getShopDataAsEnum(curtyp);
        //读数据
        scroll.initConfig(childPrefab);
        scroll.recycleAll();
        string trans = TranslateConfig.getTranslate(ConfigConst.txt_shopHavingItemNum);
        //限制
        if(curshopdata.islimit)
            foreach(var i in curshopdata.specialLimit)
            {
                var obj = scroll.addItemDefault().GetComponent<ui_shopList_ScrollBar>();
                obj.setData(i.Value.x, trans, onclickChild, i.Value.y - i.Value.x);
                saleItemsDic.Add(obj);
            }
        if (curshopdata.isseasonSell)
        {//季节物品
            var list = curshopdata.seasonItems[PlayerManager.Instance.GetPlayerData().month];
            foreach (var i in list)
            {
                var obj = scroll.addItemDefault().GetComponent<ui_shopList_ScrollBar>();
                obj.setData(i, trans, onclickChild);
                saleItemsDic.Add(obj);
            }
        }
        //常规
        if (curshopdata.commonItems.Count>0)
            foreach (var i in curshopdata.commonItems)
            {
                var obj = scroll.addItemDefault().GetComponent<ui_shopList_ScrollBar>();
                obj.setData(i, trans, onclickChild);
                saleItemsDic.Add(obj);
            }
        scroll.reCalculateHeigh();
        txtCoinnum.text = BagManager.Instance.getBagCoin().ToString();
    }

    void buyPopClose()
    {

    }
    void buyrefresh()
    {
        buySecondPop.gameObject.SetActive(false);
        curBuying.refreshHave();
        txtCoinnum.text = BagManager.Instance.getBagCoin().ToString();
    }

    void onclickChild(ui_shopList_ScrollBar obj)
    {
        //点击之后二级购买界面
        curBuying = obj;
        buySecondPop.setData(obj.getdata());
    }

    void closeUI()
    {
        if (curtyp == SHOPTYPE.铁匠)
        {
            EventAction.Instance.TriggerAction(eventType.plotComplete);
            EventAction.Instance.TriggerAction(eventType.controlOpen);
        }
        commonClose();
    }
}
