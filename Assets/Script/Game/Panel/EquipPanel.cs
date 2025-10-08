using customEvent;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

public class EquipPanel : PanelBase
{//只负责镶嵌，置换
    public UITool_ScrollView rightScroll;
    public UITool_ScrollView rightScroll2;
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
    public Image topdrag;

    ITEM_T2 curtype;
    Dictionary<int, ui_itemNodeChoose> scrollNodeDic;   //宝石列表
    bool IsMoveItem;
    Vector2 mousepos;
    int needcost;


    //操作类型：新镶嵌，摘除，更改镶嵌（位置更改，背包替换）

    public override void init()
    {
        var allitems = BagManager.Instance.bagitem;
        curNode = null;
        scrollNodeDic = new Dictionary<int, ui_itemNodeChoose>();
        rightScroll.initConfig(rightPrefab);
        rightScroll2.initConfig(rightPrefab);
        //分类背包
        foreach (var i in allitems)
        {
            if (i.Value.itemType1 == (int)ITEM_TYPE.首饰)
            {
                var obj = rightScroll.addItemDefault().GetComponent<ui_itemNodeChoose>();
                obj.initData(onchooseEquipWillInlay);
                obj.setData(i.Value);
                continue;
            }
            if (i.Value.itemType2 == (int)ITEM_T2.宝石)
            {
                var obj = rightScroll2.addItemDefault().GetComponent<ui_itemNodeChoose>();
                obj.initData(onchooseBagNode);
                obj.setData(i.Value);
                //初始化一定没有选择装备
                obj.setShadow(true);
                obj.setLockShadowUsed(true);
                obj.setShadowTip(ConfigConst.tip_error_equipInlayGemFrontError);
                scrollNodeDic.Add(i.Value.id, obj);
                continue;
            }
        }
        rightScroll.reCalculateHeigh();
        rightScroll2.reCalculateHeigh();
        //初始化零散槽位
        leftequip.initData(null);
        gem1.initData(onchooseInlayNode);
        gem2.initData(onchooseInlayNode);
        backbtn.onClick.AddListener(closeui);
        background.onClick.AddListener(closeui);
        buybtn.onClick.AddListener(onclickEquipInlay);
        willChooseEquipTipText.SetActive(true);
        topdrag.gameObject.SetActive(false);
        eqbg.gameObject.SetActive(false);
        gemfatherObj.SetActive(false);
        eqtitle.text = "";
        eqdescribe1.gameObject.SetActive(false);
        eqdescribe2.gameObject.SetActive(false);
        setNeedCost(0);
    }

    ui_itemNodeChoose curNode;
    ui_itemNodeChoose lastEqp;  //当前装备

