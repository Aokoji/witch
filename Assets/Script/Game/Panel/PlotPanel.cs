using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using customEvent;
using System.Xml.Linq;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;
using UnityEditor;
using static UnityEditor.SceneView;

public class PlotPanel : PanelBase
{
    public CanvasGroup root;
    public Button bgnext;       //点击背景图
    public GameObject dialogBar;    //对话框
    public Text dialogText;     //对话内容

    public Text dialogName1;     //说话者名字
    public Image dialogIcon1;    //说话者图标(父级

    public Image dialogIcon2;    //说话者图标2(父级
    public Text dialogName2;    //说话者名字2

    public ui_dialog_ScrollNode scroll; //对话选项
    public UI_plotGift_Pop giftPanel;   //赠送选项

    Action callback;

    Color gray = new Color(0.7f,0.7f,0.7f);
    Color normal = new Color(1, 1, 1, 1);
    //List<int> willtalklist;//记录即将使用的对话选项表 //0退出，-1对话，-2赠送，id任务guid
    t_Plot curplotRank; //当前小剧情对话数据
    bool isPointing;    //正在打字

    public class dialogMessData
    {
        public dialogMessData(string tit,talkEnum st)
        {
            title = tit;
            stype = st;
        }
        public int guid;    //id任务guid,有关联的话
        public string title;
        public talkEnum stype;  
        public int mess1;   //可能传递的数据
        public bool isfavor;    //好感（特殊边框）
    }
    List<dialogMessData> curTalkChooseMess;     //当次对话需要的数据（每一个选项）
    dialogMessData curTagBar_data;  //当前选择或操作下的选项数据。
    public enum talkEnum
    {
        退出=0,
        对话=-1,
        赠送=-2,
        个人任务=-3,
        好感任务=-4,
        未完成任务=-5,
        相关任务=-6,
    }

    public override void initData()
    {
        dialogIcon1.gameObject.SetActive(false);
        dialogIcon2.gameObject.SetActive(false);
        curTalkChooseMess = new List<dialogMessData>();
        scroll.initData();
        scroll.gameObject.SetActive(false);
        giftPanel.initData(giftSuccess, giftBack);
        giftPanel.gameObject.SetActive(false);
        dialogBar.SetActive(false);
        root.alpha = 1;
        bgnext.onClick.AddListener(() => { 
            callback?.Invoke();
        });
        isPointing = false;
    }

