using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolBase : UIBase
{
    public Action<PoolBase> destroyBackAction;
    //掉落物回收
    public virtual void setItem(int id,bool isdrop) { } //设置为item物品
    public Action<PoolBase> onEnterplayer;
    public Action<PoolBase> onExitplayer;
    public virtual void allowFly() { }
    //-----------------

    public virtual void moving()
    {
        //if (movelock) return;
    }

    public virtual void onBack() { }
}
