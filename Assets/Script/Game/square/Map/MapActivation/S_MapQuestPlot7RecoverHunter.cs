using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_MapQuestPlot7RecoverHunter : S_MapQuestActivationBase
{
    public override void checkMapOpenRefresh()
    {
        var data = PlayerManager.Instance.GetPlayerData();
        if (data.plot_buildHunterHouseDay > 0 && data.plot_buildHunterHouseDay > data.days)
        {//没修好
            gameObject.SetActive(true);
            //可能播动画
        }
        else
            gameObject.SetActive(false);
    }

    public override bool talkFAction()
    {
        PlotManager.Instance.startShortPlot(ConfigConst.talkID_PlotRecoverHunter, null);
        return false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
            TalkActionManager.Instance.setSpecialActive(this);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
            TalkActionManager.Instance.unsetSpecialActive();
    }

}
