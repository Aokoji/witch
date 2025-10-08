using customEvent;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Bullet_e_water : BulletBase
{
    public Transform childFire;
    public Transform boompos;

    public override void initAndStart(t_Bullet dat, Vector2 pos, Vector2 dir, Action arraction = null)
    {
        base.initAndStart(dat, pos, dir, arraction);
        transform.position = startPos;
        //设置旋转
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        childFire.rotation = Quaternion.Euler(0, 0, angle - 180);
        childFire.gameObject.SetActive(true);
        AnimationTool.playAnimator2(gameObject, "skill_e_waterBall");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isactive) return;
        if (collision.tag == ConfigConst.playerTag)
        {
            EventAction.Instance.TriggerAction(eventType.onHitPlayer_IV, _data.hit, transform.position);
            arriveBoom();
        }
    }
    private void Update()
    {
        moving();
    }
    protected override void arriveBoom()
    {
        isactive = false;
        arriveAction?.Invoke();
        //以何种方式归还
        childFire.gameObject.SetActive(false);
        var boompart = PoolManager.Instance.CreateObj(boompath, _data.boomname);
        boompart.transform.position = boompos.transform.position;
        boompart.gameObject.SetActive(true);
        AnimationTool.playAnimator2(boompart.gameObject, "boom_water", () =>
        {
            PoolManager.Instance.BackObj(_data.boomname, boompart);
            PoolManager.Instance.BackObj(_data.sname, this);
        });
    }
    protected override void arriveTarget()
    {
        arriveBoom();
    }
}
