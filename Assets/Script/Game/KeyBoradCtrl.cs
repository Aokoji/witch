using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;
using menupageName;
public class KeyBoradCtrl
{
    bool iscontrolLock;
    bool ispageLock;
    bool isescLock;
    bool isattackLock;
    public KeyBoradCtrl()
    {
        //curpage = openKeyPage.none;
        EventAction.Instance.AddEventGather(eventType.mainUpdate, onUpdate);
        EventAction.Instance.AddEventGather(eventType.onPageOpen, popen);
        EventAction.Instance.AddEventGather(eventType.onPageClose, pclose);
        EventAction.Instance.AddEventGather(eventType.onEscOpen, eopen);
        EventAction.Instance.AddEventGather(eventType.onEscClose, eclose);
        EventAction.Instance.AddEventGather(eventType.controlOpen, copen);
        EventAction.Instance.AddEventGather(eventType.controlClose, cclose);
        EventAction.Instance.AddEventGather(eventType.onAttackOpen, aopen);
        EventAction.Instance.AddEventGather(eventType.onAttackClose, aclose);
        iscontrolLock = false;
        ispageLock = false;
        isescLock = false;
        isattackLock = false;
    }
    void copen() { iscontrolLock = false; eopen(); pclose(); }
    void cclose() { iscontrolLock = true; }
    void popen() { ispageLock = true; }
    void pclose() { ispageLock = false; eopen(); }
    void eopen() { isescLock = false; }
    void eclose() { isescLock = true; }
    void aopen() { isattackLock = true; }
    void aclose() { isattackLock = false; }

