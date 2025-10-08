using customEvent;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class HitBox : MonoBehaviour
{
    int hitcount;
    public void initData(int hitnum)
    {
        hitcount = hitnum;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            EventAction.Instance.TriggerAction(eventType.onHitPlayer_IV, hitcount, transform.position);
        }
    }
}
