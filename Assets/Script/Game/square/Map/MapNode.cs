using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.Tilemaps;

public class MapNode : MapBase
{
    public GameObject mapSourcePoint;        //地图原点

    public Tilemap takeShovelTile;
    public Tilemap createTile;  //可被创建活动组件的tile（目前针对浇水
    //设定24块田
    Dictionary<int, Dictionary<int, Map_gengdi_Data>> gengdiDic;
    RuleTile raintile;
    public Vector4 gengdiPos;       //左下坐标--右上坐标
    public GameObject cloud;

    //地图单位大小
    Vector2 oneGap = new Vector2(2, 2);

    string uipath = "ui/game/map/";

    t_Map mapdata;
    MapSaveData mapgoods;       //地图存储被创建的plant物体

    public override void initData()
    {
        base.initData();
        plantEntity = new Dictionary<int, Dictionary<int, MapEntityNode>>();
        //初始化地图耕地（如果有）
        if (gengdiPos != Vector4.zero)
        {
            gengdiDic = new Dictionary<int, Dictionary<int, Map_gengdi_Data>>();
            int rowx = (int)gengdiPos.x;
            int coly = (int)gengdiPos.y;
            int fowx = (int)gengdiPos.z;
            int foly = (int)gengdiPos.w;
            for(int i = rowx; i <= fowx; i++)
            {
                for(int k = coly; k <= foly; k++)
                {
                    var dat = new Map_gengdi_Data();
                    dat.pos = new Vector2Int(i, k);
                    if (!gengdiDic.ContainsKey(i))
                        gengdiDic[i] = new Dictionary<int, Map_gengdi_Data>();
                    gengdiDic[i].Add(k, dat);
                }
            }
            raintile = AssetManager.loadAsset<RuleTile>("palette/tile2/ruletile/gengdiShadowRule");
        }
        mapgoods = MapManager.Instance.getMapSave(mapid);       
        if (mapgoods != null)
        {
            //Map 中的植株
            foreach (var i in mapgoods.plants)
            {
                if (!plantEntity.ContainsKey(i.row))
                    plantEntity[i.row] = new Dictionary<int, MapEntityNode>();
                plantEntity[i.row][i.col] = takeNewDataNode(i);
                gengdiDic[i.row][i.col].isUsed = true;
            }
        }
        else
        {
            mapgoods = new MapSaveData();
            mapgoods.id = mapid;
            mapgoods.initdata();
        }
        refreshMap();
    }
    public override void reshow()
    {
        base.reshow();
        refreshMap();
        gameObject.SetActive(true);
    }
    public override bool getTianSquare(int row, int col) {
        return (gengdiDic!=null && gengdiDic.ContainsKey(row) && gengdiDic[row].ContainsKey(col)); 
    }
    public override bool getGroundSquare(int row, int col) {
        if (takeShovelTile == null) return false;
        return takeShovelTile.GetTile(new Vector3Int(row, col)) != null || getTianSquare(row, col);  
    }
    //对物体一个新操作（内外都调用 尝试创建   
    public override void takeNewEntityNode(t_Item node,int row,int col)
    {//进来代表一定允许使用
        MapEntityNode b=null;

        switch ((ITEM_T2)node.type2)
        {
            case ITEM_T2.createNode:   //会创建地形的操作
                //takenewNode(nodeid, row, col);
                break;
            case ITEM_T2.water:
                b = takecheckNode(row, col);
                if (gengdiDic.ContainsKey(row) && gengdiDic[row].ContainsKey(col))
                {
                    gengdiDic[row][col].setRain(true, createTile, raintile);
                    if (b != null)
                        b.setWater();
                }
                break;
            case ITEM_T2.shovel:   //铲子
                takeShovel(row, col);
                break;
            case ITEM_T2.seed:      //播种
                b = takecheckNode(row, col);
                if (b == null)
                {
                    b = takenewNode(node.connect, E_PLANTTYPE.plant, row, col);
                    if (gengdiDic[row][col].israind)
                        b.setWater();
                }
                break;
            case ITEM_T2.除虫剂:
                takecheckNode(row, col)?.useSth(node);
                break;
            case ITEM_T2.功能药剂:
                takecheckNode(row, col)?.useSth(node);
                break;
            default:
                //takenewNode(nodeid, row, col);
                break;
        }
    }
    //使用铲子
    void takeShovel(int row, int col)
    {
        MapEntityNode b = takecheckNode(row, col);
        if (b == null)
        {//不存在
            if (takeShovelTile.GetTile(new Vector3Int(row,col))!=null)
            {//有土地
                //检查宝藏位置+++
                takenewNode(0, E_PLANTTYPE.hole, row, col);
                return;
            }
            if(getTianSquare(row,col))
                PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_useShovelTogengdi));
        }
        else
        {//存在 挖耕田填平，挖种子铲除，挖土坑填平
            b.takeShovel();
        }
    }
    //对地图进行tile操作
    public void takeNewTileNode(string sname, int row, int col, bool isforce = false)
    {
        if (createTile != null)
        {
            var obj = AssetManager.loadAsset<RuleTile>("palette/tile2/ruletile" + sname);
            Vector3Int pos = new Vector3Int(row, col);
            bool ishave = createTile.GetTile(new Vector3Int(row, col)) != null;
            if(isforce || !ishave)
                createTile.SetTile(new Vector3Int(row, col), obj);
        }
    }
    public void destroyTileNode(int row,int col)
    {
        var obj = createTile.GetTile(new Vector3Int(row, col));
        if (obj != null)
        {
            if (gengdiDic.ContainsKey(row) && gengdiDic[row].ContainsKey(col))
                gengdiDic[row][col].isUsed = false;
            var b = takecheckNode(row, col);
            if (b != null)
                takeNodeBack(b);
            createTile.SetTile(new Vector3Int(row, col), null);
        }
    }
    //对地面交互，一定返回一个物体，没有物块就创建，有就获取       只是一个普通node
    MapEntityNode takenewNode(int nodeid, E_PLANTTYPE typ, int row, int col)
    {
        if (!plantEntity.ContainsKey(row))
            plantEntity[row] = new Dictionary<int, MapEntityNode>();
        if (!plantEntity[row].ContainsKey(col))
        {//从pool拿取 
            plantEntity[row][col] = PoolManager.Instance.CreateObj(uipath, getNodePrefabName(typ)).GetComponent<MapEntityNode>();
            plantEntity[row][col].setData(nodeid, typ, row, col);
            plantEntity[row][col].backObjectAction = takeNodeBack;
        }
        plantEntity[row][col].transform.position = new Vector3(row, col);
        return plantEntity[row][col];
    }
    MapEntityNode takeNewDataNode(PlantData dat)
    {
        int row = dat.row, col = dat.col;
        if (!plantEntity.ContainsKey(row))
            plantEntity[row] = new Dictionary<int, MapEntityNode>();
        if (!plantEntity[row].ContainsKey(col))
        {//从pool拿取 
            plantEntity[row][col] = PoolManager.Instance.CreateObj(uipath, getNodePrefabName((E_PLANTTYPE)dat.plantType)).GetComponent<MapEntityNode>();
            plantEntity[row][col].setPlantData(dat);
            plantEntity[row][col].backObjectAction = takeNodeBack;
        }
        plantEntity[row][col].transform.position = new Vector3(row, col);
        return plantEntity[row][col];
    }
    //使用工具时检查是否存在物块
    MapEntityNode takecheckNode(int row, int col)
    {
        if (!plantEntity.ContainsKey(row))
            plantEntity[row] = new Dictionary<int, MapEntityNode>();
        if (!plantEntity[row].ContainsKey(col))
            return null;
        return plantEntity[row][col];
    }

    //地图隐藏
    public override void hide()
    {
        base.hide();
        gameObject.SetActive(false);
        if (plantEntity.Count > 0)
            foreach (var i in plantEntity)
                foreach (var k in i.Value)
                    k.Value.hide();
    }
    //隔天刷新
    protected override void refreshNewDay()
    {
        List<MapEntityNode> willdele = new List<MapEntityNode>();//需要删除准备
        bool isdel;
        bool rain = BoxManager.Instance.getTimesys().getRainy();//天气
                                                                //移动云
        if (cloud != null)
            cloud.SetActive(BoxManager.Instance.getTimesys().weather <= weatherEnum.cloud);
        //刷新plant
        foreach (var i in plantEntity)
        {
            foreach (var k in i.Value)
            {
                isdel = k.Value.refreshNewDay();
                if (rain)
                    k.Value.setWater();
                if (isdel)
                    willdele.Add(k.Value);
            }
        }
        //重置耕地
        if (gengdiDic != null)
        {
            foreach (var i in gengdiDic)
                foreach (var k in i.Value)
                    gengdiDic[i.Key][k.Key].setRain(rain, createTile, raintile);
        }
        if (willdele.Count != 0)
            for (int i = willdele.Count - 1; i > 0; i--)
                takeNodeBack(willdele[i]);
        willdele.Clear();
    }
    //当天重新显示刷新
    protected override void refreshReshow()
    {
        foreach (var i in plantEntity)
        {
            foreach (var k in i.Value)
            {
                k.Value.reshow();
            }
        }
    }
    //日期即将改变，告知地图(加载过的地图会走(存档用的
    public override void syncMapData()
    {
        base.syncMapData();
        foreach (var i in plantEntity)
            foreach (var k in i.Value)
            {
                mapgoods.plants.Add(k.Value.getPlantData());
            }
        MapManager.Instance.mapNodeDic[mapid] = mapgoods;
    }
    void takeNodeBack(MapEntityNode node)
    {
        var pos = node.getPos();
        if(plantEntity.ContainsKey(pos.x) && plantEntity[pos.x].ContainsKey(pos.y))
        {
            plantEntity[pos.x].Remove(pos.y);
            if (plantEntity[pos.x].Count == 0)
                plantEntity.Remove(pos.x);
            PoolManager.Instance.BackObj(getNodePrefabName((E_PLANTTYPE)node.getPlantData().plantType), node);
        }
    }
    string getNodePrefabName(E_PLANTTYPE t)
    {
        switch (t)
        {
            case E_PLANTTYPE.plant: return "M_MapPlantNode";
            default: return "M_MapNromalNode";
        }
    }
}
