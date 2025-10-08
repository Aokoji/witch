using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace customEvent
{
    /// <summary>
    /// S string,I int,F float,B bool,A Action,E enum,C custom
    /// </summary>
    public enum eventType
    {
        none,
        mainUpdate,
        panelChangeLoadingComplete,
        gameLoadSuccess,    //游戏加载完成（仅一次
        changeMap_II,           //场景切换
        changeMapComplete_II,
        timeChanged_II,        //当天时间流动（整点）
        newDay,
        newSeason_I,    //新季节
        timetoMoring,   //时间变化
        timetoDusk,
        timetoNight,
        timetoLate,

        resetHeaderBottom,  //刷新header快捷栏

        plotTalk,       //交谈剧情
        plotStartNormal,    //进入不切换场景的剧情
        plotStartClear,    //进入不切换场景    且隐藏npc
        plotComplete,   //剧情完成

        onChangeBottomBar,      //切换快捷栏
        onHitPlayer_IV,     //伤害玩家  带方向 num，方向vec
        playerDead,     //玩家倒下

        onPageOpen,  //打开交互界面(暂停移动的界面
        onPageClose,
        controlClose,                   //control 啥都不行，page 按键不行除esc
        controlOpen,    //控制按键开关
        onEscOpen,
        onEscClose,
        onAttackOpen,
        onAttackClose,

        //特殊
        s_equipInlaySuccessTalk,    //装备镶嵌 等待一天的提示


        all_LearnedMagic_I,     //全局，习得新魔法
        all_GetTrustNumFinal, //全局声望现值
        all_GetSthAction_IIB,    //全局获得物品广播  (物品id，数量，是否有获得动画
        all_KillEnemyAction_I,  //全局击杀单位
    }
    public class EventAction:CSingel<EventAction>
    {
        private Dictionary<eventType, Delegate> eventGather=new Dictionary<eventType, Delegate>();

        public delegate void act();
        public delegate void act<T>(T t);
        public delegate void act<T, U>(T t, U u);
        public delegate void act<T, U, V>(T t, U u, V v);
        public delegate void act<T, U, V, X>(T t, U u, V v, X x);
        public void AddEventGather(eventType arg,act action)
        {
            if (!eventGather.ContainsKey(arg))
                eventGather.Add(arg, null);
            eventGather[arg] = (act)eventGather[arg] + action;
        }
        public void AddEventGather<T>(eventType arg, act<T> action)
        {
            //Debug.Log(typeof(T).ToString());
            if (!eventGather.ContainsKey(arg))
                eventGather.Add(arg, null);
            eventGather[arg] = (act<T>)eventGather[arg] + action;
        }
        public void AddEventGather<T, U>(eventType arg, act<T, U> action)
        {
            if (!eventGather.ContainsKey(arg))
                eventGather.Add(arg, null);
            eventGather[arg] = (act<T,U>)eventGather[arg] + action;
        }
        public void AddEventGather<T, U, V>(eventType arg, act<T, U, V> action)
        {
            if (!eventGather.ContainsKey(arg))
                eventGather.Add(arg, null);
            eventGather[arg] = (act<T, U, V>)eventGather[arg] + action;
        }
        public void AddEventGather<T, U, V, X>(eventType arg, act<T, U, V, X> action)
        {
            if (!eventGather.ContainsKey(arg))
                eventGather.Add(arg, null);
            eventGather[arg] = (act<T, U, V, X>)eventGather[arg] + action;
        }
        public void TriggerAction(eventType arg)
        {
            //Debug.Log("triggerevent   " + arg.ToString());
            if (eventGather.ContainsKey(arg))
                ((act)eventGather[arg]).Invoke();
        }
        public void TriggerAction<T>(eventType arg,T t)
        {
            //Debug.Log("triggerevent   " + arg.ToString());
            if (eventGather.ContainsKey(arg))
                ((act<T>)eventGather[arg])(t);
        }
        public void TriggerAction<T, U>(eventType arg,T t,U u)
        {
            //Debug.Log("triggerevent   " + arg.ToString());
            if (eventGather.ContainsKey(arg))
                ((act<T, U>)eventGather[arg])(t, u);
        }
        public void TriggerAction<T, U, V>(eventType arg,T t,U u,V v)
        {
            //Debug.Log("triggerevent   " + arg.ToString());
            if (eventGather.ContainsKey(arg))
                ((act<T, U, V>)eventGather[arg])(t, u, v);
        }
        public void TriggerAction<T, U, V, X>(eventType arg, T t, U u, V v,X x)
        {
            Debug.Log("triggerevent   " + arg.ToString());
            if (eventGather.ContainsKey(arg))
                ((act<T, U, V, X>)eventGather[arg])(t, u, v, x);
        }
        public void RemoveAction(eventType arg, act action)
        {
            if (eventGather.ContainsKey(arg))
                eventGather[arg] = (act)eventGather[arg] - action;
            if (eventGather[arg] == null)
                eventGather.Remove(arg);
        }
        public void RemoveAction<T>(eventType arg, act<T> action)
        {
            if (eventGather.ContainsKey(arg))
                eventGather[arg] = (act<T>)eventGather[arg] - action;
            if (eventGather[arg] == null)
                eventGather.Remove(arg);
        }
        public void RemoveAction<T, U>(eventType arg, act<T, U> action)
        {
            if (eventGather.ContainsKey(arg))
                eventGather[arg] = (act<T, U>)eventGather[arg] - action;
            if (eventGather[arg] == null)
                eventGather.Remove(arg);
        }
        public void RemoveAction<T, U, V>(eventType arg, act<T, U, V> action)
        {
            if (eventGather.ContainsKey(arg))
                eventGather[arg] = (act<T, U, V>)eventGather[arg] - action;
            if (eventGather[arg] == null)
                eventGather.Remove(arg);
        }
        public void RemoveAction<T, U, V, X>(eventType arg, act<T, U, V, X> action)
        {
            if (eventGather.ContainsKey(arg))
                eventGather[arg] = (act<T, U, V, X>)eventGather[arg] - action;
            if (eventGather[arg] == null)
                eventGather.Remove(arg);
        }

    }
}

