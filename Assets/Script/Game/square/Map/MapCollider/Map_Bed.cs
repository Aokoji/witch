using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Map_Bed : Map_Connect
{
    public override void setConnect()
    {
        base.setConnect();
        var dat = PlayerManager.Instance.GetPlayerData();
        //剧情事件处理
        if (dat.mainQuestID == 7)
        {
            PanelManager.Instance.showTips3("村长还在等着你");
            return;
        }
        if (dat.mainQuestID == 8)
        {
            PanelManager.Instance.showTips3("托宾还没有找到");
            return;
        }
        if (dat.mainQuestID == 9)
        {
            PanelManager.Instance.showTips3("村长还在等着你回复");
            return;
        }
        //if (dat.mainQuestID == 36 && dat.plot_wolfInvasionDay>0 && dat.plot_wolfInvasionDay <= dat.days && BoxManager.Instance.getTimeNow().x >= 21)
        if (dat.mainQuestID == 36 && dat.plot_wolfInvasionDay>0 && dat.plot_wolfInvasionDay <= dat.days)
        {//任务要求10点以后
            PlotManager.Instance.startShortPlot(ConfigConst.talkID_PlotInvasionDoor, null);
            dat.plot_isnightCokDoor = true;
            dat.plot_wolfInvasionDay = 0;
            return;
        } //入侵
        if (dat.plot_isnightCokDoor)
        {
            PanelManager.Instance.showTips3("有人在敲门");
            return;
        }
        if (dat.mainQuestID == 37)
        {
            PanelManager.Instance.showTips3("先解决村子里的事情吧");
            return;
        }
        //弹窗
        PanelManager.Instance.showTips2("确定要睡觉到第二天吗？", "会在睡觉时自动存档", () =>
        {
            //睡觉存档
            GameManager.Instance.saveGame();
            //当天结算？+++

            BoxManager.Instance.getTimesys().startNewDay(); //时间重算要在事件之前，因为事件方法要根据时间重算东西
            EventAction.Instance.TriggerAction(eventType.newDay);
        });
    }
}
