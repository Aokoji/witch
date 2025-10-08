using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using customEvent;
using System;

public class HeaderPanel : PanelBase
{
    public Text day;
    public Text month;
    public Text times;
    public Text week;
    public Text weather;
    public Image weatherimg;

    public GameObject moneybar;
    public Text moneytext;
    public Text moneyadd;
    public Text moneyminus;

    public GameObject zhuangtaiBar;
    public Image hpline;
    public Image mpline;
    public Text hptext;
    public Text mptext;
    public GameObject txtRoot;
    public Text changeText;

    public GameObject questBar;
    public Text questContext;

    public ui_bottomBar bottomBar;
    public ui_header_getItem_ScrollNode getitemNode;
    //未播放提示
    Queue<tagshowMess> willShowQuest;
    Queue<Vector2Int> willShowItemGet;

    bool pageActive;

    class tagshowMess
    {
        public int stype;  //弹窗类型 0默认文字，1特殊（任务完成）（显示方式不同）
        public string context;
        public tagshowMess(string c,int t)
        {
            context = c;stype = t;
        }
    }

    public override void init()
    {
        base.init();
        bottomBar.initList();
        moneybar.SetActive(false);
        questBar.SetActive(false);
        zhuangtaiBar.SetActive(false);
        willShowQuest = new Queue<tagshowMess>();
        willShowItemGet = new Queue<Vector2Int>();
        getitemNode.initData();
        isshowmoney = false;
        pageActive = true;
        txtRoot.SetActive(false);
    }
    public override void registerEvent()
    {
        base.registerEvent();
        EventAction.Instance.AddEventGather(eventType.onPageOpen, openbag);
        EventAction.Instance.AddEventGather(eventType.onPageClose, closebag);
        EventAction.Instance.AddEventGather(eventType.resetHeaderBottom, resetBottomBar);
    }

    //日常设置时间（当天
    public void settimeNormal(int hour,int clock)
    {
        if (hour < 10)
            times.text = string.Format( "0{0}:{1}",hour,clock==0?"00":"30");
        else
            times.text = string.Format("{0}:{1}", hour, clock == 0 ? "00" : "30");
    }
    //太晚了
    public void settimeLater()
    {
        times.text = "深夜";
    }
    //新一天
    public void setnewDay()
    {
        var data = PlayerManager.Instance.GetPlayerData();
        month.text = season[data.month-1];
        day.text = data.day.ToString();
        week.text = weekTrans[data.week-1];
    }
    string[] season = {"春", "夏", "秋", "冬" };
    string[] weekTrans = { "星期一", "星期二", "星期三", "星期四", "星期五", "星期六", "星期日" };

    void openbag()
    {
        pageActive = false;
        bottomBar.gameObject.SetActive(false);
        getitemNode.setHeaderHideActiveNode();
        questBar.SetActive(false);
    }
    void closebag()
    {
        pageActive = true;
        bottomBar.resetList();
        bottomBar.gameObject.SetActive(true);
        showQuestwillQueueTip();
        if (willShowItemGet.Count > 0)
            StartCoroutine(showItemGetWillQueueTip());
    }
    //刷新快捷栏
    public void resetBottomBar()
    {
        bottomBar.resetList();
    }
    #region  状态栏
    //显示状态栏（全刷新同

    bool isuseStateBar;
    public void showZhuangtai()
    {
        zhuangtaiBar.SetActive(true);
        zhuangtaiBar.GetComponent<CanvasGroup>().alpha = 1;
        isuseStateBar = true;
        refreshHp();
        refreshMp();
    }
    void thoughStateBar()
    {
        if(!isuseStateBar)
            AnimationTool.playAnimation(zhuangtaiBar, "header_stateBarShow2sec");
    }


