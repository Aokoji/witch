using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;

public class MapManager : CSingel<MapManager>
{
    MapBase curmap;
    bool initlock;
    public MapBase getCurMap() { return curmap; }

    //地图引用 ( 所有的
    private Dictionary<int, MapBase> mapDic;

    //怪物池
    Dictionary<int, Queue<EnemyBase>> enemyPoolDic;

    List<EnemyBase> activeEnemy;
    GameObject enemyfather;

    bool mapMovelock;   //允许地图移动（剧情用
    public void setMapLock() { mapMovelock = true; }
    public void setMapUnLock() { mapMovelock = false; }
    public bool getMapLock() { return mapMovelock; }

    public Dictionary<int, MapSaveData> mapNodeDic; //地图存储着的可改动物体数据
    public MapSaveData getMapSave(int id) {
        if (mapNodeDic.ContainsKey(id))
            return mapNodeDic[id];
        else
            return null;
    }
    public void syncDicData()
    {
        foreach (var i in mapDic)
            i.Value.syncMapData();
    }

    public void init()
    {
        mapDic = new Dictionary<int, MapBase>();
        enemyPoolDic = new Dictionary<int, Queue<EnemyBase>>();
        activeEnemy = new List<EnemyBase>();
        mapNodeDic = new Dictionary<int, MapSaveData>();
        EventAction.Instance.AddEventGather(eventType.plotStartClear, plotmaphide);
        EventAction.Instance.AddEventGather(eventType.plotComplete, plotcompleteShow);
        EventAction.Instance.AddEventGather(eventType.gameLoadSuccess, plotcompleteShow);
        initlock = false;
    }
    public void loadMapNode()
    {
        var dat = GameManager.Instance.getconfig();
        foreach (var i in dat.mapsave)
        {
            mapNodeDic.Add(i.id, i);
        }

    }

    public void loadMapTo(int id,int direct=0)
    {
        if (curmap != null)
            curmap.hide();
        if (mapDic.ContainsKey(id))
        {
            curmap = mapDic[id];
            curmap.reshow();
        }
        else
        {
            var obj = AssetManager.loadAsset<GameObject>("ui/game/MapSquare"+ id);
            var t = UnityEngine.Object.Instantiate(obj);
            t.transform.SetParent(BoxManager.Instance.getMapRank());
            t.transform.localScale = Vector3.one;
            t.transform.localPosition = Vector3.zero;
            curmap = t.GetComponent<MapBase>();
            curmap.initData();
            mapDic.Add(id, curmap);
        }
        checkHeaderHealth();
        EventAction.Instance.TriggerAction<int, int>(eventType.changeMap_II, id, direct);
        if (!initlock)
        {
            curmap.hide();
            initlock = true;
        }
    }
    //以plot方式进入场景（清除npc行为）(不发地图切换事件)
    public void loadMapPlot(int mapid,Vector3 playerpos)
    {
        if (playerpos != Vector3.zero)
            PlayerManager.Instance.loadPlayerToActor(playerpos);
        else//未赋值代表不要显示
            PlayerManager.Instance.getPlayerEntity().gameObject.SetActive(false);
        if (curmap != null)
            curmap.hide();
        if (mapDic.ContainsKey(mapid))
        {
            curmap = mapDic[mapid];
            curmap.reshow();
        }
        else
        {
            var obj = AssetManager.loadAsset<GameObject>("ui/game/MapSquare" + mapid);
            var t = UnityEngine.Object.Instantiate(obj);
            t.transform.SetParent(BoxManager.Instance.getMapRank());
            t.transform.localScale = Vector3.one;
            t.transform.localPosition = Vector3.zero;
            curmap = t.GetComponent<MapBase>();
            curmap.initData();
            mapDic.Add(mapid, curmap);
        }
        checkHeaderHealth();
    }

    void checkHeaderHealth()
    {
        if (curmap.getmapData().stype >= (int)MAP_TYPE.冒险)
            PanelManager.Instance.getheader().showZhuangtai();
        else
            PanelManager.Instance.getheader().hideZhuangtai();
    }

    //切换地图
    public void changeMapTo(int mapid,int directid)
    {
        //EventAction.Instance.TriggerAction(eventType.controlClose);
        PanelManager.Instance.showFade(() =>
        {
            loadMapTo(mapid, directid);
            if(!PlotManager.Instance.isploting)
                EventAction.Instance.TriggerAction(eventType.controlOpen);
        });
        //camera 和 playermanager 监听
    }

    //创建新enemy
    public EnemyBase createNewEnemy(int id,Vector2 pos)
    {
        if (enemyfather == null)
        {
            enemyfather = new GameObject("enemys");
            enemyfather.transform.SetParent(BoxManager.Instance.getActorRank());
            enemyfather.transform.position = Vector3.zero;
        }
        EnemyBase result;
        if (enemyPoolDic.ContainsKey(id) && enemyPoolDic[id].Count > 0)
            result = enemyPoolDic[id].Dequeue();
        else
        {
            var b = AssetManager.loadAsset<GameObject>(ConfigConst.enemyEntityPath + Config_t_Enemy.getOne(id).resname);
            result = UnityEngine.Object.Instantiate(b).GetComponent<EnemyBase>();
            result.transform.SetParent(enemyfather.transform);
        }
        result.initData(id);
        return result;
    }
    public void backEnemy(EnemyBase enemy)
    {
        int id = enemy.getData().id;
        if (!enemyPoolDic.ContainsKey(id))
            enemyPoolDic[id] = new Queue<EnemyBase>();
        enemyPoolDic[id].Enqueue(enemy);
        enemy.gameObject.SetActive(false);
    }

    //监听
    void plotmaphide()
    {
        if (curmap != null)
            curmap.hide();
    }
    void plotcompleteShow()
    {
        if (curmap != null)
            curmap.reshow();
    }

    public void saveMapData()
    {
        List<MapSaveData> a = new List<MapSaveData>();
        foreach (var i in mapNodeDic)
        {
            a.Add(i.Value);
        }
        GameManager.Instance.getconfig().mapsave = a;
    }
}
