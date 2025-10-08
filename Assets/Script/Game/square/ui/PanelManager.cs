using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;

public class PanelManager : CSingel<PanelManager>
{
    public string curEnmu { get; private set; }
    private PanelBase curPanel;

    private Stack<PanelBase> panelStack = new Stack<PanelBase>();
    //头
    private HeaderPanel header;

    Transform basePanel;
    GameObject shadow;
    public GameObject maincanvas;
    public RectTransform canvasRect;

    MovieController movie;

    public ui_usetool uitool;   //ui万用工具

    private string PANEL_PATH = "ui/panel/";
    public bool isclearPanelStack() { return panelStack.Count == 0; }

    public void init()
    {
        maincanvas = GameObject.Find("Canvas");
        canvasRect = maincanvas.GetComponent<RectTransform>();
        basePanel = maincanvas.transform.Find("BasePanel");
        shadow = maincanvas.transform.Find("shadow").gameObject;
        movie = new MovieController();
        panelUnlock();
        initEvent();
        loadSupplyPop();
    }
    private void initEvent()
    {
        //EventAction.Instance.AddEventGather<string>(eventType.changePanel_S, changePanel);
        //EventAction.Instance.AddEventGather(eventType.panelChangeLoadingComplete, changPanelWithLoadingComplete);
        EventAction.Instance.AddEventGather(eventType.plotComplete, exitPlot);
    }
    #region 功能
    object[] objdata;
    public void OpenPanel(E_UIPrefab pop, object[] obj = null)
    {
        if (curEnmu == pop.ToString()) return;
        EventAction.Instance.TriggerAction(eventType.onPageOpen);
        curEnmu = pop.ToString();
        objdata = obj;
        RunSingel.Instance.runTimer(enterPanel2());
    }
    IEnumerator enterPanel2()
    {
        if (curPanel != null) curPanel.Dispose();
        var obj = AssetManager.loadAsset<GameObject>(PANEL_PATH + curEnmu.ToString());
        var t = UnityEngine.Object.Instantiate(obj);
        t.transform.SetParent(basePanel, false);
        PanelBase panel = t.GetComponent<PanelBase>();
        curPanel = panel;
        curPanel.PanelName = curEnmu;
        while (panel == null)
            yield return null;
        curPanel.init(objdata);
        EventAction.Instance.TriggerAction(eventType.panelChangeLoadingComplete);
    }
    //主动关闭
    public void DisposePanel2()
    {
        if (curPanel!=null)
            curPanel.Dispose();
        curEnmu = "";
        curPanel = null;
        hideMessTip();
        EventAction.Instance.TriggerAction(eventType.onPageClose);   //显示快捷栏，解放按键等功能
    }
    #region 旧的openpanel，实现退出栈
    public void ChangePanel(E_UIPrefab pop, object[] obj = null)
    {
        if (panelStack.Count <= 0)
        {
            Debug.LogError("退出界面错误，退栈为空");
            return;
        }
        panelStack.Pop();
        curPanel.Dispose();
        curEnmu = "";
        curPanel = null;
        OpenPanel(pop, obj);
    }
    public void ChangeScenePanel(E_UIPrefab pop, object[] obj = null)
    {
        while (panelStack.Count > 0)
        {
            panelStack.Pop().Dispose();
        }
        curEnmu = "";
        curPanel = null;
        OpenPanel(pop, obj);
    }
    IEnumerator enterPanel()
    {
        //shut wait
        var  obj = AssetManager.loadAsset<GameObject>(PANEL_PATH + curEnmu.ToString());
        //var obj = Resources.Load<GameObject>(curEnmu.ToString());
        var t = UnityEngine.Object.Instantiate(obj);
        t.transform.SetParent(basePanel, false);
        PanelBase panel = t.GetComponent<PanelBase>();
        //if (curPanel != null) curPanel.gameObject.SetActive(false);
        curPanel = panel;
        curPanel.PanelName = curEnmu;
        while(panel==null)
            yield return null;
        ChangePanelComplete();
    }
    public void ChangePanelComplete()
    {
        panelStack.Push(curPanel);
        curPanel.init(objdata);
        EventAction.Instance.TriggerAction(eventType.panelChangeLoadingComplete);
        jumpaction?.Invoke();
        jumpaction = null;
    }
    Action jumpaction;
    public void JumpPanelScene(E_UIPrefab panel,Action callback)
    {
        jumpaction = callback;
        ChangeScenePanel(panel);
    }
    public void RefreshCurPanel()
    {
        if (curPanel != null)
        {
            curPanel.reshow();
        }
    }
    public void DisposePanel()
    {
        if (panelStack.Count <= 0)
        {
            Debug.LogError("退出界面错误，退栈为空");
            return;
        }
        panelStack.Pop();
        curPanel.Dispose();
        if (panelStack.Count > 0)
        {
            curPanel = panelStack.Peek();
            curEnmu = curPanel.PanelName;
            curPanel.gameObject.SetActive(true);
            curPanel.reshow();
        }
        else
        {
            curEnmu = "";
            curPanel = null;
        }
    }
    public void CleanPanel()
    {
        for (int i = panelStack.Count; i > 0; i--)
            panelStack.Pop().Dispose();
        curPanel = null;
        curEnmu = "";
    }
    #endregion
    public void CleanPanel2()
    {
        if (curPanel != null)
            curPanel.Dispose();
        curPanel = null;
        curEnmu = "";
    }

