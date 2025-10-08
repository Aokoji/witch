using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ui_header_getItem_ScrollBar : UIBase
{
    public Text context;
    public void setData(string nums,Action<ui_header_getItem_ScrollBar> itemaction)
    {
        context.text = nums;
        AnimationTool.playAnimation(gameObject, "headerGetItemShow", false, () => { itemaction(this); });
    }
}
