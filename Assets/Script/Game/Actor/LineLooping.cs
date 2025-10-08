using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

public class LineLooping:MonoBehaviour
{
    public SpriteRenderer img;
    public float maxwidth;
    public float maxheight;

    bool isrun;
    float times;
    float gap;
    //读条
    public void runline(float time,Action callback=null)
    {
        isrun = true;
        times = time;
        img.size = new Vector2(0, maxheight);
        gap = 0;
        gameObject.SetActive(true);
        RunSingel.Instance.runTimer(runlinetimer(callback));
    }
    IEnumerator runlinetimer(Action callback=null)
    {
        while (true)
        {
            if (!isrun) break;
            if (gap >= times)
            {
                gap = times;
                isrun = false;
                callback?.Invoke();
                break;
            }
            img.size = new Vector2(maxwidth * gap / times, maxheight);
            if (!isrun) break;
            yield return new WaitForSeconds(0.2f);
            gap += 0.2f;
        }
    }

    //输入比例显示长度
    public void setlength(float num)
    {
        img.size = new Vector2(num * maxwidth, maxheight);
    }
    public void shutRun()
    {
        isrun = false;
        gameObject.SetActive(false);
    }

}
