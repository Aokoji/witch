using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlotActBase : MonoBehaviour
{
    public GameObject body;
    public int id;
    protected Action arriveAction;
    Vector3 targetpos;
    bool islock = true;
    float[] movespeed = { 1f,1.5f,2.5f};    //测试速度
    float willspeed;

    string curanim;
    int curdirect;
    public void initData()
    {
        islock = true;
        curanim = "";
        curdirect = 1;
    }
    public void setTargetMove(Vector3 target,int speed, Action callback)
    {
        curanim = "";
        willspeed = movespeed[speed - 1];
        arriveAction = callback;
        targetpos = target;
        var mv = targetpos - transform.position;
        if (mv.x == 0)
            if (mv.y > 0)
                curdirect = 4;
            else
                curdirect = 1;
        else if (mv.x > 0)
            curdirect = 3;
        else
            curdirect = 2;
        islock = false;
    }

    public void setAnimAct(string animname,Action callback)
    {
        AnimationTool.playAnimator2(body, animname, callback);
    }

    //设置朝向
    public void setDirect(int dir)
    {
        curanim = "idle";
        curdirect = dir;
        AnimationTool.playAnimator(body, curanim + curdirect);
    }
    private void FixedUpdate()
    {
        if (!islock)
        {
            if (Vector3.Distance(transform.position, targetpos) < 0.05f)
            {
                islock = true;
                arriveAction?.Invoke();
                curanim = "idle";
                AnimationTool.playAnimator(body, curanim + curdirect);
                return;
            }
            transform.Translate((targetpos - transform.position).normalized * Time.fixedDeltaTime * willspeed);
            if (curanim != "walk")
            {
                curanim = "walk";
                AnimationTool.playAnimator(body, curanim + curdirect);
            }
        }
    }
}