    Action talkendAction;       //endaction赋值自带退出plot
    #region NPC对话交互可选项----
    NpcNormalData curdata;  //当前交互npc
    //日常对话，复杂逻辑 //分析可执行选项
    public void plotEasyTalk(NpcNormalData aboutdata,Action endaction)
    {
        callback = plotSelfShowChoose;    //变成内循环
        talkendAction = endaction;
        curdata = aboutdata;
        curTalkChooseMess.Clear();

        wholeContent = TranslateConfig.getTranslate(curdata.getFrontPlot());
        dialogText.text = "";
        dialogBar.SetActive(true);

        bgnext.gameObject.SetActive(true);
        curplotRank = null;
        dialogIcon1.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), curdata._data.imagepath);
        dialogName1.text = curdata._data.sname;
        dialogIcon1.color = normal;
        dialogIcon2.gameObject.SetActive(false);
        dialogIcon1.gameObject.SetActive(true);
        isPointing = true;
        curTagBar_data = null;
        StartCoroutine(talkPointerShow(plotSelfShowChoose));
    }
    //分析并显示可操作选项
    void plotSelfShowChoose()
    {
        if (isPointing)
            quickShowTalk();
        curTalkChooseMess.Clear();
        //对话闲聊选项
        curTalkChooseMess.Add(new dialogMessData(TranslateConfig.getTranslate(ConfigConst.txt_talkChoose_talk), talkEnum.对话));
        if (!curdata.giftCheck())//赠送礼物选项
            curTalkChooseMess.Add(new dialogMessData(TranslateConfig.getTranslate(ConfigConst.txt_talkChoose_gift), talkEnum.赠送));
        //相关任务，包含关联，主动发布
        int did = 0;
        foreach(var i in curdata.getConfig().aboutQuest)
        {
            var q = QuestManager.Instance.getTakingQuest(i);
            //坏档检测（关联错误，主动删除关联继续循环
            if (q == null)
            {
                did = i;    //一次删除一个（节省list
                Debug.LogWarning("坏档存在，关联npc：" + curdata._data.sname);
                continue;
            }
            var dd = new dialogMessData(string.Format(TranslateConfig.getTranslate(ConfigConst.txt_talkChoose_quest), TranslateConfig.getTranslate(q._data.title)), talkEnum.相关任务);
            dd.guid = q.guid;
            curTalkChooseMess.Add(dd);
        }
        if(did>0)
            curdata.getConfig().aboutQuest.Remove(did);
        //个人任务
        int selfid = curdata.getConfig().needQuest;
        if (selfid != 0)
        {
            if (!curdata.getConfig().aboutQuest.Contains(selfid))
            {
                curTalkChooseMess.Add(new dialogMessData(TranslateConfig.getTranslate(ConfigConst.txt_talkSelfQuest), talkEnum.个人任务));
            }
        }
        //好感任务
        int selfQuest = curdata.checkFavorLevelQuest();
        if (selfQuest != 0)
        {
            var q1 = new dialogMessData(TranslateConfig.getTranslate(ConfigConst.txt_talkFavorQuest), talkEnum.好感任务);
            q1.isfavor = true;
            curTalkChooseMess.Add(q1);
        }
        //没事
        curTalkChooseMess.Add(new dialogMessData(TranslateConfig.getTranslate(ConfigConst.txt_talkChoose_nothing), talkEnum.退出));
        bgnext.gameObject.SetActive(false);
        scroll.gameObject.SetActive(true);
        scroll.showItems(curTalkChooseMess, onChooseClick);
    }
    #endregion
    #region 铁匠商店选项
    public void showShopIronTalk()
    {
        callback = showShopIronChoose;    //变成内循环
        curTalkChooseMess.Clear();
        var pd = Config_t_Plot.getOne(ConfigConst.talkID_IronShopFront);
        plotNext2(pd, null, showShopIronChoose);

    }
    void showShopIronChoose()
    {
        if (isPointing)
            quickShowTalk();
        bgnext.gameObject.SetActive(false);
        curTalkChooseMess.Add(new dialogMessData(TranslateConfig.getTranslate(ConfigConst.txt_talkShop), talkEnum.退出));
        curTalkChooseMess.Add(new dialogMessData(TranslateConfig.getTranslate(ConfigConst.txt_ironTalkChooseGemLvup), talkEnum.退出));
        curTalkChooseMess.Add(new dialogMessData(TranslateConfig.getTranslate(ConfigConst.txt_ironTalkChooseInlay), talkEnum.退出));
        curTalkChooseMess.Add(new dialogMessData(TranslateConfig.getTranslate(ConfigConst.txt_ironTalkChooseDestroy), talkEnum.退出));
        scroll.gameObject.SetActive(true);
        //scroll.showItems(addlist, onChooseShopIron);
    }
    void onChooseShopIron(int index)
    {
        scroll.gameObject.SetActive(false);
        if (index == 0)
        {//商店
            EventAction.Instance.TriggerAction(eventType.plotComplete);
            PanelManager.Instance.OpenPanel(E_UIPrefab.NormalShop_I, new object[] { SHOPTYPE.铁匠 });
        }
        else if (index == 1)
        {//宝石升级

        }
        else if (index == 2)
        {//镶嵌
            EventAction.Instance.TriggerAction(eventType.controlOpen);
            EventAction.Instance.TriggerAction(eventType.plotComplete);
            PanelManager.Instance.OpenPanel(E_UIPrefab.EquipPanel);
        }
        else
        {//摘除
            EventAction.Instance.TriggerAction(eventType.controlOpen);
            EventAction.Instance.TriggerAction(eventType.plotComplete);
            PanelManager.Instance.OpenPanel(E_UIPrefab.EquipPanel_Des);
        }
    }
    #endregion

    #region 显示选项卡   1对话多操作  2接受任务   3放弃任务
    //点击事件（选择对话操作   待选择操作
    void onChooseClick(dialogMessData dat)
    {
        scroll.gameObject.SetActive(false);
        curTagBar_data = dat;
        QuestData qdata = null;
        //定位willtalklist
        switch (dat.stype)
        {
            case talkEnum.退出:
                talkendAction?.Invoke();
                break;
            case talkEnum.对话:
                curdata.setTalked();
                int talk = curdata.getTodayTalkID();
                if (talk == ConfigConst.npcTalk_fishRodPlotID) isfishrodTalk = true;
                curplotRank = Config_t_Plot.getOne(talk);
                callback = readPlotNext;
                plotNext2(curplotRank, curdata._data);
                break;
            case talkEnum.相关任务:
                qdata = QuestManager.Instance.getTakingQuest(dat.guid);
                //分辨是否是发布人（发布：主动交互任务，非发布：关联关系
                if (qdata != null)
                {
                    if (qdata._data.questType == (int)QUEST_TYPE.交谈)
                    {//交谈关联
                        for (int k = 0; k < qdata.needID.Count; k++)
                        {
                            if (curdata.npcid == qdata.needID[k])
                            {
                                qdata.compCounts[k] = 1;
                                PanelManager.Instance.getheader().addQuestWillTip(TranslateConfig.getTranslate(curdata._data.sname) + "：1/1");
                                //卸载相关
                                curdata.getConfig().aboutQuest.Remove(qdata.guid);
                                if (QuestManager.Instance.checkQuestComplete(qdata))
                                    QuestManager.Instance.questCompleteSubmit(qdata);   //对话任务完成会自动推进
                                curplotRank = Config_t_Plot.getOne(qdata.talkExtra[k]);
                                callback = readPlotNext;
                                plotNext2(curplotRank, curdata._data);
                                break;
                            }
                        }
                    }
                    else if (qdata.isfinish)
                    {//强制完成
                        int aa = specialQuestCheck(qdata._data.id);
                        QuestManager.Instance.questCompleteSubmit(qdata);
                        curplotRank = Config_t_Plot.getOne(aa == 0 ? qdata._data.talkplot : aa);
                        callback = readPlotNext;
                        plotNext2(curplotRank, curdata._data);
                    }
                    else
                    {//非交谈，非强制，     目前只有发布方
                        if (QuestManager.Instance.checkQuestComplete(qdata, curdata.npcid))
                        {//标识完成对话
                            if (QuestManager.Instance.questCompleteSubmit(qdata))
                            {
                                int aa = specialQuestCheck(qdata._data.id);
                                curplotRank = Config_t_Plot.getOne(aa == 0 ? qdata._data.talkplot : aa);
                                callback = readPlotNext;
                                plotNext2(curplotRank, curdata._data);
                            }
                            else
                            {//完成但包满的对话
                                curplotRank = Config_t_Plot.getOne(ConfigConst.plot_bagfullDialog);
                                callback = readPlotNext;
                                plotNext2(curplotRank, curdata._data);
                            }
                        }
                        else
                        {//未完成对话
                            //if (qdata._data.isGive) ;   //+++未完成且可放弃任务，会额外弹窗
                            curplotRank = Config_t_Plot.getOne(qdata._data.talknoplot);
                            callback = readPlotNext;
                            plotNext2(curplotRank, curdata._data);
                        }
                    }
                }
                else
                    Debug.Log("交互任务报空！");
                break;
            case talkEnum.赠送:
                //赠送反悔会回到选择界面(显隐）
                root.alpha = 0.8f;
                giftPanel.resetShowList();
                giftPanel.gameObject.SetActive(true);
                break;
            case talkEnum.个人任务:
                //个人    传递来的时候不自带guid
                curTagBar_data.guid = curdata.getConfig().needQuest;
                curplotRank = Config_t_Plot.getOne(Config_t_Quest.getOne(curTagBar_data.guid).talkFront);
                callback = readPlotNext;
                plotNext2(curplotRank, curdata._data);
                break;
            case talkEnum.好感任务:
                //好感
                curTagBar_data.guid = curdata.checkFavorLevelQuest();
                curplotRank = Config_t_Plot.getOne(Config_t_Quest.getOne(curTagBar_data.guid).talkFront);
                callback = readPlotNext;
                plotNext2(curplotRank, curdata._data);
                break;
        }
    }
    void chooseQuestGiveUp(int index)
    {
        scroll.gameObject.SetActive(false);
        if (index == 0)
        {//放弃
            //curplotRank = Config_t_Plot.getOne(QuestManager.Instance.getTakingQuest(chooseTakeID)._data.talkGiveup);
            callback = readPlotNext;
            //QuestManager.Instance.giveupQuest(chooseTakeID);
            plotNext2(curplotRank, curdata._data);
        }
        else
        {
            talkendAction?.Invoke(); //结束
        }
    }
    Action chooseActA;  //ab选项自定事件
    Action chooseActB;
    void showChooseDialog(bool isyes)
    {//AB选项对话界面
        if (isyes) chooseActA?.Invoke();
        else chooseActB?.Invoke();
    }
    #endregion
    void readPlotNext() //待解决
    {
        if (isPointing)
        {
            quickShowTalk();
            return;
        }
        if (curplotRank.pointto == -1)
        {//理论上是结束的标识
            if (isfishrodTalk)
                BagManager.Instance.getItemBag(10, 1, true, true);
            BoxManager.Instance.mainCamera.resetCamPlayer();    //默认重置一下玩家视角
            talkendAction?.Invoke(); //结束
        }
        else if (curplotRank.pointto == -2)
        {//配表中的是否选项     是否只指向对话
         //检查结束类型
            List<string> addlist = new List<string>();
            switch (curplotRank.switchType)
            {
                case 0:break;   //无操作默认值
                case 1://接受任务
                    //无配置则默认确定与否文本+++
                    addlist.Add(TranslateConfig.getTranslate(ConfigConst.tip_questControlConfirm));
                    addlist.Add(TranslateConfig.getTranslate(ConfigConst.tip_questControlUnConfirm));
                    chooseActA = () => {    //接受任务
                        scroll.gameObject.SetActive(false);
                        curplotRank = Config_t_Plot.getOne(curplotRank.switchYes);
                        callback = readPlotNext;
                        QuestManager.Instance.takeActiveQuest(curTagBar_data.guid);
                        plotNext2(curplotRank, curdata._data);
                    };
                    chooseActB = () => {    //不接受（只对话
                        curplotRank = Config_t_Plot.getOne(curplotRank.switchNo);
                        callback = readPlotNext;
                        plotNext2(curplotRank, curdata._data);
                    };
                    break;  
                case 2://放弃任务
                    //无配置则默认确定与否文本+++
                    addlist.Add(TranslateConfig.getTranslate(ConfigConst.tip_questControlGiveup));
                    addlist.Add(TranslateConfig.getTranslate(ConfigConst.tip_questControlUnGiveup));
                    chooseActA = () => {    //放弃任务
                        scroll.gameObject.SetActive(false);
                        curplotRank = Config_t_Plot.getOne(curplotRank.switchYes);
                        callback = readPlotNext;
                        QuestManager.Instance.giveupQuest(curTagBar_data.guid);
                        plotNext2(curplotRank, curdata._data);
                    };
                    chooseActB = () => {    //没事
                        talkendAction?.Invoke(); //结束
                    };
                    break;   
            }
            bgnext.gameObject.SetActive(false);
            scroll.showTwoChoose(addlist, showChooseDialog);
            scroll.gameObject.SetActive(true);
        }
        else
        {//其他情况为连续剧情
            curplotRank = Config_t_Plot.getOne(curplotRank.pointto);
            //plotNext2(curplotRank, curdata._data);  //?
            plotNext2(curplotRank, null);
        }
    }

    void giftSuccess(int giveid)
    {
        root.alpha = 1;
        scroll.gameObject.SetActive(false);
        bgnext.gameObject.SetActive(true);
        giftPanel.gameObject.SetActive(false);
        if(BagManager.Instance.deleteOneItem(giveid, 1, true))
        {
            int plot = curdata.getNewGift(giveid);
            //进行好感对话
            curplotRank = Config_t_Plot.getOne(plot);
            callback = readPlotNext;
            plotNext2(curplotRank,curdata._data);
        }
        else
        {
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_error_itemNotEnough));
            talkendAction?.Invoke();
        }
    }
    void giftBack()
    {
        root.alpha = 1;
        scroll.gameObject.SetActive(true);
        giftPanel.gameObject.SetActive(false);
        bgnext.gameObject.SetActive(false);
    }

    string wholeContent;

    //内部自用循环
    void plotNext2(t_Plot dat,t_Npc npc=null,Action overact=null)
    {
        if (dat.iscam)
        {//新增cam移动
            root.gameObject.SetActive(false);
            if (dat.camMoveX == 0 && dat.camMoveY == 0)
                BoxManager.Instance.mainCamera.setCamFocusPlayerBack(readPlotNext);
            else
                //相机移动
                BoxManager.Instance.mainCamera.setCamFocus(new Vector3(dat.camMoveX, dat.camMoveY, -10), readPlotNext);
            return;
        }
        root.gameObject.SetActive(true);
        bgnext.gameObject.SetActive(true);
        if (dat.isclear)
        {
            dialogIcon1.gameObject.SetActive(false);
            dialogIcon2.gameObject.SetActive(false);
        }
        //对话
        wholeContent = TranslateConfig.getTranslate(dat.context);
        dialogText.text = "";
        dialogBar.SetActive(true);
        //图片(出场人物
        if (dat.showact == -1 || dat.showact==0)
        {//0代表没有出场人物
            setImageGray(dialogIcon1, true);
            setImageGray(dialogIcon2, true);
        }
        else
        {
            if (npc == null)
                npc = Config_t_Npc.getOne(dat.showact);
            if (dat.direct == 1)
            {
                dialogIcon1.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), npc.imagepath + dat.actSmall);
                dialogName1.text = npc.sname;
                setImageGray(dialogIcon1, false);
                if (dialogIcon2.gameObject.activeSelf)
                    setImageGray(dialogIcon2, true);
            }
            else
            {
                dialogIcon2.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), npc.imagepath + dat.actSmall);
                dialogName2.text = npc.sname;
                setImageGray(dialogIcon2, false);
                if (dialogIcon1.gameObject.activeSelf)
                    setImageGray(dialogIcon1, true);
            }
        }
        isPointing = true;
        StartCoroutine(talkPointerShow(overact));
    }
    void setImageGray(Image img, bool isgray)
    {
        if (isgray)
        {
            img.color = gray;
            img.GetComponent<CanvasGroup>().alpha = 0.8f;
        }
        else
        {
            img.color = normal;
            img.GetComponent<CanvasGroup>().alpha = 1;
            img.gameObject.SetActive(true);
        }
 
    }
    IEnumerator talkPointerShow(Action callback)
    {
        foreach (var i in wholeContent.ToCharArray())
        {
            if (!isPointing)
            {
                dialogText.text = wholeContent;
                yield break;
            }
            dialogText.text += i;
            //打字音效
            yield return new WaitForSeconds(0.1f);
        }
        isPointing = false;
        //正常显示完成
        callback?.Invoke();
    }
    //快速对话
    void quickShowTalk()
    {
        isPointing = false;
    }

    //标准流程里的next
    public void plotnext(t_Plot dat, Action act)
    {//执行当前id的plot（从manager调动
        curplotRank = dat;
        talkendAction = act;
        callback = readPlotNext;
        plotNext2(dat);
    }
    public void plotOnce(t_Plot dat,Action act)
    {
        curplotRank = dat;
        talkendAction = act;
        callback = () =>
        {
            if (isPointing)
            {
                quickShowTalk();
                return;
            }
            act?.Invoke();
        };
        plotNext2(dat);
    }
    //一次性值
    bool isfishrodTalk;
    //特殊任务检测（对话分支）
    int specialQuestCheck(int questid)
    {
        if (questid == 18)   //特定村长寻人对话
        {
            if (PlayerManager.Instance.GetPlayerData().isfoundTobin)
                return 84;  //固定对话
        }
        return 0;
    }
}
