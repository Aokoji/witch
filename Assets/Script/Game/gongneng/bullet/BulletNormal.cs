using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletNormal : BulletBase
{
    public Transform childFire;
    public Transform boompos;

    public override void initAndStart(t_Bullet dat, Vector2 pos, Vector2 dir, Action arraction = null)
    {
        base.initAndStart(dat, pos, dir, arraction);
        transform.position = startPos;
        //设置旋转
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        childFire.rotation = Quaternion.Euler(0, 0, angle - 90);
        childFire.gameObject.SetActive(true);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isactive) return;
        if (collision.tag == ConfigConst.enemyTag)
        {
            arriveBoom();
            collision.GetComponent<EnemyBase>().behit(finalHit,transform.position);
        }
        if(collision.tag == ConfigConst.wallTag)
        {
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
        var obj = PoolManager.Instance.CreateObj(boompath, _data.boomname);
        obj.transform.position = boompos.position;
        AnimationTool.playAnimator2(obj.gameObject, "boomAnim", () =>
        {
            PoolManager.Instance.BackObj(_data.boomname, obj);
        });
        arriveTarget();
    }
    protected override void arriveTarget()
    {
        isactive = false;
        arriveAction?.Invoke();
        childFire.gameObject.SetActive(false);
        RunSingel.Instance.laterDo(.8f, () =>
        {
            PoolManager.Instance.BackObj(_data.sname, this);
        });
    }
}
