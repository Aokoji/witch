using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class BulletIce2_child : BulletBase
{
    public GameObject childPref;
    public Transform boompos;
    public ParticleSystem part1;
    public ParticleSystem part2;

    ParticleSystem.EmissionModule parmodule1;
    ParticleSystem.EmissionModule parmodule2;

    public override void initAndStart(t_Bullet dat, Vector2 pos, Vector2 dir, Action arraction = null)
    {
        base.initAndStart(dat, pos, dir, arraction);
        direct = (boompos.position - transform.position).normalized;
        startPos = transform.position;
        parmodule1 = part1.emission;
        parmodule1.enabled = true;
        parmodule2 = part2.emission;
        parmodule2.enabled = true;
        childPref.gameObject.SetActive(true);
        transform.gameObject.SetActive(true);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isactive) return;
        if (collision.tag == ConfigConst.enemyTag)
        {
            collision.GetComponent<EnemyBase>().behit(finalHit, transform.position);
            arriveBoom();
        }
        if (collision.tag == ConfigConst.wallTag)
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
        //以何种方式归还
        childPref.gameObject.SetActive(false);
        var boompart = PoolManager.Instance.CreateObj(boompath, _data.boomname);
        boompart.transform.position = boompos.transform.position;
        boompart.gameObject.SetActive(true);
        parmodule1.enabled = false;
        parmodule2.enabled = false;
        AnimationTool.playAnimator2(boompart.gameObject, "boom_ice", () =>
        {
            PoolManager.Instance.BackObj(_data.boomname, boompart);
        });
        RunSingel.Instance.laterDo(2f, () =>
        {
            parmodule1.enabled = true;
            parmodule2.enabled = true;
            childPref.gameObject.SetActive(true);
            transform.gameObject.SetActive(false);
            arriveAction?.Invoke();
        });
    }
    protected override void arriveTarget()
    {
        arriveBoom();
    }
}
