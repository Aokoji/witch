using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;
using static UnityEngine.Rendering.DebugUI.Table;

public class MapBase : MonoBehaviour
{
    public int mapid;   //手写地图序号，方便读取表格
    public int mPaddingL;   //左长度，右，上，下
    public int mPaddingR;
    public int mPaddingT;
    public int mPaddingB;
    public GameObject AllBornPosition; //所有出生点位
    MapMove[] bornPoints;
    public GameObject AllConnents;
    Map_Connect[] connects;    //交互物体

    public GameObject enemyBornFather;   //怪物出生点
    N_MapBornPos[] enemyBornPos;

    public GameObject specialActivationFather;  //特殊交互点（根据特殊gid激活
    S_MapQuestActivationBase[] specialActivations;
    public Map_WildItem_Ctrl wildFather;    //地图可采集资源**

    public GameObject itemsNodeFather;  //后创建的物体

    public Vector2 basePoint;   //中心点（世界坐标

    public MapSupport support;  // 地图位置数据（ai寻路需要）

    //地图物体引用
    protected Dictionary<int, Dictionary<int, MapEntityNode>> plantEntity;

    protected int mapdaycur;    //地图最后一次更新的天

    protected t_Map _data;
    public t_Map getmapData() { return _data; }
    public MAP_TYPE getMapType() { return (MAP_TYPE)_data.stype; }

    protected Dictionary<int, MapEntityNode> extraNodeDic=new Dictionary<int, MapEntityNode>();

    public Vector3 getPosAsIndex(int index) {
        foreach (var i in bornPoints)
            if (i.pointindex == index)
                return i.getBorn();
        return Vector3.zero;
    }

    public virtual void initData() {
        _data = Config_t_Map.getOne(mapid);
        mapdaycur = 0;// PlayerManager.Instance.GetPlayerData().days;
        bornPoints = AllBornPosition.GetComponentsInChildren<MapMove>();
        connects = AllConnents.GetComponentsInChildren<Map_Connect>();
        if (specialActivationFather != null)
        {
            specialActivations = specialActivationFather.GetComponentsInChildren<S_MapQuestActivationBase>();
            foreach (var i in specialActivations)
                i.initData();
        }
        if (connects != null && connects.Length > 0)
            foreach (var i in connects)
            {
                i.refresh();
            }
        if (support != null) support.initVecs();
        if (wildFather != null) wildFather.initData();
        //+++初始化场景物体
        initEnemy();
    }
    public virtual void refreshMap()
    {
        //检查特殊事件点位
        if (specialActivations != null && specialActivations.Length > 0)
        {
            //检索特殊任务代号
            foreach (var i in specialActivations)
            {
                i.checkMapOpenRefresh();
            }
        }
 
        var d = PlayerManager.Instance.GetPlayerData().days;
        if (mapdaycur < d)
        {
            mapdaycur = d;
            wildFather?.enterMapRefresh();  //可采集物
            refreshNewDay();    //地图刷新（刷新被创建物体）
        }
        else
        {
            refreshReshow();    //重新显示
        }
    }
    protected virtual void refreshNewDay() { }
    protected virtual void refreshReshow() { }
    public virtual void hide() {
        if(enemyBornPos!=null && enemyBornPos.Length>0)
            foreach (var i in enemyBornPos)
            {
                i.backobj();
            }
        if(specialActivations != null && specialActivations.Length > 0)
            foreach (var i in specialActivations)
                    i.hideAction();
        gameObject.SetActive(false);
    }
    public virtual void reshow() {
        if (enemyBornPos != null && enemyBornPos.Length > 0)
            foreach (var i in enemyBornPos)
            {
                i.refreshData();
            } 
        if (connects != null && connects.Length > 0)
            foreach (var i in connects)
            {
                i.refresh();
            }
        gameObject.SetActive(true);
    }
    //交互物体交互
    public bool touchTrigger()
    {
        foreach(var i in connects)
            if (i.getTrigger())
            {
                i.setConnect();
                return true;
            }
        return false;
    }
    //工具交互对应物块，判断如何产生新物体
    public virtual void takeNewEntityNode(t_Item nodeid, int row, int col) { }

    //种地
    public bool checkSeedHaven(int row,int col,int seedid)
    {
        if (!plantEntity.ContainsKey(row))
            return false;
        if (!plantEntity[row].ContainsKey(col))
            return false;
        return plantEntity[row][col].getPlantData().seedid > 0;
    }
    //检查该item能否使用，默认否       针对植物的情况需要自行判断   针对mapentitynode检查，土地自有脚本，但这里不检测
    public bool checkSthCanUse(int row,int col,t_Item item)
    {
        if (!plantEntity.ContainsKey(row))
            return false;
        if (!plantEntity[row].ContainsKey(col))
            return false;
        return plantEntity[row][col].checkSthCanUse(item);
    }
    public bool checkSpecialCanUse(int row, int col,t_Item item,int specialTag=0)     //
    {
        bool a = false;
        foreach (var i in specialActivations)
        {
            if (i.checkCanUseItem(row, col, item, specialTag))
                a = true;
        }
        return a;
    }
    public void specialObjUseSth(int row, int col, t_Item item)
    {
        foreach (var i in specialActivations)
        {
            i.useSthItem(row, col, item);
        }
    }

    public virtual void syncMapData() { }
    public virtual void touchNode(int row,int col)
    {
        if (plantEntity.ContainsKey(row) && plantEntity[row].ContainsKey(col))
            plantEntity[row][col].takenWithNode();
        else
            foreach (var i in specialActivations)
            {
                i.touchNode(row, col);
            }
    }

    protected virtual void initEnemy()
    {
        if (enemyBornFather != null)
        {
            enemyBornPos = enemyBornFather.GetComponentsInChildren<N_MapBornPos>();
            foreach (var i in enemyBornPos)
                i.refreshData();
        }
    }
    public virtual bool getTianSquare(int row,int col) { return false; }
    public virtual bool getGroundSquare(int row,int col) { return false; }
}
