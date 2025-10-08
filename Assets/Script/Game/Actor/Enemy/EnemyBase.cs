using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using customEvent;

public class EnemyBase : MonoBehaviour
{
    public int gid;
    public GameObject body;
    public LineLooping line;
    public Action ondestory;    //map创建处归还监听
    public PopoTagCtrl popo;

    protected int curhp;
    protected string sname; //资源名
    protected Vector3 targetPos = Vector3.zero; //目标点
    protected Vector2 targetvec;      // 目标方向

    protected float hittimeextra = 0.02f;
    protected float hittimebase = 0.12f;    //被击时间
    protected bool ishittingMove;   //击退距离

    protected bool iswaitting;      //idle等待
    protected Vector3 hitDirect;

    protected bool isResist;    //抵抗状态（霸体
    protected bool isgod;// 被击无敌帧
    protected bool hasAttacked; //发动攻击后不在有警戒状态。

    //记录被击距离
    float hitpower;

    System.Random rand = new System.Random();
    aistate curstate;   //行为基准
    protected aiActState curact;  //当前动作

    protected bool getfoundstate() { return curstate == aistate.found; }    //获取是否found状态

    protected t_Enemy _data;
    public t_Enemy getData() { return _data; }
    public virtual void initData(int id) {
        curstate = aistate.none;
        curact = aiActState.idle;
        fuzhuvec = new Vector3();
        iswaitting = false;
        isResist = false;
        _data = Config_t_Enemy.getOne(id);
        curhp = _data.hp;
        line.setlength(1);
        line.gameObject.SetActive(false);
        popo.gameObject.SetActive(false);
        hasAttacked = false;
    }
    public void setPosAndBron(Vector3 pos)
    {
        bornPos = pos;
        transform.position = bornPos;
    }
    //被击时间受动画控制，但位移距离由参数控制
    public virtual void behit(int num, Vector3 from, int power = 0, bool isplayer = true){
        hitpower = 12 - (power - 1) * 1.6f;
        if(!isResist)
            curact = aiActState.behit;
        targetPos=Vector3.zero;
        hitDirect = (transform.position - from).normalized;
        if (isplayer) curstate = aistate.heat;
        isgod = true;
        RunSingel.Instance.laterDo(0.4f, () => { isgod = false; });
        //只设置了状态   被击位移和动画根据修改hitting执行  在update里
        ishittingMove = true;
        RunSingel.Instance.laterDo(hittimebase + hittimeextra * (power - 1), () => { ishittingMove = false; });
        var hitfrom = from - transform.position;
        if (hitfrom.x > 0)
            body.transform.localScale = new Vector3(-1, 1, 1);
        else
            body.transform.localScale = Vector3.one;
    }
    protected virtual void actjingjie() { } //警戒
    protected virtual void actfound() { }   //追击
    protected virtual void actattack() { }   //攻击
    protected virtual void dead() {
        //播死亡动画+++
        playanim(_data.animname + "_dead", () =>
        {
            ondestory?.Invoke();
            gameObject.SetActive(false);
        });
        //击杀事件
        EventAction.Instance.TriggerAction<int>(eventType.all_KillEnemyAction_I, _data.id);
        //产生掉落
        //test 1 2
        List<int> result = new List<int>();
        result.Add(1);
        //result.Add(2);
        foreach (var i in result)
        {
            bool res = BagManager.Instance.getItemBag(i, 1, true);
            var obj = PoolManager.Instance.CreateObj("ui/particle/", "moveGift");
            obj.transform.position = transform.position;
            obj.destroyBackAction = deadArrivePlayer;
            // res成功  或失败放置
            obj.setItem(i, !res);     //要管切图回收，暂且先空着
        }
    }
    void deadArrivePlayer(PoolBase obj)
    {
        PoolManager.Instance.BackObj("moveGift", obj);
    }
    protected virtual void resetState() { 
        curact = aiActState.idle;
    }
    protected virtual void actMoveTo() { }  //设置好目标 开始移动
    protected virtual void actIdle() { }
    protected virtual void arriveTarget() { }
                                            //基础移动指令
    protected virtual void normalMoveTo()
    {
        transform.Translate((targetPos - transform.position).normalized *_data.movespeed/20);
    }
    protected virtual void specialMoveTo() { }
    protected virtual void onupdate() { }
    protected virtual void onfiexupdate() { }

    protected Vector3 bornPos;


    private void Update()
    {
        checkIngPlayer();
        onupdate();
    }
    private void FixedUpdate()
    {
        moving();
        onfiexupdate();
    }
    void moving()
    {
        if (ishittingMove) hittingmove();
        else
        {
            if (curact == aiActState.move && targetPos !=Vector3.zero)
            {
                normalMoveTo();
                specialMoveTo();
            }
        }
    }

