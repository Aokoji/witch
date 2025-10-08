using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;

public class TimerSystem
{
    public int timeint;     //时刻0123早中晚夜
    public weatherEnum weather;

    int second; //内置秒
    int clock;  //显示刻   0,30
    int hour;   //显示时
    int day;    //日期
    int week;   //星期
    int season; //季节

    int loopID;
    bool timePause;
    public bool getPause() { return timePause; }
    
    public void initData()
    {
        var dat = PlayerManager.Instance.GetPlayerData();
        day = dat.day;
        week = dat.week;
        season = dat.month;
        timePause = true;
        loopID = RunSingel.Instance.loopDo(1, looptimer, false);
    }
    //开始计时
    void resetAndStartDay()
    {
        startNewDayofTime(false);
        enterMorning();
    }
    //正常更新一天
    public void startNewDay()
    {
        var dat = PlayerManager.Instance.GetPlayerData();
        day = dat.day;
        week = dat.week;
        season = dat.month;

        PanelManager.Instance.getheader().setnewDay();
        weather = weatherEnum.sun;
        resetAndStartDay();
    }
    //刷新time数值
    void startNewDayofTime(bool isstop)
    {
        hour = ConfigConst.startDayTime;
        clock = 0;
        PanelManager.Instance.getheader().settimeNormal(hour, clock);
        startLoop();
    }
    public void shutLoop()
    {
        timePause = true;
    }
    public void startLoop()
    {
        timePause = false;
    }
    //获取时间
    public Vector2Int getTime()
    {
        return new Vector2Int(hour, clock);
    }
    public Vector2Int getDate()
    {
        return new Vector2Int(season, week);
    }
    //获取秒
    public Vector3Int getTimeWithSecond() { return new Vector3Int(hour, clock, second); }
    //获取是否下雨
    public bool getRainy()
    {
        return weather == weatherEnum.rain || weather == weatherEnum.rainy;
    }

    //报时（测试用    30转一小时
    public void telltime() { Debug.Log(hour + "--" + clock + "        " + second); }
    //普通时间
    bool looptimer()
    {
        if (timePause) return true;
        second++;
        if (second >= 30)
        {
            clock = 0;
            second = 0;
            hour++;
            EventAction.Instance.TriggerAction(eventType.timeChanged_II, hour, second);
            if (hour == 17 && timeint != 1)
            {
                enterDusk();
                return true;
            }
            if (hour >= 19 && hour < 24 && timeint != 2)
            {
                enterNight();
                return true;
            }
            if (hour >= 24 && timeint != 3)
            {
                PanelManager.Instance.getheader().settimeLater();
                enterLate();
                shutLoop();
                return true;
            }
            PanelManager.Instance.getheader().settimeNormal(hour, clock);
        }
        else if (second >= 15)
        {
            if (clock == 0)
            {
                EventAction.Instance.TriggerAction(eventType.timeChanged_II, hour, second); //header没对事件作监听，若有影响在此更新
                clock = 30;
                PanelManager.Instance.getheader().settimeNormal(hour, clock);
            }
        }
        return true;
    }

    public void enterMorning()
    {
        if (timeint == 1) return;
        EventAction.Instance.TriggerAction(eventType.timetoMoring);
        BoxManager.Instance.getWorldLight().setmorning();
        timeint = 1;
    }
    public void enterDusk()
    {
        if (timeint == 2) return;
        EventAction.Instance.TriggerAction(eventType.timetoDusk);
        BoxManager.Instance.getWorldLight().setdusk();
        timeint = 2;
    }
    public void enterNight()
    {
        if (timeint == 3) return;
        EventAction.Instance.TriggerAction(eventType.timetoNight);
        BoxManager.Instance.getWorldLight().setnight();
        timeint = 3;
    }
    public void enterLate()
    {
        if (timeint == 4) return;
        EventAction.Instance.TriggerAction(eventType.timetoLate);
        BoxManager.Instance.getWorldLight().setlate();
        timeint = 4;
    }
}

public enum weatherEnum
{
    sun=1,
    cloud=2,
    rain = 3,
    rainy=4,
    snow=5,
}