    //点选背包宝石
    void onchooseBagNode(ui_itemNodeChoose obj)
    {
        if (curNode == null)
        {
            if (obj.getBagData() == null) return;
            curNode = obj;
            topdrag.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), curNode.getBagData().icon);
            topdrag.gameObject.SetActive(true);
            mousepos = Input.mousePosition;
            topdrag.rectTransform.anchoredPosition = mousepos - BoxManager.Instance.screenGap;
            IsMoveItem = true;
            int n = obj.getBagData().num;
            if (n > 1)
                obj.setFakeNum(n - 1);
            else
                obj.letItemHide();
            obj.letClickState(true);
        }
        else
        {
            cnodeRefresh();
        }
    }
    //点选装备
    void onchooseEquipWillInlay(ui_itemNodeChoose obj)
    {
        obj.setChoose(true);
        if (lastEqp != null)
            lastEqp.setChoose(false);
        else
            AnimationTool.playAnimation(animfather, "equipPanel_InlayShow");
        lastEqp = obj;
        willChooseEquipTipText.SetActive(false);
        leftequip.setData(obj.getBagData());
        onchangeEquip();
    }
    //点选镶嵌位置
    void onchooseInlayNode(ui_itemNodeChoose obj)
    {
        if (obj.getChoose())
        {
            int ids = obj.getItemData().id;
            if (scrollNodeDic.ContainsKey(ids))
                scrollNodeDic[ids].refresh();
            if (obj.nodeindex == 0)
                eqdescribe1.gameObject.SetActive(false);
            else
                eqdescribe2.gameObject.SetActive(false);
            obj.setData(null);
            needcost -= ConfigConst.inlayGemCost;
            setNeedCost(needcost);
            return;
        }
        if (curNode != null)
        {
            if (obj.getItemData() != null)
            {//不支持重复镶嵌
                PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_error_equipInlayBeforeUnInlay));
                return;
            }
            t_Gem cur = Config_t_Gem.getOne(curNode.getItemData().connect);
            obj.setItemData(curNode.getItemData());
            curNode.setShadow(true);
            curNode.letClickState(false);
            curNode.setShadowTip(ConfigConst.tip_error_equipInlayGemSameError);
            if (obj.nodeindex == 0)
                changeGemShow(eqdescribe1, ConfigConst.color_green_complete, cur);
            else
                changeGemShow(eqdescribe2, ConfigConst.color_green_complete, cur);
            topdrag.gameObject.SetActive(false);
            IsMoveItem = false;
            curNode = null;
            obj.setChoose(true);
            needcost += ConfigConst.inlayGemCost;
            setNeedCost(needcost);
        }
    }
    void cnodeRefresh()
    {
        topdrag.gameObject.SetActive(false);
        IsMoveItem = false;
        curNode.refresh();
        curNode = null;
    }

    void onchangeEquip()
    {
        //重置  且显示宝石
        setNeedCost(0);
        gemfatherObj.SetActive(true);
        eqbg.gameObject.SetActive(true);
        var aa = leftequip.getBagdata().equip;
        switch (aa.stype)
        {
            case ITEM_T2.宝石项链:eqbg.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(),"neck"); break;
            case ITEM_T2.黄铜戒指: eqbg.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), "ring"); break;
            case ITEM_T2.护身符: eqbg.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), "amulet"); break;
        }
        eqtitle.text = aa.stype.ToString();
        t_Gem dt1;
        t_Gem dt2;
        if (aa.gem1 != 0)
        {
            gem1.setItemData(Config_t_Item.getOne(aa.gem1));
            dt1 = Config_t_Gem.getOne(gem1.getItemData().connect);
            changeGemShow(eqdescribe1, ConfigConst.color_normalBlack, dt1);
        }
        else
        {
            gem1.setData(null);
            dt1 = null;
            eqdescribe1.gameObject.SetActive(false);
        }
        if (aa.gem2 != 0)
        {
            gem2.setItemData(Config_t_Item.getOne(aa.gem2));
            dt2 = Config_t_Gem.getOne(gem2.getItemData().connect);
            changeGemShow(eqdescribe2, ConfigConst.color_normalBlack, dt2);
        }
        else
        {
            gem2.setData(null);
            dt2 = null;
            eqdescribe2.gameObject.SetActive(false);
        }
        //解放限制的背包宝石
        foreach (var i in scrollNodeDic)
        {
            if (i.Value.getItemData() == null) continue;
            i.Value.refresh();
            var gdata = Config_t_Gem.getOne(i.Value.getItemData().connect);
            if (gdata.spos == lastEqp.getBagData().itemType2)
            {
                if ((dt1!=null && gdata.sprop == dt1.sprop) || (dt2!=null && gdata.sprop == dt2.sprop))
                {
                    i.Value.setShadow(true);
                    i.Value.setShadowTip(ConfigConst.tip_error_equipInlayGemSameError);
                }
                else
                    i.Value.setShadow(false);
            }
            else
            {
                i.Value.setShadow(true);
                i.Value.setShadowTip(ConfigConst.tip_error_equipInlayGemTypeChoose);
            }
        }
    }
    void changeGemShow(Text context,Color willcolor,t_Gem gd)
    {//快捷更改文本显示宝石
        context.text = TranslateConfig.getTranslate(gd.sname) + ":" + TranslateConfig.getTranslate(((GEM_TYPE)gd.sprop).ToString()) + gd.param + (gd.stype == 0 ? "%" : "");
        context.color = willcolor;
        context.gameObject.SetActive(true);
    }
    void setNeedCost(int spend)
    {
        needcost = spend;
        willcostText.text = needcost.ToString();
    }
    void onclickEquipInlay()
    {
        if (needcost == 0) return;
        if(needcost > BagManager.Instance.getBagCoin())
        {
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_moneyNotEnough));
            return;
        }
        PanelManager.Instance.showTips2(TranslateConfig.getTranslate(ConfigConst.tip_equipInlayConfirm), () =>
        {
            lastEqp.getBagData().equip.setGem(gem1.getChoose()? gem1.getItemData().id : lastEqp.getBagData().equip.gem1, gem2.getChoose() ? gem2.getItemData().id : lastEqp.getBagData().equip.gem2);
            if (gem1.getChoose()) BagManager.Instance.deleteOneItem(gem1.getItemData().id, 1);
            if (gem2.getChoose()) BagManager.Instance.deleteOneItem(gem2.getItemData().id, 1);
            BagManager.Instance.payCoin(needcost);
            closeui();
            PlotManager.Instance.startShortPlot(ConfigConst.talkID_IronShopNormalWork, inlayCallBack);
            //EventAction.Instance.TriggerAction(eventType.s_equipInlaySuccessTalk);
        });
    }
    void inlayCallBack()
    {
        PanelManager.Instance.showBlackLoadPanel(ConfigConst.tip_plotFrontShowTimeLater, 1.5f, () =>
        {
            EventAction.Instance.TriggerAction(eventType.plotComplete);
            EventAction.Instance.TriggerAction(eventType.controlOpen);
        }, 
        () => { PanelManager.Instance.getheader().addItemGetWillTip(lastEqp.getBagData().equip.equipid, 1); });
    }

    private void Update()
    {
        if (IsMoveItem)
        {
            mousepos = Input.mousePosition;
            topdrag.rectTransform.anchoredPosition = mousepos - BoxManager.Instance.screenGap;
        }
    }
    void closeui()
    {
        //刷新header
        EventAction.Instance.TriggerAction(eventType.resetHeaderBottom);
        commonClose();
    }
}
