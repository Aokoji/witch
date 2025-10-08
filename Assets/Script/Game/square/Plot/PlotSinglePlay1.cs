using customEvent;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlotSinglePlay1 : PlotSingleBase
{
    public override void startPlot(int mainid,Action endback)
    {
        base.startPlot(mainid, endback);

        //plotEndPlay();
        rank = 1;
    }
    int rank;
    int plot2id = 49;

    protected override void plotCustomEndPlay()
    {
        if (rank == 1)
        {
            rank = 2;
            PanelManager.Instance.showBlackLoadPanel(ConfigConst.tip_plotFrontShowTimeLater, 1.5f, load2plot, load2success);
            PanelManager.Instance.hidePlot();
        }
        else if (rank == 2)
        {
            plotEndPlay();
        }
    }
    void load2plot()
    {
        loadmap(1002);
        foreach (var i in npcDic)
            i.Value.gameObject.SetActive(false);
        npcDic[16].gameObject.SetActive(true);
        npcDic[24].gameObject.SetActive(true);
        npcDic[24].setDirect(3);
        npcDic[24].transform.position = new Vector3(-6, 1, 0);
        npcDic[16].setDirect(2);
        npcDic[16].transform.position = new Vector3(-2.5f, 1, 0);
    }
    void load2success()
    {
        pointID = plot2id;
        rollPlot();
    }

}
