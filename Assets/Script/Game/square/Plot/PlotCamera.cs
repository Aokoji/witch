using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlotCamera : CameraBase
{
    Action arriveAction;
    Vector3 targetpos;

    float movespeed = 2;//²âÊÔËÙ¶È 
    bool islock = true;
    public override void initCamera()
    {
        base.initCamera();
        islock = true;
    }
    public void setCameraMove(Vector3 endpos,Action callback)
    {
        arriveAction = callback;
        targetpos = endpos;
        islock = false;//¿ªËø
    }
    private void FixedUpdate()
    {
        if (!islock)
        {
            if (Vector3.Distance(transform.position, targetpos) < 0.1f)
            {
                islock = true;
                arriveAction();
                return;
            }
            transform.Translate((targetpos - transform.position).normalized * Time.fixedDeltaTime * movespeed);
        }

    }
}
