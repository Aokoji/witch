using customEvent;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using UnityEngine;
using UnityEngine.UI;

public class EquipPanel_Des : PanelBase
{
    public UITool_ScrollView rightScroll;
    public GameObject rightPrefab;
    public GameObject animfather;
    public Image eqbg;  //装备背景
    public Text eqtitle;
    public Text eqdescribe1;
    public Text eqdescribe2;

    public ui_itemNodeEquip leftequip;
    public ui_itemNodeChoose gem1;
    public ui_itemNodeChoose gem2;
    public GameObject willChooseEquipTipText;
    public GameObject gemfatherObj;

    public Button backbtn;
    public Button background;
    public Button buybtn;
    public Text willcostText;

    int bagresidue; //背包剩余空间
    int needcost;   //即将花费

    int dt1;
    int dt2;

    public override void init()
    {
        var allitems = BagManager.Instance.bagitem;
        bagresidue = BagManager.Instance.getbagResidue();
        rightScroll.initConfig(rightPrefab);
        //分类背包
        foreach (var i in allitems)
        {
            if (i.Value.itemType1 == (int)ITEM_TYPE.首饰)
            {
                var obj = rightScroll.addItemDefault().GetComponent<ui_itemNodeChoose>();
                obj.initData(onChooseEquip);
                obj.setData(i.Value);
                continue;
            }
        }
        rightScroll.reCalculateHeigh();
        leftequip.initData(null);
        gem1.initData(onchooseGem);
        gem2.initData(onchooseGem);
        backbtn.onClick.AddListener(closeui);
        background.onClick.AddListener(closeui);
        buybtn.onClick.AddListener(onChooseConfirm);
        willChooseEquipTipText.SetActive(true);
        eqbg.gameObject.SetActive(false);
        gemfatherObj.SetActive(false);
        eqtitle.text = "";
        eqdescribe1.gameObject.SetActive(false);
        eqdescribe2.gameObject.SetActive(false);
    }

    void setNeedCost(int spend)
    {
        needcost = spend;
        willcostText.text = needcost.ToString();
    }

    ui_itemNodeChoose lastEqp;  //当前装备

    void onChooseEquip(ui_itemNodeChoose obj)
    {
        obj.setChoose(true);
        gem1.setChoose(false);
        gem2.setChoose(false);
        if (lastEqp != null)
            lastEqp.setChoose(false);
        else
            AnimationTool.playAnimation(animfather, "equipPanel_InlayShow");
        lastEqp = obj;
        willChooseEquipTipText.SetActive(false);
        leftequip.setData(obj.getBagData());

        setNeedCost(0);
        gemfatherObj.SetActive(true);
        eqbg.gameObject.SetActive(true);
        var aa = leftequip.getBagdata().equip;
        dt1 = dt2 = 0;
        switch (aa.stype)
        {
            case ITEM_T2.宝石项链: eqbg.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), "neck"); break;
            case ITEM_T2.黄铜戒指: eqbg.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), "ring"); break;
            case ITEM_T2.护身符: eqbg.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), "amulet"); break;
        }
        eqtitle.text = aa.stype.ToString();
        if (aa.gem1 != 0)
        {
            gem1.setItemData(Config_t_Item.getOne(aa.gem1));
            changeText(eqdescribe1, ConfigConst.color_normalBlack, Config_t_Gem.getOne(gem1.getItemData().connect));
        }
        else
        {
            gem1.setData(null);
            eqdescribe1.gameObject.SetActive(false);
        }
        if (aa.gem2 != 0)
        {
            gem2.setItemData(Config_t_Item.getOne(aa.gem2));
            changeText(eqdescribe2, ConfigConst.color_normalBlack, Config_t_Gem.getOne(gem2.getItemData().connect));
        }
        else
        {
            gem2.setData(null);
            eqdescribe2.gameObject.SetActive(false);
        }
    }
    void onchooseGem(ui_itemNodeChoose obj)
    {
        if (obj.getItemData() == null) return;
        if (obj.getChoose())
        {
            obj.setChoose(false);
            if (obj.nodeindex == 0)
            {
                eqdescribe1.color = ConfigConst.color_normalBlack;
                dt1 = 0;
            }
            else
            {
                eqdescribe2.color = ConfigConst.color_normalBlack;
                dt2 = 0;
            }
            needcost -= ConfigConst.removeGemCost;
            setNeedCost(needcost);
            return;
        }
        obj.setChoose(true);
        if (obj.nodeindex == 0)
        {
            eqdescribe1.color = ConfigConst.color_red_undo;
            dt1 = obj.getItemData().id;
        }
        else
        {
            eqdescribe2.color = ConfigConst.color_red_undo;
            dt2 = obj.getItemData().id;
        }
        needcost += ConfigConst.removeGemCost;
        setNeedCost(needcost);
    }
    void changeText(Text context,Color setcolor,t_Gem gemdata)
    {
        context.color = setcolor;
        context.text = TranslateConfig.getTranslate(gemdata.sname) + ":" + TranslateConfig.getTranslate(((GEM_TYPE)gemdata.sprop).ToString()) + gemdata.param + (gemdata.stype == 0 ? "%" : "");
        context.gameObject.SetActive(true);
    }
    void onChooseConfirm()
    {
        if (needcost <= 0) return;
        if (needcost > BagManager.Instance.getBagCoin())
        {
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_moneyNotEnough));
            return;
        }
        int finnum = 0;
        //检查背包
        var list = BagManager.Instance.bagitem;
        if (dt1>0 && !list.ContainsKey(dt1))
            finnum++;
        if (dt2>0 && !list.ContainsKey(dt2))
            finnum++;
        if (bagresidue < finnum)
        {
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_error_BagFull));
            return;
        }
        PanelManager.Instance.showTips2(TranslateConfig.getTranslate(ConfigConst.tip_equipRemoveConfirm), () =>
        {
            lastEqp.getBagData().equip.setGem(gem1.getChoose() ? 0 : lastEqp.getBagData().equip.gem1, gem2.getChoose() ? 0 : lastEqp.getBagData().equip.gem2);
            if (dt1>0) BagManager.Instance.getItemBag(dt1, 1);
            if (dt2>0) BagManager.Instance.getItemBag(dt2, 1);
            BagManager.Instance.payCoin(needcost);
            closeui();
            PlotManager.Instance.startShortPlot(ConfigConst.talkID_IronShopNormalWork, inlayCallBack);
        });
    }
    void inlayCallBack()
    {
        PanelManager.Instance.showBlackLoadPanel(ConfigConst.tip_plotFrontShowTimeLater, 1.5f, () =>
        {
            EventAction.Instance.TriggerAction(eventType.plotComplete);
            EventAction.Instance.TriggerAction(eventType.controlOpen);
        },
        () => {
            if (dt1 > 0) PanelManager.Instance.getheader().addItemGetWillTip(dt1, 1);
            if (dt2 > 0) PanelManager.Instance.getheader().addItemGetWillTip(dt2, 1);
        });
    }
    void closeui()
    {
        //刷新header
        EventAction.Instance.TriggerAction(eventType.resetHeaderBottom);
        commonClose();
    }
}
