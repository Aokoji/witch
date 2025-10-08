using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grass_through2 : UIBase
{

    public SpriteRenderer body;

    bool isroll = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isroll)
        {
            if (collision.tag == ConfigConst.playerTag)
            {
                isroll = true;
                rotateyou = false;
                gap = 0;
                looptime = 0;
                runinggap = (leftdu - rightdu) * 2 / (thtime / jiange);
                RunSingel.Instance.shortloopDo(jiange, runthrough);
            }
        }
    }

    //Ò¡¶¯²ÎÊý
    bool rotateyou = false;
    float gap;
    float looptime;

    float rightdu = -4;
    float leftdu = 6;
    float thtime = 0.8f;
    float jiange = 0.02f;
    float runinggap;
    bool runthrough()
    {
        looptime += jiange;
        if (rotateyou)
            gap -= runinggap;
        else
            gap += runinggap;
        if (gap<= rightdu)
            rotateyou = false;
        if(gap>= leftdu)
            rotateyou = true;
        body.transform.eulerAngles = new Vector3(0,0,gap);
        if (looptime >= thtime)
        {
            body.transform.eulerAngles = new Vector3(0, 0, 0);
            isroll = false;
            return false;
        }
        else
            return true;
    }
}
