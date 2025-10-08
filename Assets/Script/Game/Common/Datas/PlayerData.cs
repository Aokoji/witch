using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerData
{
    public string sname;
    public int month;   //1234
    public int week;
    public int day;
    public int days;    //总日期

    public int hpmax;       //体力（挨打，使用工具
    public int hpcur;
    public int hpbase;
    public int mpmax;       //魔法（技能
    public int mpcur;
    public int mpbase;
    //战斗参数
    public int p_magicSpeed;  //施法速度提升%
    public int p_durationUp;  //持续时间提升%
    public int p_weaponSpeed;    //攻击速度（武器%
    public int p_damageFire;
    public int p_damageIce;
    public int p_damageThunder;
    public int p_digOdds;   //挖宝几率%
    public int p_fishrod;   //控杆%
    public int p_damageWeapon;  //武器伤害%

    public int p_hpup;
    public int p_mpup;
    public int p_damFireNum;
    public int p_damIceNum;
    public int p_damThunderNum;
    public int p_damAllNum;
    public int p_movespeed;
    public int p_manaSave;    //蓝耗降低%
    public int p_fishBingo; //上鱼
    public int p_toolSave;  //工具消耗
    public int p_explorUp;  //勘探
    public int p_rareUp;    //稀有爆率
    public int p_recoverUp; //恢复

    //-----------熟练度
    public int cookLevel;
    public int cookExp;

    public bool moveMagic;          //是否移动施法
    public float moveMagicSpeed;    //--不知道啥参数

    public int money;//硬币  银币  王国银币 1：12：20

    public int trustNum;    //声望

    //-----------升级物品
    public int baglevel;    //魔女口袋/背包增加一页   默认1 18格
    public int warelevel;   //仓库等级

    public int workShopLevel;   //工坊等级      15魔法 3伤害。

    //------剧情
    public bool redMainTip;
    public int mainQuestID; //主线进程(当前接取进度，若没有后续也停在这     //任务和种植使用它为进度标
    public bool ismainComplete;

    //-----

    public List<BagData> takenItem;     //携带道具

    public List<BagData> wareItem;      //仓库

    public List<QuestData> questList;   //普通任务

    public List<int> owlRate; //使魔对话进度(进度代号

    //配方
    public List<int> peifang_med;
    public List<int> peifang_cook;  //已知食谱id
    public List<int> learndMagic;       //已学魔法（记录在手札里的已消耗卷轴）
    public List<curstom_Vector2> learningMagic;     //正在学的进度
    public List<ShopLimitSaveData> shopLimitSaveList;    //特殊商店使用数据
    public BagData equipRing;
    public BagData equipNeck;
    public BagData equipAmulet; //装备三件套

    public BagData ironSaveGem;   //铁匠寄存的装备
    public int ironSaveBackDay; //归还时间

    //-------特殊标识
    public bool ishaveBadge;    //拥有徽章。 获得徽章的同时也获得手札
    public bool isnewOpenBadge; //   徽章和手札开幕动画。
    public bool isnewOpenNotes;     //手札光标提示
    public bool istakeStick;    //草叉
    public bool isfoundTobin;   //找到托宾
    public bool isRolanCurfew;  //罗兰昏迷回家同步主线id 18
    public int isOpenPlot1Trade;   //剧情1商队开启    按总天数算
    public int plotTrade_activeQuestDay;   //主动发布第二节起点任务时间  死灵术事件
    public bool plot_recoverDS;      //修复雕像事件(开启，任务栏
    public bool plot_recoverDSCreate;   //（标记）创建了任务板任务
    public bool isPlot_TradeTalk;       //剧情-是否和商队交谈过？默认否，判断首次交谈
    public int plot_brokeBarDay;    //围栏破损日 （大于会坏，0不检测
    public bool plot_isBarRecover;  //新围栏
    public int plot_recoverBridgeDay;   //吊桥修好日
    public int plot_buildHunterHouseDay;    //完成猎人小屋日
    public int plot_wolfInvasionDay;    //入侵天数
    public bool plot_isnightCokDoor;    //深夜敲门
    public bool plot_isenterVillage;    //进入村子否
    public bool plot_Invasion_isClearEnemy; //清理第一图的怪物

    public bool isgetFishRod;   //鱼竿              是否获取过鱼竿了
    public bool isOpenMushBox;  //蘑菇箱

    //------剧情标识
    public int questSpecial_tradeStart; //开启第二节（商队）days
    public void initData()
    {
        day = 1;
        days = 1;
        week = 1;
        month = 1;
        mpbase = 10;
        hpbase = hpmax = hpcur = ConfigConst.base_hp;
        mpbase = mpmax = mpcur = ConfigConst.base_mp;

        moveMagic = false;
        moveMagicSpeed = ConfigConst.moveMagicSpeed;
        takenItem = new List<BagData>();
        wareItem = new List<BagData>();
        questList = new List<QuestData>();
        owlRate = new List<int>();
        owlRate.Add(0);
        peifang_med = new List<int>();
        peifang_cook = new List<int>();
        learndMagic = new List<int>();
        learningMagic = new List<curstom_Vector2>();
        shopLimitSaveList = new List<ShopLimitSaveData>();
        baglevel = 1;
        warelevel = 0;
        workShopLevel = 0;
        redMainTip = false;
    }
    //拉栓
    public void padding()
    {
        equipPadding();
        hpmax = hpbase + p_hpup;
        mpmax = mpbase + p_mpup;
    }
    public void equipPadding()
    {
        t_Gem gdata = null;
        if (equipRing != null)
        {
            gdata = equipRing.equip.getGem1data();
            if(gdata!=null)
                checkUpProp(gdata);
            gdata = equipRing.equip.getGem2data();
            if (gdata != null)
                checkUpProp(gdata);
        }
        if (equipNeck != null)
        {
            gdata = equipNeck.equip.getGem1data();
            if (gdata != null)
                checkUpProp(gdata);
            gdata = equipNeck.equip.getGem2data();
            if (gdata != null)
                checkUpProp(gdata);
        }
        if (equipAmulet != null)
        {
            gdata = equipAmulet.equip.getGem1data();
            if (gdata != null)
                checkUpProp(gdata);
            gdata = equipAmulet.equip.getGem2data();
            if (gdata != null)
                checkUpProp(gdata);
        }
    }

    void checkUpProp(t_Gem gd)
    {
        GEM_TYPE tp = (GEM_TYPE)gd.sprop;
        switch (tp)
        {
            case GEM_TYPE.施法速度提升: p_magicSpeed = gd.param; break;
            case GEM_TYPE.武器速度提升: p_durationUp = gd.param; break;
            case GEM_TYPE.持续施法时间提升: p_weaponSpeed = gd.param; break;
            case GEM_TYPE.火属性伤害增加: p_damageFire = gd.param; break;
            case GEM_TYPE.冰属性伤害增加: p_damageIce = gd.param; break;
            case GEM_TYPE.雷属性伤害增加: p_damageThunder = gd.param; break;
            case GEM_TYPE.挖宝几率提升: p_digOdds = gd.param; break;
            case GEM_TYPE.控线力度提升: p_fishrod = gd.param; break;
            case GEM_TYPE.武器伤害增加: p_damageWeapon = gd.param; break;
            case GEM_TYPE.体力上限提升: p_hpup = gd.param; break;
            case GEM_TYPE.魔力上限提升: p_mpup = gd.param; break;
            case GEM_TYPE.火伤害增加: p_damFireNum = gd.param; break;
            case GEM_TYPE.冰伤害增加: p_damIceNum = gd.param; break;
            case GEM_TYPE.雷伤害增加: p_damThunderNum = gd.param; break;
            case GEM_TYPE.全属性伤害增加: p_damAllNum = gd.param; break;
            case GEM_TYPE.移速提升: p_movespeed = gd.param; break;
            case GEM_TYPE.魔法消耗降低: p_manaSave = gd.param; break;
            case GEM_TYPE.咬钩几率提升: p_fishBingo = gd.param; break;
            case GEM_TYPE.工具消耗缩减: p_toolSave = gd.param; break;
            case GEM_TYPE.勘探范围增加: p_explorUp = gd.param; break;
            case GEM_TYPE.稀有材料掉落率提升: p_rareUp = gd.param; break;
            case GEM_TYPE.恢复效果提升: p_recoverUp = gd.param; break;
            default:break;
        }
    }
}
