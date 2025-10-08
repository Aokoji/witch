using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_MapQuestPlot3_RolanConk : S_MapQuestActivationBase
{
    public GameObject tipnode;
    public GameObject npcPrefab;
    protected override void initDataRewrite()
    {
        EventAction.Instance.AddEventGather<int,int>(eventType.timeChanged_II, timechangedCheck);
    }

    public override void checkMapOpenRefresh()
    {
        var mainindex = PlayerManager.Instance.getMainIndex();
        if (mainindex == 17)
        {
            gameObject.SetActive(true);
            sethideState(BoxManager.Instance.getTimeNow().x);
        }
        else
            gameObject.SetActive(false);
    }

    bool istrigger;
    void sethideState(int timex)
    {//进地图初始化
        istrigger = false;
        tipnode.SetActive(false);
        //npcPrefab.gameObject.SetActive(timex >= 18);
        npcPrefab.gameObject.SetActive(true);
    }
    public override bool talkFAction()
    {
        if (Vector3.Distance(gameObject.transform.position, PlayerManager.Instance.getPlayPos()) <= 1.5f)
        {
            PlotManager.Instance.startShortPlot(88, () =>
            {
                PlayerManager.Instance.GetPlayerData().isRolanCurfew = true;    //宵禁标签
                //独立剧情，对话结束更新所有npc状态，常规加载到对应场景
                MapManager.Instance.changeMapTo(52, 1);    //固定位置（罗兰卧室
                RunSingel.Instance.laterDo(1f, () =>
                {
                    PlotManager.Instance.startShortPlot(88, () =>
                    {//提交任务
                        QuestManager.Instance.questMainSubmit();
                    });
                });
                //MapManager.Instance.loadMapPlot(52, Vector3.zero);       //应该在plot统一调用，切换场景用
            });
            return true;
        }
        else
            return false;
    }
    void timechangedCheck(int hour,int clock)
    {
        if(gameObject.activeSelf && !istrigger)
        {
            sethideState(hour);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {//远距离 刷出来
        if (collision.tag == ConfigConst.playerTag)
        {
            istrigger = true;
            TalkActionManager.Instance.setSpecialActive(this);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            istrigger = false;
            sethideState(BoxManager.Instance.getTimeNow().x);
            TalkActionManager.Instance.unsetSpecialActive();
        }
    }
}
