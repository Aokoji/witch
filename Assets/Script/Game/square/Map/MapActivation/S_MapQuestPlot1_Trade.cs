using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

//商队特殊显示
public class S_MapQuestPlot1_Trade : S_MapQuestActivationBase
{//设置商队显示
    public GameObject testImg;
    public GameObject keybar;
    int days;
    protected override void initDataRewrite()
    {
        testImg.SetActive(false);
        keybar.SetActive(false);
    }
    public override void startActive()
    {
        gameObject.SetActive(true);
        testImg.SetActive(true);
    }

    public override void checkMapOpenRefresh()
    {
        days = PlayerManager.Instance.GetDays();
        int aa = PlayerManager.Instance.GetPlayerData().isOpenPlot1Trade;
        if (aa != 0 && PlayerManager.Instance.GetPlayerData().isOpenPlot1Trade <= days)
        {
            startActive();
        }
        else
            gameObject.SetActive(false);
    }
    //交互产生
    public override bool talkFAction()
    {
        if (PlayerManager.Instance.getMainIndex() == 20)
        {//质问剧情
            PlotManager.Instance.startShortPlot(ConfigConst.talkID_PlotTrade_finalTalk, () =>
            {
                QuestManager.Instance.questMainSubmit();
            });
            return false; 
        }

        //普通商店
        int pid = ConfigConst.talkID_PlotTrade_moreTalk;
        if (!PlayerManager.Instance.GetPlayerData().isPlot_TradeTalk)
        {//判断首次谈话
            PlayerManager.Instance.GetPlayerData().isPlot_TradeTalk = true;
            pid = ConfigConst.talkID_PlotTrade_firstTalk;
            PanelManager.Instance.OpenPanel(E_UIPrefab.ShopPlotTrade1);
        }
        PlotManager.Instance.startShortPlot(pid, () =>
        {
            //打开商店
            PanelManager.Instance.OpenPanel(E_UIPrefab.ShopPlotTrade1);
        });
        return false;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        keybar.SetActive(true);
        TalkActionManager.Instance.setSpecialActive(this);
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        keybar.SetActive(false);
        TalkActionManager.Instance.unsetSpecialActive();
    }
}
