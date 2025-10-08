using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class BattleTest : MonoBehaviour
{
    public PlayerController player;
    public EnemyTestModel enemy;
    public ui_bottomBar btnbar;

    KeyBoradCtrl key;
    PlayerData p;
    void Start()
    {
        PanelManager.Instance.init();
        key = new KeyBoradCtrl();
        BagManager.Instance.initData();
        TableManager.Instance.init();
        for (int i = 0; i < 3; i++)
            BagManager.Instance.baglist[i] = new Dictionary<int, BagData>();
        p = new PlayerData();
        p.initData();
        PlayerManager.Instance.init(p);
        PoolManager.Instance.init();
        player.initData();
        enemy.initData();
        for (int i = 11; i <= 19; i++)
            BagManager.Instance.getItemBag(i, 1);
        btnbar.initList();
    }

    private void Update()
    {
        EventAction.Instance.TriggerAction(eventType.mainUpdate);
    }
}
