using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//猫头鹰   (它在就说明有事）
public class S_MapSpecial_Owl : S_MapQuestActivationBase
{
    public GameObject fkey;     //交互按钮
    public GameObject tip_A;    //叹号

    List<int> plist;

    public override void checkMapOpenRefresh()
    {
        fkey.SetActive(false);
        tip_A.SetActive(false);
        gameObject.SetActive(false);

        plist = PlayerManager.Instance.GetPlayerData().owlRate;
        if (plist.Count > 0)
            gameObject.SetActive(true);
    }

    public override bool talkFAction()
    {
        PlotManager.Instance.startShortPlot(getTalkID(), finishTalk);
        return false;
    }

    int getTalkID()
    {
        switch (plist[0])
        {
            case 0:return 10;   //第一次对话（告知身份
            case 1:return 10;  //给与魔石
            case 2:return 10; //告知升级需要声望
            case 3:return 10; //告知升级条件
            case 4:return 10; //告知后检测状态（多状态）  
        }
        return 0;
    }
    void finishTalk()
    {//完成一次对话
        switch (plist[0])
        {
            case 0: talkremove();break;
            case 1: talkremove();
                //获得魔石**
                int gid = GameManager.Instance.getconfig_questGUID();
                PlayerManager.Instance.takenQuest(new QuestData(gid, 28), true);
                break;
            case 2: talkremove();break;
            case 3: 
                plist.RemoveAt(0); 
                plist.Add(4); break;
        }
    }

    void playfly()
    {//飞走动画
        gameObject.SetActive(false);
    }
    void talkremove()
    {//完成对话需要删除
        plist.RemoveAt(0);
        if (plist.Count == 0)
            playfly();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            fkey.SetActive(true);
            TalkActionManager.Instance.setSpecialActive(this);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            fkey.SetActive(false);
            TalkActionManager.Instance.unsetSpecialActive();
        }
    }
}
