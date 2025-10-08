using customEvent;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E_AttackLong : MonoBehaviour
{
    public GameObject childStick;
    public StickAttack_Stay trigger;           //棒子本身

    //攻击系数
    float attack_length = 0.4f;      //改scale的Y值     1,1.4,1.8
    int attack_speed;
    int attack_power;   //长度  攻速  击退
    t_Enemy _data;          //临时攻击数据

    //测试数据
    float timesum = 5;      //持续时长
    float timeadding;       //累加参数
    float timegap = 0.8f;   //攻击频次
    int timerindex; //计时器id

    bool istriggering;     //是否一直在其中

    public void initData()
    {
        childStick.SetActive(false);
        //测试开关
        trigger.GetComponent<SpriteRenderer>().enabled = GameManager.istest;
        trigger.initData(ConfigConst.playerTag, objenter, objexit);
    }

    public void doAttack(t_Enemy dat,Action overaction)
    {
        _data = dat;
        istriggering = false;
        timeadding = 0;
        timerindex = RunSingel.Instance.loopDo(timegap, () => {
            timeadding += timegap;
            if (timesum <= timeadding)
            {
                timerindex = 0;
                overaction();
                return false;
            }
            else
            {
                if (istriggering)
                    EventAction.Instance.TriggerAction(eventType.onHitPlayer_IV, _data.attacknum, Vector3.zero);
                return true;
            }
        });
        //设置参数
        //攻击长度
        trigger.transform.localScale = new Vector3(0.2f, (dat.atkL - 1) * attack_length + 1, 1);
        AnimationTool.playAnimation(gameObject, "Stick_Long");
    }

    public void shutAction()
    {
        if (timerindex != 0)
            RunSingel.Instance.stopLoop(timerindex);
        gameObject.SetActive(false);
    }
    public void reshow()
    {
        childStick.SetActive(false);
        gameObject.SetActive(true);
    }

    void objenter()
    {
        istriggering = true;
    }
    void objexit()
    {
        istriggering = false;
    }
}
