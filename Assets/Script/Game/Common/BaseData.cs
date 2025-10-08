using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class BaseData
{
    protected string TABLE_PATH = "config/";
    public void padding()
    {
            
    }
    public virtual void initdata() { }

    public DateTime getDate(string dat)
    {
        return DateTime.Parse(dat);
    }
}
public class AssetData:ScriptableObject
{
    public object parse(string context,string typename)
    {
        switch (typename)
        {
            case "int":return int.Parse(context);
            case "string":return context;
            case "float":return float.Parse(context);
            case "bool":return context.Equals("0") ? false : true;
            //case "CardType1":return (CardType1)int.Parse(context);
            
            default:return null;
        }
    }
}
//item 1类
public enum ITEM_TYPE
{
    魔法=1,
    工具=2,
    消耗品=3, //消耗品
    材料=4,  //材料（炼金
    食物=5,     //食物
    料理 = 6,
    种子=7,
    杖 = 8,
    首饰 = 9,
    残缺卷轴 =10, //残缺卷轴（研究完成 成为1 magic
    药剂=11,  //所有药剂
    菌菇孢子=12,


    货币=99,
    任务物品 = 100,
    声望=101,

    特殊任务标识=150,
}

//item2类交互动作
public enum ITEM_T2
{
    createNode=1,  //创建物块       关联mapnode表
    touchAndChange=2,   //物体交互变更
    seed=3,     //种子
    water=4,    //浇水水壶
    shovel=5,   //铲子移除种子
    fishrod=6,  //鱼竿
    usesth=7,   //使用物体与交互常用动作
    除虫剂=8,     //除虫
    
    //食物
    水果=11,  
    蔬菜=12, 
    肉=13,
    海鲜=14,   
    调料=15, 
    其他=16,  
    食用蘑菇=17,

    //武器道具
    棍棒 = 21,
    长枪 = 22,
    法术=30,
    宝石项链=31,
    黄铜戒指=32,
    护身符=33,

    //材料类
    药材 =40,
    蘑菇=41,
    怪物素材=42,
    矿石=43,  //未鉴定
    宝石=44,  //已鉴定

    //消耗品
    服用药剂=60,
    投掷药剂=61,
    食物=62,
    功能药剂=63,    //单格倾倒

    药剂配方=65,
    食谱=66,

    蘑菇营养剂 = 80,
    蘑菇干燥粉 = 81,
}
public enum GEM_TYPE
{
    施法速度提升,
    武器速度提升,
    持续施法时间提升,
    火属性伤害增加,
    冰属性伤害增加,
    雷属性伤害增加,
    挖宝几率提升,
    控线力度提升,
    武器伤害增加,

    体力上限提升=20,
    魔力上限提升,
    火伤害增加,
    冰伤害增加,
    雷伤害增加,
    全属性伤害增加,
    移速提升,
    魔法消耗降低,
    咬钩几率提升,
    工具消耗缩减,
    勘探范围增加,
    稀有材料掉落率提升,
    恢复效果提升,
    //中毒几率,


    中毒效果 =40,
    流血效果,
    感染效果,
    眩晕效果,
    失明效果,
}
public enum MAP_TYPE
{
    村庄=1,
    屋子=2,
    冒险=3,
}
public enum QUEST_TYPE
{
    交谈=0,   //交互提交(包括多交谈)
    获得=1,
    战斗=2,
    行动=3,
    主动提交=4, //找发布人
    特殊触发类型=5,
}
public enum BULLET_PROP //子弹属性
{
    fire=0,
    ice=1,
    light=2,
    water=3,
    rock=4,
}


