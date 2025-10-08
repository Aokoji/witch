using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class BulletBase : PoolBase
{
    public Action arriveAction;

    protected Vector3 direct;
    protected Vector3 startPos;
    protected t_Bullet _data;
    protected bool isactive;
    protected int finalHit;

    protected string boompath = "ui/particle/";
    protected int extrahit;
    public string getname() { return _data.sname; }
    public virtual void initAndStart(t_Bullet dat,Vector2 pos,Vector2 dir,Action arraction=null)
    {
        arriveAction = arraction;
        _data = dat;
        startPos = pos;
        direct = dir;
        isactive = true;
        finalHit = dat.hit;
        gameObject.SetActive(true);
    }
    public void initAndStartFromPlayer(t_Bullet dat, Vector2 pos, Vector2 dir, Action arraction = null)
    {
        initAndStart(dat, pos, dir, arraction);
        var curData = PlayerManager.Instance.GetPlayerData();
        //分析属性和增幅
        switch (dat.bprop)
        {
            case (int)BULLET_PROP.fire:
                finalHit = finalHit + curData.p_damAllNum + curData.p_damFireNum;finalHit = finalHit * (curData.p_damageFire + 100) / 100;
                break;
            case (int)BULLET_PROP.ice:
                finalHit = finalHit + curData.p_damAllNum + curData.p_damIceNum; finalHit = finalHit * (curData.p_damageIce + 100) / 100;
                break;
            case (int)BULLET_PROP.light:
                finalHit = finalHit + curData.p_damAllNum + curData.p_damThunderNum; finalHit = finalHit * (curData.p_damageThunder + 100) / 100;
                break;
        }
    }
    public override void moving()
    {
        if (!isactive) return;
        if(_data.btpye==2)//方向发射
            flyMoving();
    }
    public virtual void flyMoving()
    {
        transform.Translate(direct * _data.flyspeed / 200,Space.World);     //飞行速度
        if (Vector3.Distance(transform.position, startPos) > _data.flylength)     //弹道消失距离
            arriveTarget();
    }
    protected virtual void arriveBoom() 
    {//到达爆炸，创建爆炸，触发到达方法

    }
    protected virtual void arriveTarget() { }
}
