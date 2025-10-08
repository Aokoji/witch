using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Main;

public class GameManager : CSingel<GameManager>
{
    public static bool isAllOpen = true;    //开放所有卡
    public static bool isOpenGuide = true;  //引导
    public static bool isOpenTestAIAttack = true;      //战斗测试
    public static bool istest = true;
    public static bool isJumpPlot = true;   //跳过剧情
    public static bool isMaxFavor = true;   //好感
    public static bool istestAttack = true;

    public static language curlanguage = language.chinese;
    public enum language
    {
        chinese,
        english,
    }

    KeyBoradCtrl keyboard;
    AAAData savedata;
    GameData gamedata;  //配置存储数据
    public AAAData getsaverData() { return savedata; }
    public void setSaverData(AAAData dat) { savedata = dat; }   //慎用
    public ConfigData getconfig() { return gamedata.configdata; }
    public int getconfig_questGUID() { return gamedata.configdata.questgidPlus(); } //获得任务gid自增

    public void initManager()
    {
        RunSingel.Instance.runTimer(managerInit());
    }
    IEnumerator managerInit()
    {
        PanelManager.Instance.init();
        yield return null;
        PubTool.Log("loading data success!");
        PanelManager.Instance.OpenPanel(E_UIPrefab.StartPanel);
        keyboard = new KeyBoradCtrl();

        savedata = AssetManager.loadJson<AAAData>(Main.S_SaverNames.WitchsAtelier.ToString());
        if (savedata == null)
        {
            savedata = new AAAData();
            savedata.guid = 10001;
            savedata.initData();
            AssetManager.saveJson(Main.S_SaverNames.WitchsAtelier.ToString(), savedata);
        }
        //AssetManager.saveJson(Main.S_SaverNames.pdata.ToString(), gamedata);
    }
    public void deleteGameData(int id) { AssetManager.deleteJsonSave(S_SaverNames.WitchsAtelier.ToString() + id); }
    public void saveGameData() { AssetManager.saveJson(Main.S_SaverNames.WitchsAtelier.ToString(), savedata); }


    public void loadGame(AsaveData id)
    {
        RunSingel.Instance.runTimer(loadGametimer(id));
    }
    IEnumerator loadGametimer(AsaveData id)
    {
        PanelManager.Instance.CleanPanel2();
        PanelManager.Instance.LoadingShow(true);
        BagManager.Instance.initData();
        MapManager.Instance.init();
        loadJsonData(id);    //加载数据
        while (!PlayerManager.Instance.loadsuccess)
            yield return null;
        QuestManager.Instance.initData();
        TalkActionManager.Instance.init();
        BoxManager.Instance.init();
        while (!BoxManager.Instance.loadSuccess)
            yield return null;
        PoolManager.Instance.init();
        //加载npc数据
        NpcManager.Instance.initData();
        while (!NpcManager.Instance.isinitsuccess)
            yield return null;
        ShopManager.Instance.initData();
        //加载ui
        PanelManager.Instance.loadGameUI();
        //剧情
        PlotManager.Instance.init();

        //最后一步
        BoxManager.Instance.LoadSaverData();
        EventAction.Instance.TriggerAction(eventType.gameLoadSuccess);
        PanelManager.Instance.LoadingShow(false);
    }

    void loadJsonData(AsaveData dat)
    {
        string path = Main.S_SaverNames.CustomAtelier.ToString() + dat.id;
        if (AssetManager.checkFileExist(path))
        {//存在，读取
            gamedata = AssetManager.loadJson<GameData>(path);
        }
        else
        {
            gamedata = new GameData();
            gamedata.guid = dat.id;
            gamedata.configdata = new ConfigData();
            gamedata.configdata.initData();
            gamedata.playerdata = new PlayerData();
            gamedata.playerdata.initData();
            gamedata.playerdata.sname = dat.sname;
            AssetManager.saveJson(path, gamedata);
        }
        //加载读取地图数据
        MapManager.Instance.loadMapNode();
        PlayerManager.Instance.init(gamedata.playerdata);
    }
    public void saveGame()
    {
        PlayerManager.Instance.savePlayerData();
        QuestManager.Instance.saveQuestBar();
        NpcManager.Instance.saveNpcData();
        MapManager.Instance.saveMapData();
        ShopManager.Instance.saveShopData();
        AssetManager.saveJson(Main.S_SaverNames.CustomAtelier.ToString() + gamedata.guid, gamedata);
    }
}
