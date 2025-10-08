using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ConfigConst
{
    public const string playerTag = "Player";
    public const string enemyTag = "enemy";
    public const string wallTag = "wall";

    public const string farmTag = "tian";
    public const string groundTag = "ground";

    public const int commonCoinID = 1;  //货币id
    public const int bornMapID = 2;     //游戏开始场景id 
    public const int startDayTime = 6;  //每天开始时间：6点
    public const int bagconstRow = 9;   //背包参考行容量

    public const int unPlantNodeID = 4;   //枯萎植物id
    public const int cityMapID = 102; //城镇地图id（大地图

    public const float moveMagicSpeed = 1.5f;
    public const float godtime = 0.8f;  //受击无敌时间
    public const float hittime = 0.15f; //被击退时间
    public const float hitrefer = 4;    //被击退参数

    public static int[] npcFavorLevel = {0,20,80,150,240,360,480,600,1000};

    //颜色
    public static Color color_normalBlack = new Color(0.2f, 0.2f, 0.2f, 1);
    public static Color color_green_complete = new Color(0.15f, 0.55f, 0.15f, 1);
    public static Color color_red_undo = new Color(0.75f, 0.1f, 0.1f, 1);
    public static Color color_Blue = new Color(0.5f, 0.75f, 1);     //蓝
    public static Color color_Green = new Color(0.5f, 1, 0.5f);     //绿
    public static Color color_Purple = new Color(0.75f, 0.5f, 1);   //紫色
    public static Color color_Red = new Color(1, 0.5f, 0.5f);       //红色
    public static Color color_Yellow = new Color(1, 1, 0.5f);       //黄色
    public static Color color_GrayWhite = new Color(0.9f, 0.9f, 1);     //灰白色
    public static Color color_GrayBlack = new Color(0.5f, 0.5f, 0.5f);  //灰黑色


    //角色相关                      //需要自定义修改！
    public const int base_mp = 20;
    public const int day_recover_mp = 60;   //百分之
    public const int base_hp = 60;
    public const int day_recover_hppercent = 100;   //恢复百分百
    public const int day_coma_hppercent = 60;   //昏迷恢复百分之六十

    public const int npcTalkFavor = 2;      //npc交互 对话加好感
    public const int npcGiftGreatFavor = 20;    //礼物好感
    public const int npcGiftNormalFavor = 8;
    public const int inlayGemCost = 8;  //镶宝石花费
    public const int removeGemCost = 5;  //抠宝石花费
    public const int npcTalk_fishRodPlotID = 7; //得到鱼竿的对话

    public const string enemyEntityPath = "ui/actor/";
    public const string plotEntityPath = "ui/actor/plotNpc";
    public const string playerPlotImage = "seed1";  //player剧情中头像（普通

    //固定编号
    public const int cook_normal = 34;  //固定食物编号
    public const int cook_rare = 35;
    public const int cook_precious = 36;
    public const int cook_shuiguo = 37;
    public const int cook_cai = 38;
    public const int cook_rou = 39;
    public const int cook_haixian = 40;
    public const int cook_fail = 41;
    public const int pot_fail = 241;

    public const int plot_bagfullDialog = 3;    //剧情中对话 包满了

    //固定对话  后续会变更
    public const int talkID_FirstTalkOwl = 10;      //初次对话猫头鹰
    public const int talkID_IronShopFront = 64;  //商店初始对话
    public const int talkID_IronShopGetSave = 65;    //交付升级
    public const int talkID_IronShopSaveNotReady = 66;   //重复交谈未升级好
    public const int talkID_IronShopSaveReady = 67;   //升级好来取
    public const int talkID_IronShopNormalWork = 68;   //非延时工作（镶嵌，扣
    public const int talkID_Plotjiuba_curfew = 93;  //剧情酒吧禁入
    public const int talkID_PlotTrade_firstTalk = 95;   //剧情-商队首次交谈
    public const int talkID_PlotTrade_moreTalk = 96;    //剧情-商队复次交谈
    public const int talkID_PlotTrade_finalTalk = 99;   //剧情-拆穿时剧情
    public const int talkID_PlotBarBroke = 97;  //主线-栅栏破坏引导剧情
    public const int talkID_PlotRecoverBridge = 103;    //主线-修桥
    public const int talkID_PlotRecoverBridge_Iron = 104;    //主线-修桥时候铁匠的对话
    public const int talkID_PlotRecoverBridge_Ironcomplete = 105;    //主线-修桥完成铁匠的对话
    public const int talkID_PlotRecoverHunter = 106;    //主线-修猎人小屋
    public const int talkID_PlotHunterVisit = 107;    //主线-猎人给你东西
    public const int talkID_PlotInvasionDoor = 108;     //主线-有人敲门
    public const int talkID_PlotInvasion = 109;     //花店来求助回村
    public const int talkID_PlotVillageRound = 10; //环视村子
    public const int talkID_PlotVillage2Attack = 10;   //图2保护猎人
    public const int talkID_PlotVillage1finish = 10;   //图1清理完成引导
    public const int talkID_PlotInvasionFinish = 10;   //主线-入侵完成后和猎人交谈 然后回去休息
    public const int talkID_PlotInvasionTalk = 10;   //完成后和猎人普通交谈

    public const string cook_typename_fruit = "";   //食物 种类图标 名称
    public const string cook_typename_veg = "";
    public const string cook_typename_meet = "";
    public const string cook_typename_seafood = "";
    public const string cook_typename_spices = "";
    public const string cook_firelevel_Front = "";  //火候前缀（接1 2 3

    //ui文字
    public const string txt_talkChoose_talk = "闲谈";
    public const string txt_talkChoose_gift = "赠送";
    public const string txt_talkChoose_quest = "任务'{0}'";
    public const string txt_talkChoose_nothing = "没事";
    public const string txt_talkSelfQuest = "有什么需要帮忙的吗";        //要改
    public const string txt_talkFavorQuest = "你看上去有心事呢";        //要改
    public const string tip_questControlGiveup = "放弃任务";
    public const string tip_questControlUnGiveup = "再给我些时间";
    public const string tip_questControlConfirm = "交给我吧";
    public const string tip_questControlUnConfirm = "抱歉，现在还不行";
    public const string txt_shopHavingItemNum = "持有{0}个";
    public const string txt_shopPop2TitleBuy = "购买{0}";
    public const string txt_bagNote_magicUnknow = "未知的魔法";
    public const string txt_talkShop = "商店";
    public const string txt_ironTalkChooseInlay = "镶嵌宝石";
    public const string txt_ironTalkChooseGemLvup = "升级宝石";
    public const string txt_ironTalkChooseDestroy = "摘除宝石";
    public const string txt_potCreateSuccess = "炼制成功";
    public const string txt_potCreateSuperSuccess = "炼制大成功";
    public const string txt_potCreateFail = "炼制失败";

    //提示区（汉化
    public const string tip_cookFull = "食材已加满";
    public const string tip_seedRePlantError = "这块田已经有种子了！";
    public const string tip_useShovelTogengdi = "这块田已经清理干净了";
    public const string tip_useShovelSeed = "{0}已被铲除";
    public const string tip_moneyNotEnough = "货币不足";
    public const string tip_shopOpenTime = "商店开放时间：{0}~{1}";
    public const string tip_houseClose = "已经很晚了，门锁了。";
    public const string tip_houseNoMan = "门锁着";
    public const string tip_attackRelease = "取消施法";
    public const string tip_peifang_med_learned = "你已经学会这个配方了";
    public const string tip_peifangCreate_chooseMainMed = "需要先添加配方的主药！";
    public const string tip_mapmoveLocked = "当前无法移动！";
    public const string tip_InvasionLocked = "这里的路不知为何堵住了，从平时走的山道下山吧";  //仅入侵用

    public const string tip_plotFrontShowTimeLater = "一段时间后..";
    public const string tip_boolQuest_takeQuest = "是否要接受任务？";
    public const string tip_boolQuest_takeQuestSuccess = "接受任务成功！";
    public const string tip_boolQuest_abandon = "是否要放弃任务？";
    public const string txtbar_quest_timelimit = "时限：";
    public const string txtbar_quest_timelimit2 = "时限：{0}天";
    public const string txtbar_quest_timelimit3 = "时限：无";
    public const string txtbar_quest_fromAct = "委托人：";
    public const string txtbar_quest_timeNum = "剩余{0}天";
    public const string txtbar_quest_timeYest = "昨天";
    public const string txtbar_quest_timeNow = "今天";
    public const string txtbar_quest_timeLateNum = "{0}天前";
    public const string txtBar_questsign_fromNpc = "{0}的委托";
    public const string txtQuestTipHeader = "新任务：";
    public const string txt_TalkGift_Title = "选择要赠送的物品";
    public const string tip_TalkGift_ConfirmGift = "确定赠送吗？";
    public const string tip_equipInlayConfirm = "确定要镶嵌吗？";
    public const string tip_equipRemoveConfirm = "确定要摘除吗？";
    public const string tip_potActivingShutFail = "确定要结束炼制吗？";
    public const string tip_potReChooseBookOnActive = "当前药材正在炼制，确定要结束炼制重新选择配方吗？";

    public const string tip_error_itemNotEnough = "物品数量不足";
    public const string tip_error_BuyFalse = "购买失败";
    public const string tip_error_BuyLimit = "超过购买限制";
    public const string tip_error_BagFull = "背包空间不足";
    public const string tip_error_manaNotEnough = "魔法不足！";
    public const string tip_error_hpNotEnough = "体力不足！";
    public const string tip_error_cityCantMagicDanger = "不能在这里释放危险的法术";
    public const string tip_error_equipToBagChangeError = "不能装备这件物品！";
    public const string tip_error_equipInlayGemFrontError = "请先选择装备！";
    public const string tip_error_equipInlayGemTypeChoose = "此类饰品不能镶嵌这种宝石！";
    public const string tip_error_equipInlayGemSameError = "一件饰品不能镶嵌同类宝石！";
    public const string tip_error_equipInlayBeforeUnInlay = "需要先摘除宝石才能镶嵌！";


    public const string tip_bagBadge_nobadge = "还未获得魔法徽章";
    public const string tip_bagBadge_curstate = "{0}徽章，魔力上限+{1}，魔法威力+{2}";

    public const string txt_equip_ringNoGemTip = "还没有镶嵌宝石。";

    //获得寻路地址
    public static Vector2 getPosVec(string posname)
    {
        switch (posname)
        {
            case "面包店":return new Vector2(-7,-22);
            case "农场":return new Vector2(3,-21);
            case "果园":return new Vector2(18,-10);
            case "酒馆":return new Vector2(-6,-10);
            case "村长家":return new Vector2(-20,5);
            case "花店":return new Vector2(-19,-29);
            case "铁匠铺":return new Vector2(-42,-30);
            case "庄园":return new Vector2(-95,-11);
            case "布匹店":return new Vector2(-45,-17);
            case "花园后山":return new Vector2(-74,5);
            case "村外":return new Vector2(-1,-40);

            case "广场1":return new Vector2(-14, 0);
            case "广场2":return new Vector2(-18, 0);
            case "广场3":return new Vector2(-22, 0);
            case "广场4":return new Vector2(-26, 0);
            case "广场5":return new Vector2(-30, 0);
            case "广场6":return new Vector2(-14, -4);
            case "广场7":return new Vector2(-18, -4);
            case "广场8":return new Vector2(-22, -4);
            case "广场9":return new Vector2(-26, -4);
            case "广场10":return new Vector2(-30, -4);
            case "广场11":return new Vector2(-14, -8);
            case "广场12":return new Vector2(-18, -8);
            case "广场13":return new Vector2(-22, -8);
            case "广场14":return new Vector2(-26, -8);
            case "广场15":return new Vector2(-30, -8);
            case "广场16":return new Vector2(-14, -12);
            case "广场17":return new Vector2(-18, -12);
            case "广场18":return new Vector2(-22, -12);
            case "广场19":return new Vector2(-26, -12);
            case "广场20":return new Vector2(-30, -12);
            case "广场21":return new Vector2(-14, -16);
            case "广场22":return new Vector2(-18, -16);


            case "村长庄稼田": return new Vector2(-27, 7);
            case "村长庄稼田2":return new Vector2(-31, 5);
            case "公告板前": return new Vector2(-12, 5);
            case "钓鱼点A": return new Vector2(-29, -35);
            case "钓鱼点B": return new Vector2(-26, -36);
            case "村长门口植物": return new Vector2(-24, 4);
            case "广场休息椅A点":return new Vector2(-37, -6);     //未定
            case "广场休息椅B点": return new Vector2(-37, -6);    //未定
            case "湖边A点":return new Vector2(-8, -33);
            case "湖边B点":return new Vector2(-7, -33);
            case "秋千点":return new Vector2(-7, -33); //未定
            case "广场休息点B": return new Vector2(-23, -5); //未定    广场想放个喷泉座椅，或者石像座椅
            case "农场庄稼田A": return new Vector2(7, -30);
            case "农场庄稼田B": return new Vector2(7, -30);  //未定
            case "农场鸡窝": return new Vector2(7, -30);    //未定
            case "广场休息点C": return new Vector2(-23, -5);     //未定，农场看小摊的地方
            case "果园北侧休息": return new Vector2(6, 5);
            case "布匹店晾晒架": return new Vector2(6, 5);    //未定
            case "酒馆空地A": return new Vector2(6, 5);    //未定
            case "酒馆空地B": return new Vector2(6, 5);    //未定
            case "酒馆空地C": return new Vector2(6, 5);    //未定
            case "果园树林A": return new Vector2(9, -4);
            case "果园树林B": return new Vector2(8, -5);
            case "果园树林C": return new Vector2(8, -3);
            case "农场鸡窝里A": return new Vector2(6, 5);    //未定
            case "农场前待机": return new Vector2(12, -19);
            case "果园前待机": return new Vector2(15, -10);
            case "果园树林检查": return new Vector2(12, -4);
            case "树林雕像前": return new Vector2(-50, 10);
            case "花店门口A": return new Vector2(-50, 10);  //未定
            case "花店门口B": return new Vector2(-21, 29);
            case "村长后院草丛": return new Vector2(-10, 12);
            case "偏僻花园": return new Vector2(-74, 5);
            case "庄园座椅A": return new Vector2(-74, 5);    //未定   莱诺和菲伊碰头点
            case "庄园座椅B": return new Vector2(-74, 5);    //未定
            case "果园破损":return new Vector2(22,-11);

            case "":return new Vector2();
            case "村长房间书架": return new Vector2(5, 4);    //屋内
            case "村长在面包店": return new Vector2(4, -1);   //屋内
            case "村长在铁匠铺": return new Vector2(2, -3);   //屋内
            case "村长房间厨间": return new Vector2(-6, 4);   //屋内
            case "酒馆村长位置": return new Vector2(-7.5f, -0.5f);    //屋内
 

            default:return Vector2.zero;
        }
    }
}