    float lengthP;
    float length_ex;    //辅助测距参数
    //判断行为逻辑状态
    void checkIngPlayer()
    {
        if (curact == aiActState.behit || curact == aiActState.attack || curact==aiActState.dead) return;  //两个不可打断状态
        lengthP = Vector3.Distance(PlayerManager.Instance.getPlayPos(), transform.position);
        //矫正状态
        if (curstate == aistate.heat) { }
        else if (lengthP <= _data.checkL)
        {//进入最低发现范围
            if (lengthP <= _data.foundL)    //小于found范围
            {//追击
                if (curstate != aistate.found)
                {
                    actfound();
                    popo.setPopoImg(PopoTagCtrl.popoTagEnum.popoTag_atk);
                }
                curstate = aistate.found;
            }
            else
            {//大于追击范围   判断警戒范围
                if (_data.acttype == (int)enemyActType.jingjie || _data.acttype == (int)enemyActType.run)
                {//需要警戒
                    if (hasAttacked)
                    {
                        if (curstate != aistate.found)
                        {
                            actfound();
                            popo.setPopoImg(PopoTagCtrl.popoTagEnum.popoTag_atk);
                        }
                        curstate = aistate.found;
                    }
                    else if (curstate != aistate.jingjie)
                    {
                        popo.setPopoImg(PopoTagCtrl.popoTagEnum.popoTag_jing);
                        curstate = aistate.jingjie;
                        actjingjie();
                    }
                }
            }
        }
        else
        {//超距
            if (curstate == aistate.found || curstate == aistate.jingjie)
            {
                if (lengthP >= _data.looseL)
                {
                    targetPos = Vector3.zero;
                    iswaitting = false;
                    curstate = aistate.round;
                }
            }
            else
                curstate = aistate.round;
        }

        //总结
        if (curstate == aistate.found || curstate == aistate.heat)
        {
            if (curact != aiActState.move)
            {
                curact = aiActState.move;
                actMoveTo();
            }
            if (_data.attackType == 0 || _data.attackType == 2)
            {//0走脸  2远程子弹
                targetPos = PlayerManager.Instance.getPlayPos();
                if (lengthP <= _data.atklong)
                {//判断过attack状态了
                    curact = aiActState.attack;
                    actattack();
                    hasAttacked = true;
                }
            }
            else if (_data.attackType == 1)
            {//1 距离近战
                //targetPos = PlayerManager.Instance.getPlayerEntity().transform.position + fuzhuvec;
                //length_ex = Vector2.Distance(targetPos, transform.position);
                checkMoveVec();
                targetPos = PlayerManager.Instance.getPlayPos() + fuzhuvec;
                if (lengthP <= _data.atkL * atkLengthEx)
                {
                    curact = aiActState.attack;
                    actattack();
                }
            }
        }
        else if(curstate == aistate.jingjie)
        {
            curact = aiActState.idle;
            targetPos = Vector3.zero;
        }
        else if(curstate == aistate.round)
        {
            setRoundRandom();
        }
    }
    void hittingmove()
    {
        transform.Translate(hitDirect / hitpower);
    }

    protected virtual void setRoundRandom()
    {
        if (iswaitting) return;

        if (targetPos == Vector3.zero)
        {
            //新的巡逻
            int ind=rand.Next(3);
            if(ind == 0)
            {
                //休息
                targetPos=Vector3.zero;
                actIdle();
                curact = aiActState.idle;
                playanim(_data.animname + "_idle");
                iswaitting=true;
                RunSingel.Instance.laterDo(2, () => { iswaitting=false; });
            }
            else
            {
                while (true)
                {
                    bool bre = true;
                    targetPos = bornPos + new Vector3(rand.Next(-3, 3), rand.Next(-3, 3));
                    var collider = Physics2D.OverlapPointAll(targetPos);
                    foreach (var i in collider)
                        if (i.tag == ConfigConst.wallTag)
                        {
                            bre = false;
                            break;
                        }
                    if (bre) break;
                }
                curact =aiActState.move;
                actMoveTo();
            }
        }
        else
        {
            if (Vector3.Distance(targetPos, transform.position) < 0.4f)
            {
                targetPos = Vector3.zero;
                iswaitting = true;
                arriveTarget();
                resetState();
                RunSingel.Instance.laterDo(1, () => { iswaitting = false;});
            }
        }


    }
    //辅助判断近战站位
    Vector3 fuzhuvec;
    float atkLengthEx = 0.4f;   //近战攻击距离系数
    void checkMoveVec()
    {
        float leng = _data.atkL * atkLengthEx;
        fuzhuvec = Vector3.zero;
        targetvec = PlayerManager.Instance.getPlayPos() - transform.position;
        if (Mathf.Abs(targetvec.x) > Mathf.Abs(targetvec.y))
        {
            fuzhuvec.x = targetvec.x > 0 ? - leng :  leng;
        }
        else
        {
            fuzhuvec.y = targetvec.y > 0 ? - leng :  leng;
        }
    }
    /// <summary>
    /// 获得面朝玩家方向 0123 下左上右   乘-90转圈
    /// </summary>
    protected int getDirect()
    {
        int direct = 0;
        Vector2 pos = PlayerManager.Instance.getPlayPos();
        float vx = pos.x - transform.position.x;
        float vy = pos.y - transform.position.y;
        if (Mathf.Abs(vx) > Mathf.Abs(vy))
            direct = vx > 0 ? 3 : 1;
        else
            direct = vy > 0 ? 2 : 0;
        return direct;
    }
    /// <summary>
    /// 移速相关        1-10  5中位数
    /// </summary>
    protected float getSpeed()
    {
        return 0.01f + _data.movespeed * 0.003f;
    }
    protected void playanim(string anim, Action callback = null, float speed = 1)
    {
        AnimationTool.playAnimator2(body, anim, callback, speed);
    }

    protected enum aiActState
    {//动作状态
        idle,
        move,
        jingjie,
        attack,
        behit,
        dead,
    }
    protected enum aistate
    {//行为状态
        none,       //呆在原地
        round,      //转悠
        jingjie,    //发现敌人 警戒
        found,      //追踪敌人
        heat,       //仇恨
    }
}

public enum enemyActType
{
    none=1, //普通  遇到即攻击
    jingjie=2,  //警戒  攻击
    far=3,  //无警戒远程
    run=4,  //警戒 逃跑
}

