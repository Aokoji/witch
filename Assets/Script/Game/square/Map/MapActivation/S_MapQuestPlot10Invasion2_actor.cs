using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_MapQuestPlot10Invasion2_actor : S_MapQuestActivationBase
{
    public override void checkMapOpenRefresh()
    {
        if (PlayerManager.Instance.getMainIndex() >= 37 && PlayerManager.Instance.getMainIndex() <= 39)
        {
            gameObject.SetActive(true);
        }
        else
            gameObject.SetActive(false);
    }

    public override bool talkFAction()
    {
        if (PlayerManager.Instance.getMainIndex() == 38)
        {
            PlotManager.Instance.startShortPlot(ConfigConst.talkID_PlotInvasionFinish, () =>
            {
                QuestManager.Instance.questMainSubmit();
            });
        }
        if (PlayerManager.Instance.getMainIndex() == 39)
        {
            PlotManager.Instance.startShortPlot(ConfigConst.talkID_PlotInvasionTalk, null);
        }
        return false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            TalkActionManager.Instance.setSpecialActive(this);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            TalkActionManager.Instance.unsetSpecialActive();
        }
    }

}
