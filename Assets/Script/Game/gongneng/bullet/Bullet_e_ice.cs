using customEvent;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Rendering.HDROutputUtils;

public class Bullet_e_ice : BulletBase
{
    public Transform childFire;
    public ParticleSystem part;
    public Transform boompos;

    ParticleSystem.EmissionModule parmodule;

    public override void initAndStart(t_Bullet dat, Vector2 pos, Vector2 dir, Action arraction = null)
    {
        base.initAndStart(dat, pos, dir, arraction);
        transform.position = startPos;
        //设置旋转
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        childFire.rotation = Quaternion.Euler(0, 0, angle - 90);
        childFire.gameObject.SetActive(true);
        parmodule = part.emission;
        parmodule.enabled = true;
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
        parmodule.enabled = false;
        AnimationTool.playAnimator2(boompart.gameObject, "boom_ice", () =>
        {
            PoolManager.Instance.BackObj(_data.boomname, boompart);
        });
        RunSingel.Instance.laterDo(2, () =>
        {
            PoolManager.Instance.BackObj(_data.sname, this);
        });

    }
    protected override void arriveTarget()
    {
        arriveBoom();
    }
}
