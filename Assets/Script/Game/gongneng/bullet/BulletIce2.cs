using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletIce2 : BulletBase
{
    public BulletBase[] childBullets;
    public Transform[] childpos;
    public Transform childpref;
    public override void initAndStart(t_Bullet dat, Vector2 pos, Vector2 dir, Action arraction = null)
    {
        base.initAndStart(dat, pos, dir, arraction);
        transform.position = startPos;
        count = 0;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        childpref.rotation = Quaternion.Euler(0, 0, angle - 90);
        for(int i = 0; i < 5; i++)
        {
            childBullets[i].transform.position = childpos[i].transform.position;
        }
        AnimationTool.playAnimator2(gameObject, "pskill_p_ice2", () =>
        {
            foreach(var i in childBullets)
            {
                i.initAndStartFromPlayer(dat, pos, dir, btarrive);
            }
        });
        isactive = false;
    }
    int count;
    void btarrive() //子项子弹到达
    {
        count++;
        if (count >= 5)
        {
            arriveAction?.Invoke();
            PoolManager.Instance.BackObj(_data.sname, this);
        }
    }
}
