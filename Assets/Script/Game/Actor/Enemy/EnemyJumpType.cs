using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;
//跳跃突进史莱姆
public class EnemyJumpType : EnemyBase
{
    float jumpgap = 0.5f;  //跳跃间隔时间
    float jumptime=1f; //跳跃耗时

    bool isattack;
    int timerid;
    public override void initData(int id)
    {
        base.initData(id);
        timerid = 0;
        isattack = false;
    }
    protected override void normalMoveTo()
    {
        targetvec = (targetPos - transform.position).normalized;
        transform.Translate(targetvec * getSpeed());
    }
    private void LateUpdate()
    {
        if (curact == aiActState.move && targetPos != Vector3.zero)
        {
            body.transform.localScale = new Vector3(targetvec.x > 0 ? -1 : 1, 1, 1);
        }
    }
    protected override void actMoveTo()
    {
        playanim(_data.animname + "_run");
    }
    protected override void arriveTarget()
    {
        base.arriveTarget();
        isattack = false;
    }

    public override void behit(int num, Vector3 from, int power = 0, bool isplayer = true)
    {
        base.behit(num, from, power, isplayer);
        line.gameObject.SetActive(true);
        curhp -= num;
        line.setlength(Mathf.Max(0, (float)curhp / _data.hp));
        //被击动画
        if(curhp<=0 || !isResist)
        {
            if (timerid != 0)
                RunSingel.Instance.stopLoop(timerid);
            timerid = 0;
        }
        if (curhp <= 0)
        {
            curhp = 0;
            isattack = false;
            curact = aiActState.dead;
            playanim(_data.animname + "_behit", dead);
        }
        else
        {
            if (!isResist)
            {
                body.transform.localScale = new Vector3(targetvec.x > 0 ? -1 : 1, 1, 1);
                playanim(_data.animname + "_behit");
                RunSingel.Instance.laterDo(hittimebase + hittimeextra * (power - 1), resetState);
            }
        }
    }
    protected override void actattack()
    {
        base.actattack();
        targetvec = (targetPos - transform.position).normalized;
        body.transform.localScale = new Vector3(targetvec.x > 0 ? -1 : 1, 1, 1);
        playanim(_data.animname + "_atk", () =>
        {
            isResist = false;
            resetState();
        });
        timerid = RunSingel.Instance.laterDo(jumptime, () =>
        {
            isResist = true;
            isattack = true;
            timerid = RunSingel.Instance.laterDo(jumpgap, () => { 
                isattack = false;
                isResist = false;
                timerid = 0;
            });
        });
    }
    protected override void resetState()
    {
        base.resetState();
        playanim(_data.animname + "_idle");
    }
    protected override void onfiexupdate()
    {
        if (isattack)
            transform.Translate(targetvec * getSpeed() * 6);
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(isattack)
            if (collision.tag == ConfigConst.playerTag)
            {
                EventAction.Instance.TriggerAction(eventType.onHitPlayer_IV, _data.attacknum,transform.position);
            }
    }
}
