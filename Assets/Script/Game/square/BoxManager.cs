using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;

public class BoxManager : CSingel<BoxManager>
{
    public bool loadSuccess;

    BoxController boxbase;      //组件基础
    public CameraBase mainCamera;
    public Camera cameraUI;
    TimerSystem timersys;

    public void init()
    {
        loadbase();
        timersys = new TimerSystem();
        timersys.initData();
        mainCamera = Camera.main.GetComponent<CameraBase>();
        cameraUI = GameObject.Find("Cameraui").GetComponent<Camera>();
        loadSuccess = true;
        screenGap = cameraUI.pixelRect.size / 2;
    }
    public Vector2 screenGap;
    Vector2 localpos;
    public Vector2 getCameraUIMousePosition(Vector2 mousepos)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(PanelManager.Instance.canvasRect, mousepos, mainCamera.self, out localpos);
        return localpos;
    }
    public float getCameraUIPixelToWorld() { return 2 * cameraUI.orthographicSize; }
    //加载盒子
    void loadbase()
    {
        var obj = AssetManager.loadAsset<GameObject>("ui/boxbase");
        var t = UnityEngine.Object.Instantiate(obj);
        boxbase = t.GetComponent<BoxController>();
        boxbase.transform.position = Vector3.zero;
        EventAction.Instance.AddEventGather(eventType.plotStartNormal, plotPause);//控制区分加载相机
        EventAction.Instance.AddEventGather(eventType.plotStartClear, plotPause);
        EventAction.Instance.AddEventGather(eventType.plotComplete, plotComplete);
        EventAction.Instance.AddEventGather(eventType.plotTalk, plotTalk);
        EventAction.Instance.AddEventGather<int, int>(eventType.changeMap_II, onmapchanged);
    }

    public void reloadPlayerCamera()
    {
        if (mainCamera == null)
        {
            /*var obj = AssetManager.loadAsset<GameObject>("ui/game/cameraA");    //A类简单相机
            var t = UnityEngine.Object.Instantiate(obj);
            t.transform.SetParent(boxbase.actorRank.transform);
            t.transform.localScale = Vector3.one;
            playerCamera = t.GetComponent<CameraBase>();
            playerCamera.initCameraA(PlayerManager.Instance.getPlayerEntity().gameObject);*/
            mainCamera = Camera.main.GetComponent<CameraBase>();
        }
    }
    void plotTalk()
    {
        PanelManager.Instance.getheader().setHeaderActice(false);
        timersys.shutLoop();
    }
    void plotPause()
    {
        PanelManager.Instance.getheader().setHeaderActice(false);
        mainCamera.gameObject.SetActive(false);
        timersys.shutLoop();
    }
    void plotComplete()
    {
        mainCamera.gameObject.SetActive(true);
        timersys.startLoop();
        PanelManager.Instance.getheader().setHeaderActice(true);
    }

    void onmapchanged(int mapid,int direct)
    {
        if (MapManager.Instance.getCurMap().getMapType() == MAP_TYPE.屋子)
            timersys.shutLoop();
        else
            timersys.startLoop();
    }

    //  ------------------------------  开始加载存档位置（解析）
    public void LoadSaverData()
    {
        //PanelManager.Instance.ChangePanel(E_UIPrefab.Panel_chapter1);       //成功后响应，要删掉
        loadMapSaver();
        loadPlayerSaver();
        timersys.startNewDay();

    }

    void loadMapSaver()
    {
        //理论上屋子里出生
        if(GameManager.istest)
            MapManager.Instance.loadMapTo(2,0);
        else
            MapManager.Instance.loadMapTo(ConfigConst.bornMapID,0);
    }

    //加载玩家当前场景（存档
    void loadPlayerSaver()
    {
        //假设加载player
        //PlayerManager.Instance.loadPlayerTo();

        PlayerManager.Instance.loadPlayerToActor(MapManager.Instance.getCurMap().getPosAsIndex(0));
    }


    public Transform getMapRank() { return boxbase.mapRank.transform; }
    public Transform getActorRank() { return boxbase.actorRank.transform; }
    public Transform getPoolRank() { return boxbase.poolRank.transform; }
    public WorldLight getWorldLight() { return boxbase.worldlight; }
    public TimerSystem getTimesys() { return timersys; }
    public bool getPause() { return timersys.getPause(); }

    public Vector2Int getTimeNow() { return timersys.getTime(); }
    public float getTimeNow_Float()
    {
        var tt = timersys.getTime();
        float t1 = tt.x;
        if (tt.y > 0)
            t1 += 0.5f;
        return t1;
    }
    public Vector2Int getDate() { return timersys.getDate(); }
}
