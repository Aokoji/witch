using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_MapQuestPlot5_Toys : S_MapQuestActivationBase
{
    public GameObject toysObj;
    public GameObject normalwalks;  //脚印


    public override void checkMapOpenRefresh()
    {
        var pmain = PlayerManager.Instance.getMainIndex();
        //寻找玩偶
        toysObj.SetActive(pmain == 25 || pmain == 26);  //玩具
        normalwalks.SetActive(pmain >= 25 && pmain <= 29);  //任务周期
        gameObject.SetActive(true);
    }

    public override bool talkFAction()
    {
        if (PlayerManager.Instance.getMainIndex() == 25)
        {//未完成任务
            PlotManager.Instance.startShortPlot(102, null);
            return false;
        }
        PlotManager.Instance.startShortPlot(101, () =>
        {
            toysObj.SetActive(false);
            QuestManager.Instance.questMainSubmit();
        });
        return true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            if(toysObj.activeSelf)
                TalkActionManager.Instance.setSpecialActive(this);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            if(toysObj.activeSelf)
                TalkActionManager.Instance.unsetSpecialActive();
        }
    }
}
