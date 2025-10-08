using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_MapQuestActivationBase : MonoBehaviour
{
    public int specialGUID; //当前对应的激活id
    public void initData()
    {
        gameObject.SetActive(false);
        initDataRewrite();
    }
    protected virtual void initDataRewrite() { }    //内部初始化方法

    //当前新事件引发的id唤醒（必须唤醒，因为是新的任务，不需要判断是否已触发
    public virtual void startActive() { }

    //切换地图引发的id唤醒
    public virtual void checkMapOpenRefresh() { }    //刷新事件***
    public virtual void hideAction() { }
    public virtual bool talkFAction() { return false; }   //f交互事件(true会使f无效，表示当次交互成功,重复交互返回false
    public virtual bool checkCanUseItem(int row,int col,t_Item item,int specialTag=0) { return false; }  //检查item是否可用
    public virtual void useSthItem(int row, int col, t_Item item) { }   //使用
    public virtual void touchNode(int row,int col) { }
}
