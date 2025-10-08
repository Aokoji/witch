using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TipPop1 : TipsBase
{
    public Button bgbtn;
    public Button confimbtn;
    public override void sinit()
    {
        bgbtn.onClick.AddListener(close);
        confimbtn.onClick.AddListener(close);
    }


    public override void play()
    {
        AnimationTool.playAnimation(gameObject, "showtip2", false, () => { allowClick = true; });
    }

    void close()
    {
        if (!allowClick) return;
        allowClick = false;
        callback?.Invoke();
        callback = null;
        callback2 = null;
        gameObject.SetActive(false);
    }
}
