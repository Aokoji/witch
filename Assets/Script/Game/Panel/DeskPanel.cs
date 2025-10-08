using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeskPanel : PanelBase
{//撰写魔法书

    public Button back;
    public Button backbg;
    public GameObject listFatherObj;    //交互父级
    public UITool_ScrollView leftlist;  //左滑动列表
    public GameObject cloneNode;  //列表子组件

    public Button startGame;

    public Lgame_MagicCard game;

    Dictionary<int, UITEM_Desk_ScrollBar> leftBarDic;

    public override void init()
    {
        base.init();
        game.initDic();
        game.gameObject.SetActive(false);
        leftBarDic = new Dictionary<int, UITEM_Desk_ScrollBar>();
        back.onClick.AddListener(closeui);
        backbg.onClick.AddListener(closeui);
        startGame.onClick.AddListener(opengame);
        listFatherObj.SetActive(true);
        cloneNode.SetActive(false);
        leftlist.initConfig(cloneNode);
        refreshList();
    }

    List<UITEM_Desk_ScrollBar> barlist;
    void refreshList()
    {
        if (barlist != null)
            barlist.Clear();
        else
            barlist = new List<UITEM_Desk_ScrollBar>();
        leftlist.recycleAll();

        var list = PlayerManager.Instance.GetPlayerData();
        foreach(var i in list.learningMagic)
        {
            var item = leftlist.addItemDefault().GetComponent<UITEM_Desk_ScrollBar>();
            item.setData(i.x,i.y);
            item.onclick = onclickOne;
            leftBarDic.Add(i.x, item);
        }
        foreach(var i in list.learndMagic)
        {
            if (!leftBarDic.ContainsKey(i))
            {
                var item = leftlist.addItemDefault().GetComponent<UITEM_Desk_ScrollBar>();
                item.setData(i,100);
                item.onclick = onclickOne;
                leftBarDic.Add(i, item);
            }
        }
        leftlist.reCalculateHeigh();
    }

    UITEM_Desk_ScrollBar lastClick;
    void onclickOne(UITEM_Desk_ScrollBar obj)
    {
        if (lastClick != null)
        {
            if (lastClick.getID() == obj.getID()) return;
            lastClick.setNromal();
        }
        lastClick = obj;
        lastClick.setLight();
    }

    //结束传输游戏结果（拟定分级）100分制
    void opengame()
    {
        //开始之前要检查背包格子
        if (BagManager.Instance.getbagFull())
        {
            PanelManager.Instance.showTips3("背包已满，请先预留出背包空间！");
            return;
        }
        if (GameManager.istest)
        {
            bool isbook = PlayerManager.Instance.learnedDeskMagic(lastClick.getID(), 100);  //+++假定数据
            if (isbook)
            {//完成学习，得到书本
                //+++强调学习法术弹窗（特制）
                BagManager.Instance.getItemBag(lastClick.getID(), 1);
            }
            refreshList();
            PanelManager.Instance.showTips1("学习成功");
            return;
        }
        listFatherObj.SetActive(false);
        startGame.gameObject.SetActive(false);
        game.gameObject.SetActive(true);
        game.startGame(1);
    }

    void closeui()
    {
        //刷新header
        EventAction.Instance.TriggerAction(eventType.resetHeaderBottom);
        PanelManager.Instance.DisposePanel2();
    }
}
