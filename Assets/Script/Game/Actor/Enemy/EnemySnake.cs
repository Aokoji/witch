using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySnake : EnemyBase
{
    bool isattacking;
    public override void initData(int id)
    {
        base.initData(id);
        isattacking = false;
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
            playanim(_data.animname + "_behit", resetState);
        }
    }
    protected override void actattack()
    {
        base.actattack();
        targetvec = (targetPos - transform.position).normalized;
        body.transform.localScale = new Vector3(targetvec.x > 0 ? -1 : 1, 1, 1);

        AnimationTool.playAnimator3(body, _data.animname + "_atk", () =>
        {
            isResist = false;
            isattacking = false;
            resetState();
        }, () =>
        {
            isattacking = true;
            isResist = true;
        });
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
        if (isattacking)
            transform.Translate(targetvec * getSpeed() * 4f);
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (isattacking)
            if (collision.tag == ConfigConst.playerTag)
            {
                EventAction.Instance.TriggerAction(eventType.onHitPlayer_IV, _data.attacknum, transform.position);
            }
    }
}
