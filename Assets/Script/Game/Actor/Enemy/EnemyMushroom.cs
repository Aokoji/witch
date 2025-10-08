using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class EnemyMushroom : EnemyBase
{
    public E_AttackLong atkObj;
    public override void initData(int id)
    {
        base.initData(id);
        atkObj.initData();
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
        base.behit(num, from, power, isplayer);
        line.gameObject.SetActive(true);
        curhp -= num;
        line.setlength(Mathf.Max(0, (float)curhp / _data.hp));
        //被击动画
        atkObj.shutAction();
        RunSingel.Instance.laterDo(hittimebase + hittimeextra * (power - 1), resetState);
        if (curhp <= 0)
        {
            curhp = 0;
            curact = aiActState.dead;
            playanim(_data.animname + "_behit", dead);
        }
        else
        {
            if (from.x > 0)
                body.transform.localScale = new Vector3(-1, 1, 1);
            else
                body.transform.localScale = Vector3.one;
            playanim(_data.animname + "_behit");
            RunSingel.Instance.laterDo(hittimebase + hittimeextra * (power - 1), resetState);
        }
    }
    protected override void actattack()
    {
        string extraName = "_atk";
        float xgap = Mathf.Abs(PlayerManager.Instance.getPlayPos().x - transform.position.x);
        float ygap = PlayerManager.Instance.getPlayPos().y - transform.position.y;
        if (xgap < Mathf.Abs(ygap))
            extraName = "_atk" + (ygap > 0 ? "3" : "2");
        playanim(_data.animname + extraName, () =>
        {
            atkObj.transform.eulerAngles = new Vector3(0, 0, getDirect() * -90);
            atkObj.doAttack(_data, attackOver);
        });

        //准备突刺
        //RunSingel.Instance.laterDo(0.8f - (_data.atkS - 1) * 0.1f, resetState);   //后摇  攻速快后摇快
    }

    protected override void setRoundRandom()
    {
        if (iswaitting) return;
        if (targetPos == Vector3.zero)
        {
            targetPos = bornPos;
            curact = aiActState.move;
            actMoveTo();
        }
        else
        {
            if (Vector3.Distance(targetPos, transform.position) < 0.1f)
            {
                transform.position = bornPos;
                targetPos = Vector3.zero;
                iswaitting = true;
                arriveTarget();
                resetState();
                playanim(_data.animname + "_idle");
            }
        }
    }
    void attackOver()
    {
        atkObj.shutAction();
        resetState();
    }
}
