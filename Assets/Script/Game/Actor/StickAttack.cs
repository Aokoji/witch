using System.Collections;
using System.Collections.Generic;
using TreeEditor;
using UnityEngine;

public class StickAttack : MonoBehaviour
{
    public GameObject childStick;
    public StickAttack_Trigger trigger;         //棒子本身


    //攻击系数
    float attack_length = 0.4f;      //改scale的Y值     1,1.4,1.8
    float attack_speed = 0.2f;      //攻速系数
    //击退在击中时传递等级

    public void initData()
    {
        childStick.SetActive(false);
        trigger.initData(ConfigConst.enemyTag, checkenterObj);
        enterobj = new List<GameObject>();
    }

    List<GameObject> enterobj;  //击中单位列表
    t_Weapon _data;          //临时攻击数据

    public void doAttack(t_Weapon dat)
    {
        _data = dat;
        enterobj.Clear();
        //设置参数
        //攻击长度
        trigger.transform.localScale = new Vector3(0.2f, (dat.stickLength - 1) * attack_length + 1, 1);
        if (dat.atkType == (int)ITEM_T2.棍棒)
        {//挥击
            AnimationTool.playAnimation(gameObject, "Stick_Attack", false, null, 0.8f + (dat.stickSpeed - 1) * attack_speed);
        }
        else if (dat.atkType == (int)ITEM_T2.长枪)
        {//突刺
            AnimationTool.playAnimation(gameObject, "Stick_Spike", false, null, 0.8f + (dat.stickSpeed - 1) * attack_speed);
        }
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
        if (enterobj.Contains(obj))
            return;
        //进行伤害传递
        enterobj.Add(obj);
        obj.GetComponent<EnemyBase>().behit(_data.hit, transform.position, _data.stickPower, true);
    }

}