    public void refreshHp(int changeNum = 0)
    {
        var dat = PlayerManager.Instance.GetPlayerData();
        hptext.text = dat.hpcur + "/" + dat.hpmax;
        hpline.fillAmount = (float)dat.hpcur / dat.hpmax;
        if (changeNum != 0)
        {
            changeText.text = changeNum.ToString();
            if (changeNum > 0) changeText.color = ConfigConst.color_green_complete;
            else changeText.color = ConfigConst.color_red_undo;
            AnimationTool.playAnimation(txtRoot, "txtChangeAnim", false, () => { txtRoot.SetActive(false); });
        }
        thoughStateBar();
    }
    public void refreshMp(int changeNum = 0)
    {
        var dat = PlayerManager.Instance.GetPlayerData();
        mptext.text = dat.mpcur + "/" + dat.mpmax;
        mpline.fillAmount = (float)dat.mpcur / dat.mpmax;
        if (changeNum != 0)
        {
            changeText.text = changeNum.ToString();
            if (changeNum > 0) changeText.color = ConfigConst.color_green_complete;
            else changeText.color = ConfigConst.color_red_undo;
            AnimationTool.playAnimation(txtRoot, "txtChangeAnim2", false, () => { txtRoot.SetActive(false); });
        }
        thoughStateBar();
    }
    public void hideZhuangtai() { zhuangtaiBar.SetActive(false); isuseStateBar = false; }
    #endregion

    bool isshowmoney;
    public void addMoney(int num)
    {
        //播动画
        int mon = PlayerManager.Instance.GetPlayerData().money;
        moneytext.text = mon.ToString();
        if (num > 0)
        {
            moneyadd.text = num.ToString();
            AnimationTool.playAnimation(moneybar, isshowmoney ? "mplus2" : "mplus", false, () => { isshowmoney = false; });
            isshowmoney = true;
        }
        else
        {
            moneyminus.text = num.ToString();
            AnimationTool.playAnimation(moneybar, isshowmoney ? "mminus2" : "mminus", false, () => { isshowmoney = false; });
            isshowmoney = true;
        }
    }

    #region 任务提示相关
    //新任务提示（同时检测是否可显示
    public void addQuestWillTip(string content,int stype=0)
    {
        willShowQuest.Enqueue(new tagshowMess(content, stype));
        if (pageActive)
            showQuestwillQueueTip();
    }
    //任务进度提示(怪物，收集，特殊进度
    void showQuestwillQueueTip()
    {
        if (willShowQuest.Count > 0)
        {
            var aa= willShowQuest.Dequeue();
            if (aa.stype == 0)
            {
                questContext.text = aa.context;
                AnimationTool.playAnimation(questBar, "headerQuestBarShow", false, showQuestwillQueueTip);
            }
            else
            {

            }
        }
    }
    #endregion

    #region 物品获得提示
    public void addItemGetWillTip(int id,int num)
    {
        willShowItemGet.Enqueue(new Vector2Int(id, num));
        if (pageActive)
            StartCoroutine(showItemGetWillQueueTip());

    }
    IEnumerator showItemGetWillQueueTip()
    {
        while (willShowItemGet.Count > 0)
        {
            if (!pageActive) break;
            var nums = willShowItemGet.Dequeue();
            var dat = Config_t_Item.getOne(nums.x);
            if (nums.y > 0)
                getitemNode.showItem(TranslateConfig.getTranslate(dat.sname) + "+" + nums.y);
            else
                getitemNode.showItem(TranslateConfig.getTranslate(dat.sname) + nums.y);
            yield return null;
        }
    }
    #endregion

    //plot控制整体显隐
    public void setHeaderActice(bool active)
    {
        gameObject.SetActive(active);
        pageActive = active;
        if (active)
        {
            showQuestwillQueueTip();
            if(willShowItemGet.Count > 0)
                StartCoroutine(showItemGetWillQueueTip());
        }
        else
        {
            getitemNode.setHeaderHideActiveNode();
            questBar.SetActive(false);
        }
    }

    public override void unregisterEvent()
    {
        base.unregisterEvent();
        EventAction.Instance.RemoveAction(eventType.onPageOpen, openbag);
        EventAction.Instance.RemoveAction(eventType.onPageClose, closebag);
    }
}
