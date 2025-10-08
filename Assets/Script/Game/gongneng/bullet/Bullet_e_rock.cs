using customEvent;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Bullet_e_rock : BulletBase
{

    public override void initAndStart(t_Bullet dat, Vector2 pos, Vector2 dir, Action arraction = null)
    {
        base.initAndStart(dat, pos, dir, arraction);
        transform.position = startPos;
        AnimationTool.playAnimator2(gameObject, "skill_e_rockBall");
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
        var boompart = PoolManager.Instance.CreateObj(boompath, _data.boomname);
        boompart.transform.position = transform.position;
        boompart.gameObject.SetActive(true);
        AnimationTool.playAnimator2(boompart.gameObject, "boom_rock", () =>
        {
            PoolManager.Instance.BackObj(_data.boomname, boompart);
            PoolManager.Instance.BackObj(_data.sname, this);
        });
        gameObject.SetActive(false);
    }
    protected override void arriveTarget()
    {
        arriveBoom();
    }
}
