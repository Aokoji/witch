using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletLight2 : BulletBase
{
    public Transform childFire;
    public override void initAndStart(t_Bullet dat, Vector2 pos, Vector2 dir, Action arraction = null)
    {
        base.initAndStart(dat, pos, dir, arraction);
        transform.position = startPos;
        //ÉèÖÃÐý×ª
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 90);
        AnimationTool.playAnimator2(gameObject, "pskill_p_light", () =>
        {
            isactive = false;
            arriveAction?.Invoke();
            PoolManager.Instance.BackObj(_data.sname, this);
        });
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
