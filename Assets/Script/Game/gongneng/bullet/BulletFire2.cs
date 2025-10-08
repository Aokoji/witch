using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletFire2 : BulletBase
{
    public GameObject childobj;
    public override void initAndStart(t_Bullet dat, Vector2 pos, Vector2 dir, Action arraction = null)
    {
        base.initAndStart(dat, pos, dir, arraction);
        transform.position = startPos;
        AnimationTool.playAnimator2(gameObject, "pskill_p_fireRoll", () =>
        {
            PoolManager.Instance.BackObj(_data.sname, this);
        });
        arriveAction?.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isactive) return;
        if (collision.tag == ConfigConst.enemyTag)
        {
            collision.GetComponent<EnemyBase>().behit(finalHit, transform.position);
        }
    }
}
