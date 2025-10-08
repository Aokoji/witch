using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopoTagCtrl : UIBase
{
    public SpriteRenderer showImg;

    public void setPopoImg(popoTagEnum sname, Action callback=null)
    {
        showImg.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), sname.ToString());
        AnimationTool.playAnimator2(gameObject, "popoTagShow", () =>
        {
            gameObject.SetActive(false);
            callback?.Invoke();
        });
    }
    public enum popoTagEnum
    {
        popoTag_atk,
        popoTag_cry,
        popoTag_happy,
        popoTag_jing,
        popoTag_like,
        popoTag_mad,
        popoTag_sad,
    }
}
