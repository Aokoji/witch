using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEditor.Tilemaps;
using UnityEngine;

public class MagicAttack : MonoBehaviour
{
    public GameObject[] atkPos;
    public LineLooping lineloop;

    Action loopoverAction;
    string partpath = "ui/particle/";
    ui_usetool skilltool;   //技能预期ui工具
    public void initData(Action overaction)
    {
        loopoverAction = overaction;
        skilltool = PanelManager.Instance.uitool;
        lineloop.gameObject.SetActive(false);
    }
    //预期技能--------
    bool isshowingSkill; //是否在显示预期目标
    Vector3 cursavePosition;    //更新玩家屏幕位置标志
    Vector2 screenPosition; //玩家在屏幕位置   左下角为00

    //显示测算范围
    public void showMagicWillSkill(t_Magic dat)
    {
        //分析一下魔法类型+++   更换显示模式
        cursavePosition = transform.position + Vector3.one; //错一下位置
        isshowingSkill = true;
        StartCoroutine(refreshPlayerView());
        skilltool.setSkillFindState(dat.magicLength * Screen.height / BoxManager.Instance.getCameraUIPixelToWorld());
    }
    //对点魔法
    IEnumerator refreshPlayerView()
    {
        while (true)
        {
            if (cursavePosition != transform.position)
            {//更新
                cursavePosition = transform.position;
                var pos1 = BoxManager.Instance.mainCamera.self.WorldToViewportPoint(transform.position);
                screenPosition = new Vector2(pos1.x * BoxManager.Instance.mainCamera.self.pixelWidth,
                    pos1.y * BoxManager.Instance.mainCamera.self.pixelHeight);
                skilltool.updatePlayerPosition(screenPosition);
            }
            yield return new WaitForSeconds(0.1f);
            if (!isshowingSkill)
            {
                break;
            }
        }
    }
    public void shutMagicWillSkill()
    {
        if (!isshowingSkill) return;
        isshowingSkill = false;
        skilltool.setSkillUnFindState();
    }

    t_Magic curmagic;       //当前魔法
    BulletBase curBullet;   //当前子弹粒子
    //开始调用，回传开始动画   //施法时间
    public void magicStart(t_Magic magic,float looptime=0)
    {
        if (GameManager.istest) looptime = 0.4f;
        curmagic = magic;
        if (looptime != 0)
            lineloop.runline(looptime, loopComplete);
        else
            loopComplete(); //瞬发 无吟唱
    }

    //获得当前鼠标位置左右
    public int getCurDirectMouse()
    {//get的状态下一定是待攻击状态
        Vector2 mousep = Input.mousePosition;
        return screenPosition.x > mousep.x ? 1 : 2;
    }
    void loopComplete()
    {
        lineloop.shutRun();
        if (curmagic.magictype == (int)magictype.基础弹道)
        {
            Vector2 mousep = Input.mousePosition;
            loopoverAction?.Invoke();
            var btdata = Config_t_Bullet.getOne(curmagic.bulletid);
            //发射
            curBullet = PoolManager.Instance.CreateObj(partpath, btdata.sname).GetComponent<BulletBase>();
            curBullet.initAndStartFromPlayer(btdata, transform.position, (mousep - screenPosition).normalized, bulletarrived);
        }
        else if (curmagic.magictype == (int)magictype.定点出现)
        {
            loopoverAction?.Invoke();
            var pos = BoxManager.Instance.mainCamera.self.ScreenToWorldPoint(skilltool.getSkillToMouse());
            var btdata = Config_t_Bullet.getOne(curmagic.bulletid);
            //发射
            curBullet = PoolManager.Instance.CreateObj(partpath, btdata.sname).GetComponent<BulletBase>();
            curBullet.initAndStartFromPlayer(btdata, pos, Vector2.zero, bulletarrived);
        }
        else if (curmagic.magictype == (int)magictype.持续施法)
        {

        }
        curmagic = null;
    }
    void bulletarrived()
    {
        curBullet = null;
    }


    public void shutAtk()
    {
        lineloop.shutRun();
        curmagic = null;
        curBullet = null;
    }
    enum magictype
    {
        物理,
        基础弹道,
        定点出现,
        持续施法,
    }
}
