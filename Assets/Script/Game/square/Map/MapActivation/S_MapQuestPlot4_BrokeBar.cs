using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_MapQuestPlot4_BrokeBar : S_MapQuestActivationBase
{
    public GameObject oldbar;
    public GameObject brokebar;
    public GameObject rebuildbar;

    bool isneedPlot;    //任务未到25

    public override void checkMapOpenRefresh()
    {
        gameObject.SetActive(true);
        oldbar.SetActive(false);
        brokebar.SetActive(false);
        rebuildbar.SetActive(false);
        isneedPlot = false;
        var pdata = PlayerManager.Instance.GetPlayerData();
        if(pdata.plot_brokeBarDay>0 && pdata.plot_brokeBarDay <= pdata.days)
        {//破损
            brokebar.SetActive(true);
            if (!isneedPlot && pdata.mainQuestID == 24)
                isneedPlot = true;
        }
        else
        {
            if (!pdata.plot_isBarRecover)
                oldbar.SetActive(true);
            else
                rebuildbar.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            if (isneedPlot)
            {//推进剧情
                PlotManager.Instance.startShortPlot(ConfigConst.talkID_PlotBarBroke, () =>
                {
                    QuestManager.Instance.takeMainQuest();
                    isneedPlot = false;
                });
            }
        }
    }
}
