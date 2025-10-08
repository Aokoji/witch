using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Tilemaps;
using UnityEngine;

public class Map_Door : Map_Connect
{
    public int jumpMap; //跳转目标地图
    public int jumpPos;

    public bool forceEnter;
    public float closeTime;//开关门时间

    public override void setConnect()
    {
        base.setConnect();
        if (!forceEnter)
        {
            if (checkSpeicalAction()) return;   //检查特殊情况
            if (!checkPlayerAtHome())   //检查在家否
            {
                PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_houseNoMan));
                return;
            }
            //正常情况时间判定
            Vector2Int ntime = BoxManager.Instance.getTimeNow();
            float t = ntime.x;
            if (ntime.y > 0) t += 0.5f;
            if (t >= closeTime)
            {//超时
                PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_houseClose));
                return;
            }
        }
        EventAction.Instance.TriggerAction(eventType.controlClose);
        MapManager.Instance.changeMapTo(jumpMap, jumpPos);
    }

    //门自行判断特殊交互情况   无事则输出false
    bool checkSpeicalAction()
    {
        int pmainID = PlayerManager.Instance.GetPlayerData().mainQuestID;
        var pdata = PlayerManager.Instance.GetPlayerData();
        if (pmainID < 2 && jumpMap==55)
        {//主线花店锁门
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_houseNoMan));
            return true;
        }
        if(pmainID ==17 && PlayerManager.Instance.GetPlayerData().isRolanCurfew)
        {//主线酒馆宵禁
            PlotManager.Instance.startShortPlot(ConfigConst.talkID_Plotjiuba_curfew, null);
            return true;
        }
        return false;
    }
    //检查是否在家
    bool checkPlayerAtHome()
    {
        return NpcManager.Instance.getNpcAtHome(jumpMap);
    }
}
