using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using menupageName;

public class MenuPanel : PanelBase
{
    public ui_bagTagBar[] tipbtn; //切换栏按钮       手动赋值，要和page枚举对上号
    public Transform pageFather;

    public Button back;
    public Button backbg;

    Dictionary<pagetype, PanelChildBase> childPages;
    Dictionary<pagetype, ui_bagTagBar> tagDic;
    pagetype curPage; //当前标签页代号
    bool curplayAnim;   //手札动画用。一次性

    //根据key输入打开页
    public override void init()
    {
        base.init();
        pagetype mess = (pagetype)message[0];
        curPage = pagetype.none;
        childPages = new Dictionary<pagetype, PanelChildBase>();
        tagDic = new Dictionary<pagetype, ui_bagTagBar>();
        var pdata = PlayerManager.Instance.GetPlayerData();
        //初始化标签
        for (int i = 0; i < tipbtn.Length; i++)
        {
            if (tipbtn[i].gameObject.activeSelf)
                tipbtn[i].initData(changePage);
            tagDic.Add(tipbtn[i].btnid, tipbtn[i]);
            if ((pagetype)i == pagetype.任务 && pdata.redMainTip) //任务红点
                tipbtn[i].setNewObj();
            if (!pdata.ishaveBadge && tipbtn[i].btnid == pagetype.手札)   //手札选项
                tipbtn[i].gameObject.SetActive(false);
        }
        if (pdata.isnewOpenNotes)   //手札动画
        {
            tagDic[pagetype.手札].gameObject.SetActive(false);
            AnimationTool.playAnimation(tagDic[pagetype.手札].gameObject, "bagBarNewGet",false);
            pdata.isnewOpenNotes = false;
            curplayAnim = true;
        }
        //切换初始页
        changePage(mess);
        back.onClick.AddListener(closePanel);
        backbg.onClick.AddListener(closePanel);
    }


    void changePage(pagetype page)
    {
        if (curPage == page) return;
        if (curPage != pagetype.none && childPages.ContainsKey(curPage))
        {
            tagDic[curPage].setLight(false);
            childPages[curPage].gameObject.SetActive(false);
        }
        curPage = page;
        if (curPage == pagetype.手札 && curplayAnim)
            tagDic[curPage].setNoteHide();
        //修改标题
        tagDic[curPage].setLight(true);
        //修改界面
        if (childPages.ContainsKey(curPage))
        {
            childPages[page].reshow();
        }
        else
        {
            //打开一个新的
            var cpage = PanelManager.Instance.createNewPanel(((pagePath)curPage).ToString());
            cpage.transform.SetParent(pageFather, false);
            //储存
            var script = cpage.GetComponent<PanelChildBase>();
            childPages.Add(page, script);
            script.init(null);
        }
    }

    void closePanel()
    {
        EventAction.Instance.TriggerAction(eventType.resetHeaderBottom);
        commonClose();
    } 

}
namespace menupageName
{
    public enum pagetype
    {
        none=-1,
        背包,   //背包
        人物, //装备
        任务, //任务去掉了
        地图,   //地图
        手札,    //图鉴
        设置,       //设置
    }
    public enum pagePath
    {
        BagPanel,
        ActPanel,
        QuestPanel,
        MapPanel,
        NotesPanel,
        SettingPanel,
    }
}

