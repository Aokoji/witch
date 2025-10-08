using customEvent;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

//被创建的物体管理总合集基类
public class MapEntityNode : PoolBase
{
    public int pid;

    public SpriteRenderer body;     //本体
    protected BoxCollider2D collid;

    public Action<MapEntityNode> backObjectAction;

    protected PlantData plantdata; //图块数据    共用植株数据，作为读取该物体的base数据
    protected t_Plant seeddata;

    public Vector2Int getPos() { return new Vector2Int(plantdata.row, plantdata.col); }
    public PlantData getPlantData() { return plantdata; }

    //目前：耕田，种树

    public void setData(int id, E_PLANTTYPE type, int row, int col)
    {
        initData();
        plantdata = new PlantData();
        plantdata.row = row;
        plantdata.col = col;
        plantdata.takeID = id;
        plantdata.plantType = (int)type;
        gameObject.SetActive(true);
        switch (type)
        {
            case E_PLANTTYPE.plant:
                seeddata = Config_t_Plant.getOne(id);
                plantdata.seedid = id;
                body.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), seeddata.icon1);
                plantdata.plantDays = PlayerManager.Instance.GetDays();
                setMuxiNum();
                break;
            case E_PLANTTYPE.hole:
                body.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), "maphole");
                break;
            case E_PLANTTYPE.rehole:
                body.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), "maprehole");
                break;
            default:break;
        }
    }
    //注入plant值  调用前已经setdata过了
    public void setPlantData(PlantData plt) {
        plantdata = plt;
        seeddata = Config_t_Plant.getOne(plt.seedid);
    }

    public void takeShovel() //铲子交互
    {
        switch (plantdata.plantType)
        {
            case (int)E_PLANTTYPE.hole:
                plantdata.plantType = (int)E_PLANTTYPE.rehole;
                body.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), "maprehole");
                break;
            case (int)E_PLANTTYPE.rehole:
                plantdata.plantType = (int)E_PLANTTYPE.hole;
                body.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), "maphole");
                break;
            case (int)E_PLANTTYPE.plant:
                PanelManager.Instance.showTips3(string.Format(TranslateConfig.getTranslate(ConfigConst.tip_useShovelSeed), seeddata.sname));
                backObjectAction(this);
                break;
            default:
                backObjectAction(this);
                break;
        }
    }    
    public void setWater() 
    {
        if (plantdata.plantType == (int)E_PLANTTYPE.plant)
        {
            plantdata.raind = true;
        }
    }

    //和地图物件交互，目前T/F没用
    public virtual bool takenWithNode() //和物互动
    {
        //
        return false; 
    }     

    public override void reshow() { gameObject.SetActive(true); }
    public void hide() { gameObject.SetActive(false); }
    public virtual bool refreshNewDay() //方法自行获取day //返回是否需要删除
    {
        plantdata.raind = false;
        if (plantdata.plantType == (int)E_PLANTTYPE.hole || plantdata.plantType == (int)E_PLANTTYPE.rehole)
            return true;
        return false;
    }     

    protected virtual void setMuxiNum() { }     //设置虫害
    public virtual bool checkSthCanUse(t_Item item)
    {
        return false;
    }
    public virtual void useSth(t_Item item) { }
}

