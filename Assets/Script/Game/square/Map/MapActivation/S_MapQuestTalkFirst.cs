using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_MapQuestTalkFirst : S_MapQuestActivationBase
{
    public GameObject prefab1_cunzhang;
    public GameObject prefab1_tiejiang;
    public GameObject prefab1_lieren;
    public GameObject prefab1_qiaomen;  //敲门npc
    public override void checkMapOpenRefresh()
    {
        prefab1_cunzhang.SetActive(false);
        prefab1_tiejiang.SetActive(false);
        prefab1_lieren.SetActive(false);
        prefab1_qiaomen.SetActive(false);
        gameObject.SetActive(true);
        var data = PlayerManager.Instance.GetPlayerData();

        //围栏结束，开始修桥
        if (data.mainQuestID == 29 && data.ismainComplete)
        {
            data.plot_brokeBarDay = 0;
            data.plot_isBarRecover = true;
            //显示村长++
            prefab1_cunzhang.SetActive(true);
            PlotManager.Instance.startShortPlot(ConfigConst.talkID_PlotRecoverBridge, () =>
            {
                prefab1_cunzhang.SetActive(false);
            });
            QuestManager.Instance.takeMainQuest();
        } 
        if(data.plot_recoverBridgeDay>0 && data.plot_recoverBridgeDay == data.days)
        {
            data.plot_recoverBridgeDay = 0;
            prefab1_tiejiang.SetActive(true);
            PlotManager.Instance.startShortPlot(ConfigConst.talkID_PlotRecoverBridge_Ironcomplete, () =>
            {
                prefab1_tiejiang.SetActive(false);
            });
            QuestManager.Instance.takeMainQuest();
        }
        if (data.plot_buildHunterHouseDay > 0 && data.plot_buildHunterHouseDay == data.days)
        {
            data.plot_buildHunterHouseDay = 0;
            prefab1_lieren.SetActive(true);
            PlotManager.Instance.startShortPlot(ConfigConst.talkID_PlotHunterVisit, () =>
            {
                prefab1_lieren.SetActive(false);
                BagManager.Instance.getItemBag(278, 3, true, true);
            });
            QuestManager.Instance.takeMainQuest();
        }
        if (data.plot_isnightCokDoor)
        {
            data.plot_isnightCokDoor = false;
            prefab1_qiaomen.SetActive(true);
            MapManager.Instance.setMapLock();
            PlotManager.Instance.startShortPlot(ConfigConst.talkID_PlotInvasion, () =>
            {
                prefab1_qiaomen.SetActive(false);
            });
            QuestManager.Instance.takeMainQuest();
        }
    }

}