    public UIBase LoadUI(E_UIPrefab pop,string custompath,Transform parent=null)
    {
        var obj = AssetManager.loadAsset<GameObject>(custompath+ pop.ToString());
        var entity = UnityEngine.Object.Instantiate(obj);
        if (null != parent)
        {
            entity.transform.SetParent(parent);
            entity.transform.localScale = Vector3.one;
        }
        UIBase ui = entity.GetComponent<UIBase>();
        return ui;
    }

    //屏蔽点击
    public void panelLock() { shadow.SetActive(true); }
    public void panelUnlock() { shadow.SetActive(false); }

    private GameObject commonParent;
    private void loadSupplyPop()
    {
        commonParent = new GameObject("commonPop");
        commonParent.transform.SetParent(maincanvas.transform);
        commonParent.transform.localPosition = Vector3.zero;
        commonParent.transform.localScale = Vector3.one;
        loadingPanel();
        tip1 = loadtoTips(E_TipPrefab.Tips1);
        tip2 = loadtoTips(E_TipPrefab.Tips2);
        tip3 = loadtoTips(E_TipPrefab.Tips3);
        tip4 = loadtoTips(E_TipPrefab.Tips4);
        messtip = loadtoTips(E_TipPrefab.MessTip);
        messtip2 = loadtoTips(E_TipPrefab.MessTip2);
        loadFadePanel();
        loadcommonUseTool();
    }
    //  ----------------------- loading ----------------------
    private LoadingPanel loading;
    private string COMMON_PATH = "ui/common/";
    private void loadingPanel()
    {
        var entity = AssetManager.loadAsset< LoadingPanel>(COMMON_PATH+E_UIPrefab.Loading.ToString());
        loading = UnityEngine.Object.Instantiate(entity);
        loading.transform.SetParent(commonParent.transform);
        loading.transform.localScale = Vector3.one;
        loading.gameObject.SetActive(false);
    }
    public void LoadingShow(bool show,bool isconect=false)
    {
        if (null != loading) loading.Loading(show, isconect);
    }

