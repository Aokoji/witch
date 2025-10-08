using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletLight3 : BulletBase
{
    public Transform childFire;
    public override void initAndStart(t_Bullet dat, Vector2 pos, Vector2 dir, Action arraction = null)
    {
        base.initAndStart(dat, pos, dir, arraction);
        transform.position = startPos;
        //设置旋转
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        childFire.rotation = Quaternion.Euler(0, 0, angle - 90);
        childFire.gameObject.SetActive(true);
        AnimationTool.playAnimator2(gameObject, "pskill_p_light2", () =>
        {
            PoolManager.Instance.BackObj(_data.sname, this);
        });
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!isactive) return;
        if (collision.tag == ConfigConst.enemyTag)
        {
            collision.GetComponent<EnemyBase>().behit(finalHit, transform.position);
        }
    }
    private void Update()
    {
        moving();
    }
    protected override void arriveTarget()
    {
        isactive = false;
        arriveAction?.Invoke();
        //以何种方式归还
        childFire.gameObject.SetActive(false);
        RunSingel.Instance.laterDo(.8f, () =>
        {
            PoolManager.Instance.BackObj(_data.sname, this);
        });
    }

}
