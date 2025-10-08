using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletAnimNormal : BulletBase
{
    public Transform content;
    public GameObject icon;
    public ParticleSystem part;
    PoolBase boompart;
    /*public override void initStart(Vector3 pos, Vector3 dir, int extra = 0)
    {
        base.initStart(pos, dir, extra);
        transform.position = startPos;
        var angle = Vector3.Angle(Vector3.up, dir);
        content.eulerAngles = new Vector3(0, 0, dir.x > 0 ? -angle : angle);
    }
    
    public override void start()
    {
        base.start();
        icon.SetActive(true);
        //part.enableEmission = true;
        AnimationTool.playAnimator2(gameObject, "bullet_" + _data.sname);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isunuse) return;
        if (collision.tag == ConfigConst.enemyTag)
        {
            arriveevent();
            collision.GetComponent<EnemyBase>().behit(_data.hit + extrahit, transform.position,0,true);
        }
        if (collision.tag == ConfigConst.wallTag)
        {
            arriveevent();
        }
    }
    public override void moving()
    {
        if (isunuse) return;
        transform.Translate(direct * _data.flyspeed / 200);     //飞行速度
        if (Vector3.Distance(transform.position, startPos) > _data.flylength)     //弹道消失距离
            arriveevent();
    }

    void arriveevent()
    {
        isunuse = true;
        //part.enableEmission = false;
        icon.SetActive(false);
        boompart = PoolManager.Instance.CreateObj(boompath, _data.boomname);
        boompart.transform.position = boompos.transform.position;
        boompart.gameObject.SetActive(true);
        RunSingel.Instance.laterDo(2, () => {
            PoolManager.Instance.BackObj(_data.boomname, boompart);
            overAction?.Invoke(this); });
    }*/
}