    #endregion
    public GameObject createNewPanel(string pagename)
    {
        var obj = AssetManager.loadAsset<GameObject>(PANEL_PATH + pagename);
        var t = UnityEngine.Object.Instantiate(obj);
        return t;
    }
    //加载场景过度功能
    private FadePanel fadepanel;
    private void loadFadePanel()
    {
        var entity = AssetManager.loadAsset<GameObject>(COMMON_PATH + E_UIPrefab.FadePanel.ToString());
        fadepanel = UnityEngine.Object.Instantiate(entity).GetComponent<FadePanel>();
        fadepanel.transform.SetParent(commonParent.transform);
        fadepanel.transform.localScale = Vector3.one;
        fadepanel.transform.localPosition = Vector3.zero;
        fadepanel.gameObject.SetActive(false);
    }
    public void showFade(Action callback,int type=1)
    {
        if (fadepanel != null)
            fadepanel.showFadeIn(callback, type);
    }
    public void showBlackLoadPanel(string showcontext,float showtime,Action callLoad,Action callback)
    {
        if (fadepanel != null)
            fadepanel.showBlackFade(showcontext, showtime, callLoad, callback);
    }
    void loadcommonUseTool()
    {
        var entity = AssetManager.loadAsset<GameObject>(COMMON_PATH + E_TipPrefab.uicommon.ToString());
        uitool = UnityEngine.Object.Instantiate(entity).GetComponent<ui_usetool>();
        uitool.transform.SetParent(commonParent.transform);
        uitool.transform.localScale = Vector3.one;
        uitool.transform.localPosition = Vector3.zero;
        uitool.initData();
    }
    #region tip
    //------------------------ tips ----------------------------
    private TipsBase tip1;
    private TipsBase tip2;
    private TipsBase tip3;
    private TipsBase tip4;
    private TipsBase messtip;
    private TipsBase messtip2;
    TipsBase loadtoTips(E_TipPrefab pe)
    {
        var entity = AssetManager.loadAsset<GameObject>(COMMON_PATH + pe.ToString());
        var od = UnityEngine.Object.Instantiate(entity).GetComponent<TipsBase>();
        od.sinit();
        od.transform.SetParent(commonParent.transform);
        od.transform.localScale = Vector3.one;
        od.transform.localPosition = Vector3.zero;
        od.transform.SetAsLastSibling();
        od.gameObject.SetActive(false);
        return od;
    }
    /// <summary>
    /// 确定告知提示
    /// </summary>
    public void showTips1(string str,Action callback=null)
    {
        tip1.init(str, callback);
        tip1.play();
    }
    /// <summary>
    /// 是否提示板
    /// </summary>
    public void showTips2(string str,Action callback, Action callback2=null)
    {
        tip2.init(str, callback, callback2);
        tip2.setString2("");
        tip2.play();
    }
    public void showTips2(string str,string str2, Action callback, Action callback2 = null)
    {
        tip2.transform.localPosition = Vector3.zero;
        tip2.init(str, callback, callback2);
        tip2.setString2(str2);
        tip2.play();
    }
    /// <summary>
    /// 浅提示
    /// </summary>
    public void showTips3(string str)
    {
        tip3.transform.localPosition = Vector3.zero;
        tip3.init(str);
        tip3.play();
    }
    /// <summary>
    /// 获得物品提示
    /// </summary>
    public void showTips4(List<int> items,string str,Action callback)
    {
        tip4.transform.localPosition = Vector3.zero;
        tip4.playTip4(items, str, callback);
    }
    /// <summary>
    /// 显示物品信息小框，多行item信息显示
    /// </summary>
    public void showMessTip(Vector3 pos, t_Item dat)
    {
        messtip.transform.localPosition = Vector3.zero;
        messtip.messTip(pos, dat);
        messtip.gameObject.SetActive(true);
    }
    public void showMessTipEquip(Vector3 pos,EquipData eqp)
    {
        messtip.transform.localPosition = Vector3.zero;
        messtip.messTipEquip(pos, eqp);
        messtip.gameObject.SetActive(true);
    }
    public void hideMessTip()
    {
        messtip.gameObject.SetActive(false);
        messtip2.gameObject.SetActive(false);
    }
    /// <summary>
    /// 单行普通文本信息
    /// </summary>
    public void showMessTip2(string context, Vector3 pos)
    {
        messtip2.transform.localPosition = Vector3.zero;
        messtip2.messTip2(context, pos);
        messtip2.gameObject.SetActive(true);
    }
    #endregion
    #region plot
    PlotPanel plotsavePanel;    //plot专用临时panel

    public void startNormalTalkAction(int npcid,Action overaction)
    {
        checkPlotPanel();
        plotsavePanel.plotEasyTalk(NpcManager.Instance.getNpcNormalData(npcid),overaction);
    }
    public void startShopTalk_Iron()
    {
        checkPlotPanel();
        plotsavePanel.showShopIronTalk();
    }

    void checkPlotPanel()
    {
        if (plotsavePanel == null)
        {
            var obj = AssetManager.loadAsset<GameObject>(PANEL_PATH + E_UIPrefab.PlotPanel.ToString());
            var t = UnityEngine.Object.Instantiate(obj);
            t.transform.SetParent(basePanel, false);
            plotsavePanel = t.GetComponent<PlotPanel>();
            plotsavePanel.initData();
        }
    }
    public void showPlotPanel(t_Plot plot, Action nextact)
    {
        checkPlotPanel();
        plotsavePanel.gameObject.SetActive(true);
        plotsavePanel.plotnext(plot, nextact);
    }
    public void showOnecPanel(t_Plot plot,Action nextact)
    {//单句剧情
        checkPlotPanel();
        plotsavePanel.gameObject.SetActive(true);
        plotsavePanel.plotOnce(plot, nextact);
    }
    public void hidePlot() { if (plotsavePanel != null) plotsavePanel.gameObject.SetActive(false); }
    void exitPlot() 
    {
        if (plotsavePanel != null)
        {
            plotsavePanel.Dispose(); plotsavePanel = null;
        }
    }
    public GameObject loadPlotAnimScene(int animID)
    {
        var obj = AssetManager.loadAsset<GameObject>("ui/game/plot/plotSceneAnim" + animID);    //加载转场动画
        var t = UnityEngine.Object.Instantiate(obj);
        t.transform.SetParent(basePanel, false);
        t.transform.localScale = Vector3.one;
        return t;
    }
    #endregion

    public void loadGameUI()
    {
        //header
        var obj = AssetManager.loadAsset<GameObject>(PANEL_PATH + "HeaderPanel");
        var t = UnityEngine.Object.Instantiate(obj);
        t.transform.SetParent(basePanel, false);
        header = t.GetComponent<HeaderPanel>();
        header.init(null);

    }
    public HeaderPanel getheader() { return header; }

}
