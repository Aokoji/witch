using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E_DeadGift : PoolBase
{
    public SpriteRenderer img;
    bool moveAllow;

    bool isdrop;        //是否在回收途中，掉落--回收
    bool iswaiting; //是否掉落等待拾取
    //开始掉落
    public override void setItem(int id,bool nobag)
    {
        iswaiting = nobag;
        isdrop = false;
        var dat = Config_t_Item.getOne(id);
        img.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), dat.iconname);
        //计算一个target点
        float angrad = Random.Range(0, 360) * Mathf.Deg2Rad;
        targetdirect = new Vector3(Mathf.Cos(angrad),Mathf.Sin(angrad));
        RunSingel.Instance.laterDo(0.1f, () =>
        {
            moveAllow = false;
            if(!iswaiting)
                if (gameObject.activeSelf)  //飞到包里
                    RunSingel.Instance.laterDo(1.2f, allowFly);
        });
        moveAllow = true;
    }

    public override void allowFly()
    {
        isdrop = true;
        moveAllow = true;
    }

    Vector3 targetdirect;       //掉落方向
    Vector3 curtarget;

    private void FixedUpdate()
    {
        if (moveAllow)
        {
            if (!isdrop)
            {
                transform.Translate(targetdirect * Time.fixedDeltaTime*12);
            }
            else
            {
                curtarget = PlayerManager.Instance.getPlayPos();
                if (Vector2.Distance(curtarget, transform.position) <= 0.2f)
                {
                    moveAllow = false;
                    destroyBackAction?.Invoke(this);
                }
                transform.Translate((curtarget - transform.position).normalized * Time.fixedDeltaTime*15);
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (iswaiting)
            if (collision.tag == ConfigConst.playerTag)
                onEnterplayer(this);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (iswaiting)
            if (collision.tag == ConfigConst.playerTag)
                onExitplayer(this);
    }
}
