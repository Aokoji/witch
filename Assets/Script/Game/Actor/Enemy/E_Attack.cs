using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;

//enemy攻击方式 集成近战攻击
public class E_Attack : MonoBehaviour
{
    public GameObject childStick;
    public StickAttack_Trigger trigger;           //棒子本身

    //攻击系数
    float attack_length = 0.4f;      //改scale的Y值     1,1.4,1.8
    int attack_speed;
    int attack_power;   //长度  攻速  击退

    public void initData()
    {
        childStick.SetActive(false);
        //测试开关
        trigger.GetComponent<SpriteRenderer>().enabled = GameManager.istest;
        trigger.initData(ConfigConst.playerTag, checkenterObj);
    }

    t_Enemy _data;          //临时攻击数据

    public void doAttack(t_Enemy dat)
    {
        _data = dat;
        //设置参数
        //攻击长度
        trigger.transform.localScale = new Vector3(0.2f, (dat.atkL - 1) * attack_length + 1, 1);
        AnimationTool.playAnimation(gameObject, "Stick_Spike", false, null, 0.8f + (dat.atkS - 1) * 0.2f);
    }
    public void shutAction()
    {
        gameObject.SetActive(false);
    }
    public void reshow()
    {
        childStick.SetActive(false);
        gameObject.SetActive(true);
    }

    void checkenterObj(GameObject obj)
    {
        EventAction.Instance.TriggerAction(eventType.onHitPlayer_IV, _data.attacknum, transform.position);
    }


}
