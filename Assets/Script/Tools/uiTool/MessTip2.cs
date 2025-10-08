using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MessTip2 : TipsBase
{
    public override void messTip2(string describe,Vector3 pos)
    {
        context.text = describe;
        transform.position = pos;
        allowClick = false;
    }
}
