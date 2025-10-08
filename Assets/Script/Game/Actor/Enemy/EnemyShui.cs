using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShui : EnemyBase
{
    public GameObject skillLineObj; //射线技能
    public GameObject linePointlight;   //作用目标的特效
    public GameObject recoverPar;
    public HitBox atkLine;

    bool islineing; //正在射线
    Vector3 lineFindPos;    //射线最后定位点
    bool isSkillLine;   //射线
    bool isSkillRecover;    //恢复
    t_Bullet bdata;
    bool firstAtk;  //是否第一次攻击

    float linegap = 6.25f;
    public override void initData(int id)
    {
        base.initData(id);
        isSkillLine = true;
        isSkillRecover = true;
        bdata = Config_t_Bullet.getOne(5);
        firstAtk = false;
        atkLine.initData(5);
        skillLineObj.SetActive(false);
        recoverPar.SetActive(false);
    }
    protected override void normalMoveTo()
    {
        targetvec = (targetPos - transform.position).normalized;
        transform.Translate(targetvec * getSpeed());
    }
    protected override void onfiexupdate()
    {
        //更新射线
        if (islineing)
        {
            targetPos = PlayerManager.Instance.getPlayPos();
            lineFindPos += (targetPos - lineFindPos).normalized * Time.fixedDeltaTime*2;
            linePointlight.transform.position = lineFindPos;
            var dir = lineFindPos - transform.position;
            atkLine.transform.localScale = new Vector3(dir.magnitude * linegap, 1, 1);
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            atkLine.transform.rotation = Quaternion.Euler(0, 0, angle - 180);
        }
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

        if (islineing)
        {
            islineing = false;
            skillLineObj.gameObject.SetActive(false);
        }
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
        //攻击
        base.actattack();
        targetvec = (targetPos - transform.position).normalized;
        body.transform.localScale = new Vector3(targetvec.x > 0 ? -1 : 1, 1, 1);
        //分析触发方式
        if (!firstAtk)
        {
            firstAtk = true;
            atkSkill1();
            return;
        }
        if(curhp<=_data.hp/2 && isSkillRecover)
        {//优先判断血
            atkSkill3();
            return;
        }
        if (isSkillLine)
        {
            atkSkill2();
            return;
        }
        atkSkill1();
    }
    void atkSkill1()//子弹
    {
        AnimationTool.playAnimator3(body, _data.animname + "_atk", () =>
        {
            resetState();
        }, () =>
        {
            var obj = PoolManager.Instance.CreateObj("ui/particle/", "bullet_e_ice").GetComponent<BulletBase>();
            obj.initAndStart(bdata, transform.position, targetvec);
        });
    }
    void atkSkill2()//射线
    {
        AnimationTool.playAnimator3(body, _data.animname + "_atk2", () =>
        {
            skillLineObj.SetActive(false);
            islineing = false;
            resetState();
        }, () =>
        {
            isSkillLine = false;
            RunSingel.Instance.laterDo(15, () => { isSkillLine = true; });
            islineing = true;
            targetPos = PlayerManager.Instance.getPlayPos();
            var dir = targetPos - transform.position;
            //判断射线距离
            if (dir.magnitude >= 4)
                lineFindPos = transform.position + dir.normalized * 4;
            else
                lineFindPos = targetPos;
            atkLine.transform.localScale = new Vector3(dir.magnitude * linegap, 1, 1);
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            atkLine.transform.rotation = Quaternion.Euler(0, 0, angle - 180);
            linePointlight.transform.position = lineFindPos;
            skillLineObj.SetActive(true);
        });
    }
    void atkSkill3()//回血
    {
        AnimationTool.playAnimator3(body, _data.animname + "_atk3", () =>
        {
            resetState();
        }, () =>
        {
            //播出粒子
            isSkillRecover = false;
            RunSingel.Instance.laterDo(6, () => { isSkillRecover = true; });
            recoverPar.SetActive(true);
            curhp += 10;    //回血  需要修改值
            line.setlength(Mathf.Max(0, (float)curhp / _data.hp));
            RunSingel.Instance.laterDo(1.5f, () => { recoverPar.SetActive(false); });
        });
    }

    protected override void resetState()
    {
        base.resetState();
        playanim(_data.animname + "_idle");
    }
    protected override void actjingjie()
    {
        base.actjingjie();
        targetvec = (targetPos - transform.position).normalized;
        body.transform.localScale = new Vector3(targetvec.x > 0 ? -1 : 1, 1, 1);
        resetState();
    }
}