    // Update is called once per frame
    void onUpdate()
    {
        if (iscontrolLock) return;
        if(isattackLock)    //攻击取消键
        {
            if (Input.GetKeyDown(KeyCode.R) || Input.GetMouseButtonDown(1))
            {
                PlayerManager.Instance.getPlayerEntity().shutCurAction();
            }
            return;
        }
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isescLock) return;
            if (PanelManager.Instance.isclearPanelStack())
            {
                //呼叫菜单
                PanelManager.Instance.OpenPanel(E_UIPrefab.MenuPanel_I, new object[] { pagetype.设置 });
                EventAction.Instance.TriggerAction(eventType.onPageOpen);
            }
            else
            {
                //退出当前界面
                PanelManager.Instance.DisposePanel();
            }
        }
        if (ispageLock) return;
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            EventAction.Instance.TriggerAction(eventType.onChangeBottomBar,0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            EventAction.Instance.TriggerAction(eventType.onChangeBottomBar, 1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            EventAction.Instance.TriggerAction(eventType.onChangeBottomBar, 2);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            EventAction.Instance.TriggerAction(eventType.onChangeBottomBar, 3);
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            EventAction.Instance.TriggerAction(eventType.onChangeBottomBar, 4);
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            EventAction.Instance.TriggerAction(eventType.onChangeBottomBar, 5);
        }
        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            EventAction.Instance.TriggerAction(eventType.onChangeBottomBar, 6);
        }
        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            EventAction.Instance.TriggerAction(eventType.onChangeBottomBar, 7);
        }
        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            EventAction.Instance.TriggerAction(eventType.onChangeBottomBar, 8);
        }
        if (Input.GetKeyDown(KeyCode.F))
        {//交互
            TalkActionManager.Instance.actorTalkAction();
        }
        if (Input.GetKeyDown(KeyCode.E))
        {   //使用/攻击操作
            PlayerManager.Instance.getPlayerEntity().useBagItem();
        }


        if (Input.GetKeyDown(KeyCode.Q))
        {
            
            for (int i = 11; i <= 19; i++)  //添加法术
                BagManager.Instance.getItemBag(i, 1);
            //添加道具
            /*for (int i = 42; i <= 46; i++)  //添加法术
                BagManager.Instance.getItemBag(i, 3);   //蔬菜种子

            //BagManager.Instance.getItemBag(42, 5);  //种子
            BagManager.Instance.getItemBag(2, 1);
            BagManager.Instance.getItemBag(3, 1);
            BagManager.Instance.getItemBag(252, 10);/*
            BagManager.Instance.getItemBag(9, 1);
            BagManager.Instance.getItemBag(252, 10);
            BagManager.Instance.getItemBag(67, 10);
            BagManager.Instance.getItemBag(253, 10);
            BagManager.Instance.getItemBag(254, 10);
            BagManager.Instance.getItemBag(255, 10);
            BagManager.Instance.getItemBag(32, 10);
            BagManager.Instance.getItemBag(33, 10);*/

            /*
            for (int i = 1; i <= 10; i++)
                BagManager.Instance.getItemBag(i, 1);

            BagManager.Instance.getItemBag(33, 10);*/
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            for (int i = 75; i <= 82; i++)
                BagManager.Instance.getItemBag(i, 5);
            for (int i = 184; i <= 186; i++)    //炼金配方
                BagManager.Instance.getItemBag(i, 5);
            /*BagManager.Instance.getItemBag(66, 1);  //解毒药
        
            BagManager.Instance.getItemBag(83, 1);
            BagManager.Instance.getItemBag(88, 1);
            BagManager.Instance.getItemBag(89, 1);
            BagManager.Instance.getItemBag(90, 1);
            BagManager.Instance.getItemBag(92, 1);
            BagManager.Instance.getItemBag(93, 1);
            BagManager.Instance.getEquipBag(8, 83,0);
            BagManager.Instance.getEquipBag(8, 86, 85);宝石*/
        }
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            PanelManager.Instance.OpenPanel(E_UIPrefab.MenuPanel_I, new object[] { pagetype.背包 });
            EventAction.Instance.TriggerAction(eventType.onPageOpen);
        }
        if (Input.GetKeyDown(KeyCode.I))
        {
            //EventAction.Instance.TriggerAction(eventType.onHitPlayer_IV, 1, Vector3.right);
            //EventAction.Instance.TriggerAction(eventType.newDay);
            PlayerManager.Instance.getTrust(100);
        }
        if (Input.GetKeyDown(KeyCode.O))
        {//moni10clock
            //EventAction.Instance.TriggerAction(eventType.onHitPlayer_IV, 1, Vector3.right);
            //EventAction.Instance.TriggerAction(eventType.timeChanged_II, 10, 0);
            //PanelManager.Instance.OpenPanel(E_UIPrefab.FishPanel);    //钓鱼
            //PanelManager.Instance.OpenPanel(E_UIPrefab.PotPanel); //炼金
            //PanelManager.Instance.OpenPanel(E_UIPrefab.CookPanel);        //做饭
              BagManager.Instance.getItemBag(11, 1);
        } 
        if (Input.GetKeyDown(KeyCode.P))
        {//剧情测试
            GameManager.Instance.saveGame();
            BoxManager.Instance.getTimesys().startNewDay(); //时间重算要在事件之前，因为事件方法要根据时间重算东西
            EventAction.Instance.TriggerAction(eventType.newDay);
        }
        if (Input.GetKeyDown(KeyCode.X))
        {//剧情测试
            PlayerManager.Instance.sleepBed();
        }
        if (Input.GetKeyDown(KeyCode.M))
        {//加钱
            //BagManager.Instance.getItemBag(1, 20);  //20块钱
            var aa = PlayerManager.Instance.getplayerQuestList();   //跳过第一个任务
            if (aa.Count > 0)
                QuestManager.Instance.questCompleteSubmit(aa[0]);
        }
        if (Input.GetKeyDown(KeyCode.N))
        {//快捷满足下一次任务条件
            QuestManager.Instance.setDoor();
        }
        //WSAD  TAB背包   E/右键使用  F/左键交互（范围内）
    }
}
public enum openKeyPage
{
    none,
    bag,    //背包(类
    box,    //箱子
    desk,   //书桌
    bed,    //床
    pot,    //锅
    cook,
    questSign,  //任务板
    shop,
}
