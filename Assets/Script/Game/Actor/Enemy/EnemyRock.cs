using customEvent;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class EnemyRock : EnemyBase
{
    t_Bullet bdata;
    bool isroolAtk;
    public override void initData(int id)
    {
        base.initData(id);
        bdata = Config_t_Bullet.getOne(7);
        isroolAtk = false;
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
    public override void behit(int num, Vector3 from, int power = 0, bool isplayer = true)
    {
        if (isgod) return;
        base.behit(num, from, power, isplayer);
        line.gameObject.SetActive(true);
        curhp -= num;
        line.setlength(Mathf.Max(0, (float)curhp / _data.hp));
        if (curhp <= 0)
        {
            curhp = 0;
            curact = aiActState.dead;
            playanim(_data.animname + "_behit", dead);
        }
        else
        {
            if(!isResist)
                playanim(_data.animname + "_behit", resetState);
        }
    }
    protected override void actattack()
    {
        base.actattack();
        var des = targetPos - transform.position;
        targetvec = des.normalized;
        body.transform.localScale = new Vector3(targetvec.x > 0 ? -1 : 1, 1, 1);
        if (des.magnitude <= 3.5f)
        {//滚动
            AnimationTool.playAnimator3(body, _data.animname + "_atk", () =>
            {
                isResist = false;
                isroolAtk = false;
                resetState();
            }, () =>
            {
                isroolAtk = true;
                isResist = true;
            });
        }
        else
        {//石头投掷
            AnimationTool.playAnimator3(body, _data.animname + "_atk2", () =>
            {
                resetState();
            }, () =>
            {
                var obj = PoolManager.Instance.CreateObj("ui/particle/", "bullet_e_rock").GetComponent<BulletBase>();
                obj.initAndStart(bdata, transform.position, targetvec);
            });
        }
    }
    protected override void arriveTarget()
    {
        base.arriveTarget();
        targetPos = Vector3.zero;
    }
    protected override void resetState()
    {
        base.resetState();
        playanim(_data.animname + "_idle");
    }

    protected override void onfiexupdate()
    {
        if (isroolAtk)
            transform.Translate(targetvec * getSpeed() * 3.5f);
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (isroolAtk)
            if (collision.tag == ConfigConst.playerTag)
            {
                EventAction.Instance.TriggerAction(eventType.onHitPlayer_IV, _data.attacknum, transform.position);
            }
    }
}
