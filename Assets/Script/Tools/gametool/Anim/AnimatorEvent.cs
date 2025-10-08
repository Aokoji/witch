using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorEvent : MonoBehaviour
{
    // Start is called before the first frame update
    public Action CallBack;
    public Action extraAction1;
    public Action extraAction2;
    public Action extraAction3;
    public bool isdoevent;

    public void customEvent()
    {
        if (isdoevent)
            CallBack?.Invoke();
    }

    public void extraEvent1() { extraAction1?.Invoke(); }
    public void extraEvent2() { extraAction2?.Invoke(); }
    public void extraEvent3() { extraAction3?.Invoke(); }
}
