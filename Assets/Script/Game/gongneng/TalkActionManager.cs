using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TalkActionManager : CSingel<TalkActionManager>
{
    private List<int> IngroundActor;    //在对话范围的act
    S_MapQuestActivationBase specialActor;  //特殊f交互事件

    public void init()
    {
        IngroundActor = new List<int>();
    }

    //登录可对话
    public void setTalkActive(int id)
    {
        if(!IngroundActor.Contains(id))
        IngroundActor.Add(id);
    }
    public void unsetTalkActive(int id)
    {
        if (IngroundActor.Contains(id))
            IngroundActor.Remove(id);
    }
    //登录进特殊场景
    public void setSpecialActive(S_MapQuestActivationBase aa)
    {
        specialActor = aa;
    }
    public void unsetSpecialActive()
    {
        specialActor = null;
    }
    

    //转场清理
    public void clearTalkActive()
    {
        IngroundActor.Clear();
    }

    //F的主动交互
    public void actorTalkAction()
    {
        if (specialActor != null)
        {
            if (specialActor.talkFAction())
                specialActor = null;
            return;
        }
        //交互地图的trigger物体   优先交互connect物体
        if (!MapManager.Instance.getCurMap().touchTrigger())
        {
            //无connect物体检测其他
            if (IngroundActor.Count > 0)
            {
                //talk
                int aa = IngroundActor.First();
                PlotManager.Instance.startEasyTalkNpcAction(aa);
            }
            else
            {
                //touch地面
                PlayerManager.Instance.getPlayerEntity().useActionCheck();
            }
        }

    }
}
