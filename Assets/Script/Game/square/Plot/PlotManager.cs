using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;
using System;
using UnityEditor.Timeline.Actions;

public class PlotManager : CSingel<PlotManager>
{
    //以下三个单位全为创建出来的场景道具
    Dictionary<int, PlotActBase> plotnpc;
    PlotCamera camera;

    public bool isploting;
    public void init()
    {
        plotnpc = new Dictionary<int, PlotActBase>();
        EventAction.Instance.AddEventGather<int,int>(eventType.changeMap_II, CheckMainPlot);
        EventAction.Instance.AddEventGather(eventType.gameLoadSuccess, gameStartPlot);
    }

    void gameStartPlot()
    {
        if (PlayerManager.Instance.GetPlayerData().days == 1)
        {
            //触发剧情(特殊） 入场剧情
            if (GameManager.isJumpPlot)
                endcustomPlotNextMain();
            else
                startNewPlot(1);
            BagManager.Instance.getItemBag(4,1);    //获得手杖和食物
            BagManager.Instance.getItemBag(264,5);
        }
    }

    //检查剧情触发
    void CheckMainPlot(int map,int direct)
    {
        //1--2main假设当到达第2天触发剧情

        //2-3

    }

    //**开始plot    长剧情
    public void startNewPlot(int id)//main 的id
    {
        isploting = true;
        EventAction.Instance.TriggerAction(eventType.controlClose);
        PanelManager.Instance.showFade(() =>
        {
            var curplotMain = Config_t_PlotMain.getOne(id);
            if(curplotMain.isclearNpc)
                EventAction.Instance.TriggerAction(eventType.plotStartClear);
            else//无场景   //隐藏当前npc，暂停时间，镜头
                EventAction.Instance.TriggerAction(eventType.plotStartNormal);
            PlayerManager.Instance.getPlayerEntity().gameObject.SetActive(false);
            var obj = AssetManager.loadAsset<GameObject>("ui/game/plot/plotScenePrefab"+id);
            var t = UnityEngine.Object.Instantiate(obj);
            t.transform.SetParent(BoxManager.Instance.getMapRank(), false);
            t.transform.localScale = Vector3.one;
            playingPlot = t.GetComponent<PlotSingleBase>();
            playingPlot.startPlot(id, endcustomPlotNextMain);
        },2);
    }
    //**普通剧情
    public void startShortPlot(int plotid,Action callback)
    {
        plotenter();
        PanelManager.Instance.showPlotPanel(Config_t_Plot.getOne(plotid), () =>
        {
            plotresetAction();
            callback?.Invoke();
        });
    }
    //**对话剧情，开始进行选择
    public void startEasyTalkNpcAction(int npcid)
    {//交给panel后脱离控制，只回调reset方法
        plotenter();
        NpcManager.Instance.talkwithNpc(npcid);
        PanelManager.Instance.startNormalTalkAction(npcid, plotresetAction);
    }
    public void startShopChoose_Iron() //铁匠铺商店对话（特殊
    {
        plotenter();
        PanelManager.Instance.startShopTalk_Iron();
    }



    void plotenter()
    {//进入plot
        isploting = true;
        EventAction.Instance.TriggerAction(eventType.controlClose);
        EventAction.Instance.TriggerAction(eventType.plotTalk);
    }
    
    void plotresetAction()
    {//解放plot
        isploting = false;
        PlayerManager.Instance.getPlayerEntity().gameObject.SetActive(true);
        EventAction.Instance.TriggerAction(eventType.plotComplete);
        EventAction.Instance.TriggerAction(eventType.controlOpen);
    }



    #region 详写剧情
    PlotSingleBase playingPlot;
    //普通过任务
    void endcustomPlotNextMain()
    {
        plotresetAction();
        //新任务
        QuestManager.Instance.takeMainQuest();
    }
    #endregion
}
