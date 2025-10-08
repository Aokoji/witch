using customEvent;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//剧情演绎基类（独立场景）
public class PlotSingleBase : MonoBehaviour
{
    public Transform cameraFather;
    public Transform npcFather;
    public Transform mapFather;

    protected t_PlotMain pmain; //数据
    protected Action endaction;
    protected PlotCamera cameranode;
    protected GameObject sceneAnim;

    protected Dictionary<int, PlotActBase> npcDic;
    protected int pointID;

    public virtual void startPlot(int mainid,Action endback)
    {
        npcDic = new Dictionary<int, PlotActBase>();
        if (mainid != 0)
        {
            pmain = Config_t_PlotMain.getOne(mainid);
            if (pmain.loadmap != 0)
                loadmap(pmain.loadmap);
            if (cameranode == null)
            {
                var obj = AssetManager.loadAsset<GameObject>("ui/game/plot/plotcamera");    //A类简单相机
                var t = Instantiate(obj);
                t.transform.SetParent(cameraFather);
                t.transform.localScale = Vector3.one;
                t.transform.position = new Vector3(pmain.camX, pmain.camY, -10);
                cameranode = t.GetComponent<PlotCamera>();
                cameranode.initCamera();
            }
            cameranode.transform.position = new Vector3(pmain.camX, pmain.camY, -10);
            cameranode.gameObject.SetActive(true);
            if (pmain.showActid != "")
            {
                string[] idstr = pmain.showActid.Split('|');
                string[] posstr = pmain.showPos.Split('|');
                string[] dirstr = pmain.showDirect.Split('|');
                for (int i = 0; i < idstr.Length; i++)
                {
                    int index = int.Parse(idstr[i]);
                    string[] possp = posstr[i].Split('#');
                    createNpc(index);
                    npcDic[index].transform.position = new Vector3(float.Parse(possp[0]), float.Parse(possp[1]));
                    npcDic[index].setDirect(int.Parse(dirstr[i]));
                }
            }
            if (pmain.frontAnim > 0)
                sceneAnim = PanelManager.Instance.loadPlotAnimScene(pmain.frontAnim);
            pointID = pmain.startpoint;
        }
        endaction = endback;
        rollPlot();
    }
    protected virtual void rollStart() { }
    protected void plotEndPlay()
    {//调了就结束
        PanelManager.Instance.showFade(() =>
        {
            endaction?.Invoke();
            destroy();
        });
    }
    protected virtual void plotCustomEndPlay() { plotEndPlay(); }
    protected void rollPlot()
    {
        if (sceneAnim != null)
        {
            AnimationTool.playAnimator2(sceneAnim, "plotanim", () =>
            {
                Destroy(sceneAnim);
                sceneAnim = null;
                rollPlot();
            });
            return;
        }
        if (pointID == -1)
        {
            plotCustomEndPlay();
            return;
        }
        rollStart();
        curplot = Config_t_Plot.getOne(pointID);
        pointID = curplot.pointto;
        PanelManager.Instance.hidePlot();
        //并行
        if (curplot.runother)
        {
            /*if (curplot.runlater > 0)
                RunSingel.Instance.laterDo(curplot.runlater, () => { rollLinePlot(curplot.runid); });
            else
                rollLinePlot(curplot.runid);*/
        }
        //检查行为
        if (curplot.iscam)
        {//相机移动
            PanelManager.Instance.hidePlot();
            //相机移动
            cameranode.setCameraMove(new Vector3(curplot.camMoveX, curplot.camMoveY,-10), rollPlot);
        }
        else if (curplot.isanim)
        {//人物动画
            if (!npcDic.ContainsKey(curplot.showact))
                createNpc(curplot.showact);
            npcDic[curplot.showact].setAnimAct(curplot.actanim, rollPlot);
        }
        else if (curplot.context != "")
        {//段剧情
            PanelManager.Instance.showOnecPanel(curplot, rollPlot);
        }
        else if (curplot.actspeed > 0)
        {//npc行动
            if (!npcDic.ContainsKey(curplot.showact))
                createNpc(curplot.showact);
            Vector2 start1 = new Vector2(curplot.startX, curplot.startY);
            Vector2 end1 = new Vector2(curplot.endX, curplot.endY);
            if (start1 != Vector2.zero)
                npcDic[curplot.showact].transform.position = start1;
            npcDic[curplot.showact].setTargetMove(end1, curplot.actspeed, rollPlot);
        }
    }

    protected void rollLinePlot(int plotid)
    {
        if (plotid == -1)
        {
            return;
        }
        var dat = Config_t_Plot.getOne(plotid);
        if (dat.runother)
        {
            /*if (dat.runlater > 0)
                RunSingel.Instance.laterDo(dat.runlater, () => { rollLinePlot(dat.runid); });
            else
                rollLinePlot(dat.runid);*/
        }
        //检查行为
        if (dat.iscam)
        {//相机移动
            PanelManager.Instance.hidePlot();
            //相机移动
            cameranode.setCameraMove(new Vector3(dat.camMoveX, dat.camMoveY), () => { rollLinePlot(dat.pointto); });
        }
        else if (dat.isanim)
        {//人物动画
            if (!npcDic.ContainsKey(dat.showact))
                createNpc(dat.showact);
            npcDic[dat.showact].setAnimAct(dat.actanim, () => { rollLinePlot(dat.pointto); });
        }
        else if (dat.context != "")
        {//段剧情
            PanelManager.Instance.showOnecPanel(dat, () => { rollLinePlot(dat.pointto); });
        }
        else if (dat.actspeed > 0)
        {//npc行动
            if (!npcDic.ContainsKey(dat.showact))
                createNpc(dat.showact);
            Vector2 start1 = new Vector2(dat.startX, dat.startY);
            Vector2 end1 = new Vector2(dat.endX, dat.endY);
            if (start1 != Vector2.zero)
                npcDic[dat.showact].transform.position = start1;
            npcDic[dat.showact].setTargetMove(end1, dat.actspeed, () => { rollLinePlot(dat.pointto); });
        }
    }


    //================================工具方法
    t_Plot curplot;
    protected GameObject curmap;
    protected void loadmap(int id)
    {
        if (curmap != null)
            Destroy(curmap);
        var obj = AssetManager.loadAsset<GameObject>("ui/game/MapSquare" + id);
        var t = Instantiate(obj);
        t.transform.SetParent(mapFather);
        t.transform.localScale = Vector3.one;
        t.transform.localPosition = Vector3.zero;
        t.transform.SetAsFirstSibling();
        curmap = t;
    }
    //创建单个npc
    void createNpc(int plotnpcid)
    {
        var b = AssetManager.loadAsset<GameObject>(ConfigConst.plotEntityPath + plotnpcid);
        var result = Instantiate(b).GetComponent<PlotActBase>();
        result.transform.SetParent(npcFather);
        result.initData();
        npcDic.Add(plotnpcid, result);
    }
    protected void destroy()
    {
        Destroy(gameObject);
    }
}
