using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class S_MapQuestPlot2_FoundTobin : S_MapQuestActivationBase
{
    public GameObject tipnode;
    public NPC_Base tobinPrefab;

    public override void checkMapOpenRefresh()
    {
        var mainindex = PlayerManager.Instance.getMainIndex();
        if ((mainindex == 7 || mainindex == 8) && !PlayerManager.Instance.GetPlayerData().isfoundTobin)
            gameObject.SetActive(true);
        else
            gameObject.SetActive(false);
    }

    public override bool talkFAction()
    {
        //触发对话
        int plotid = 10;    //正常流程
        bool questNoSubmit = PlayerManager.Instance.getMainIndex() == 7;
        if (questNoSubmit) //接任务但是没去了解的情况。
            plotid = 11;
        PlotManager.Instance.startShortPlot(plotid, () =>
        {
            gameObject.SetActive(false);
            PlayerManager.Instance.GetPlayerData().isfoundTobin = true;
            if (!questNoSubmit)
                QuestManager.Instance.questMainSubmit();
              
        });
        return true;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            tipnode.SetActive(true);
            TalkActionManager.Instance.setSpecialActive(this);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            tipnode.SetActive(false);
            TalkActionManager.Instance.unsetSpecialActive();
        }
    }
}
