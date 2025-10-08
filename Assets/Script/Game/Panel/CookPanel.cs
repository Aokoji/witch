using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CookPanel : PanelBase
{

    public Button back;
    public Button backbg;

    public Button cookBtn;
    public Button quickCook;

    public UITool_ScrollView leftScroll;
    public GameObject recipePrefabClone;
    public UITool_ScrollView bagScroll;
    public GameObject bagPrefabClone;

    public UICook_FireBtn[] threeFireLevels;    //三个火力等级
    public ui_itemNodeNormal[] threeWillCooks;   //三个待处理栏位012
    public ui_itemNodeNormal completeCook;   //成品栏位

    public UICook_Paper messPaper;

    int curFinID;   //当前菜id
    int curFireLevel;   //当前火力等级
    bool iscooking; //正在做不能关窗口

    Dictionary<int, int> curbagNumDic;  //临时存储数量（进行增减用（背包的
    List<ui_itemNodeNormal> recordChooseList;   //点过的记录一下(准备做菜的)

    public override void init()
    {
        base.init();
        curbagNumDic = new Dictionary<int, int>();
        recordChooseList = new List<ui_itemNodeNormal>();
        //初始化列表-----
        leftScroll.initConfig(60, 60, recipePrefabClone);
        bagScroll.initConfig(bagPrefabClone);
        //初始化背包
        foreach(var i in BagManager.Instance.bagitem)
        {
            if (i.Value.itemType1 == (int)ITEM_TYPE.食物)
            {
                bagScroll.addItemDefault().GetComponent<ui_itemNodeNormal>().setBagData(i.Value, onclickItem);
                curbagNumDic[i.Value.id] = i.Value.num;
            }
        }
        //初始化菜谱
        foreach (var i in Config_t_Cook._data)
        {
            leftScroll.addItemDefault().GetComponent<ui_itemNodeNormal>().setCookData(i.Value, onclickPaper);
        }
        bagScroll.reCalculateHeigh();
        //初始化火力等级
        curFireLevel = 1;
        foreach (var i in threeFireLevels)
            i.initData(onclickFire);
        //初始化待处理栏位
        foreach (var i in threeWillCooks)
            i.setItemData(0, onclickWillCook);
        //初始化成品栏位
        completeCook.setItemData();

        back.onClick.AddListener(closeui);
        backbg.onClick.AddListener(closeui);

        cookBtn.onClick.AddListener(cookAction);
        cookBtn.enabled = false;
        iscooking = false;
        //详细菜谱隐藏
        messPaper.initData(closePaper);
        messPaper.gameObject.SetActive(false);
    }

    #region 点击事件


    //点击待处理食物(退还
    void onclickWillCook(ui_itemNodeNormal obj)
    {
        if (obj.getid() == 0) return;
        foreach (var i in recordChooseList)
        {
            if (i.getid() == obj.getid())
            {
                recordChooseList.Remove(i);
                curbagNumDic[obj.getid()]++;
                i.refresh();
                break;
            }
        }
        refreshWillCook();
        checkCurCookBook();
        onTagsChanged();
    }
    void onclickFire(int level)
    {
        curFireLevel = level;
        foreach (var i in threeFireLevels)
            i.setLevel(level);
        checkCurCookBook();
    }
    //点击某个格子(背包)
    void onclickItem(ui_itemNodeNormal obj)
    {
        //加过的不能点了
        if (!obj.getAllow()) return;
        if (recordChooseList.Count >= 3)
        {
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_cookFull));
            return;
        }
        recordChooseList.Add(obj);
        refreshWillCook();
        obj.setShadow(true);//置灰
        curbagNumDic[obj.getid()]--;
        obj.setNumCur(curbagNumDic[obj.getid()]);
        checkCurCookBook();
        onTagsChanged();
    }
    //点击某个菜谱
    void onclickPaper(ui_itemNodeNormal obj)
    {
        messPaper.showPaper(obj.getcookdata());
    }
    void closePaper()
    {
        messPaper.gameObject.SetActive(false);
    }

    //进行烹饪判断
    void cookAction()
    {
        if (curFinID == 0)
        {
            Debug.LogError("cook error");
            return;
        }
        iscooking = true;
        cookComplete();//+++测试
    }
    void cookComplete()
    {
        iscooking = false;
        //弹窗获得
        PanelManager.Instance.showTips3("制作完成=测试");
        PanelManager.Instance.showTips4(new List<int>() { curFinID }, "制作完成", () =>
        {
            BagManager.Instance.getItemBag(curFinID, 1, true);
            foreach (var i in recordChooseList)
            {
                i.setShadow(false);
                BagManager.Instance.deleteOneItem(i.getid(), 1);
            }
            recordChooseList.Clear();
            refreshWillCook();//清空台面
            checkCurCookBook();//刷新背包
        });
    }
    #endregion
    //刷新预制作显示
    void refreshWillCook()
    {
        for(int i=0;i< threeWillCooks.Length; i++)
        {
            if (i >= recordChooseList.Count)
            {//超出列表
                threeWillCooks[i].resetItemData(0);
            }
            else
            {
                threeWillCooks[i].resetItemData(recordChooseList[i].getid());
            }
        }
    }
    //检查当前菜谱 (只显示菜谱栏
    void checkCurCookBook()
    {
        if (recordChooseList.Count == 0)
        {
            completeCook.setItemData(0);
            curFinID = 0;
        }
        else
        {
            List<int> list = new List<int>();
            foreach (var i in recordChooseList)
                list.Add(i.getid());
            curFinID = calculateTool.cookCalcu(list, curFireLevel);
            completeCook.setItemData(curFinID);
        }

    }
    //栏位产生变动了（判断可点击烹饪
    void onTagsChanged()
    {
        cookBtn.enabled = recordChooseList.Count > 0;
    }
    void closeui()
    {
        if (iscooking) return;
        //刷新header
        EventAction.Instance.TriggerAction(eventType.resetHeaderBottom);
        PanelManager.Instance.DisposePanel2();
    }
}
