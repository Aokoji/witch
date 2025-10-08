using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;
using static UnityEngine.RuleTile.TilingRuleOutput;

//简单直线运动（不含贝塞尔值
public class Anim_Simple_Move : AnimNodeBase
{
    Vector2 startPos;
    Vector2 endPos;
    Action callback;

    float time;
    float runtime;
    float timegap;

    bool turnAllow;

    //平移
    public void setAndPlay(Vector2 target,float tim,Action call)
    {
        endPos = target;
        startPos = transform.position;
        callback = call;
        time = tim;
        timegap = 0;
        runtime = 0;
        playallow = true;
    }
    //反转（time是半次的事件，后半次也按这个时间
    bool isFronting;
    public void setScaleAndMidPlay(float tim,Action call)
    {
        timegap = 0;
        runtime = 0;
        callback = call;
        time = tim * 2;
        isFronting = true;
        turnAllow = true;
    }

    private void Update()
    {
        if (playallow)
        {
            runtime += Time.deltaTime;
            timegap = runtime / time;
            transform.position = Vector3.Lerp(startPos, endPos, timegap);
            if (runtime >= time)
            {
                playallow = false;
                transform.position = endPos;
                callback?.Invoke();
            }
        }
        if (turnAllow)
        {
            runtime += Time.deltaTime;
            if (isFronting)  //变小
                timegap = 1 - (runtime / time * 2);
            else
                timegap = 2 * runtime / time - 1;       //(runtime - time / 2) / time * 2;
            transform.localScale = new Vector3(timegap*timegap, 1, 1);
            if (runtime >= time)
            {
                turnAllow = false;
                transform.localScale = Vector3.one;
                return;
            }
            if (timegap <= 0)
            {
                transform.localScale = new Vector3(0, 1, 1);
                callback?.Invoke();
                isFronting = false;
            }

        }
    }
}
