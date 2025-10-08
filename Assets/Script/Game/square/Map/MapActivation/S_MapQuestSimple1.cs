using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_MapQuestSimple1 : S_MapQuestActivationBase
{
    EnemyBase childEntity;
    int guid;
    //主线任务  蘑菇怪入侵
    protected override void initDataRewrite()
    {
        guid = 0;
        gameObject.SetActive(false);
    }

    public override void startActive()
    {
        gameObject.SetActive(true);
        if (childEntity == null)
        {
            childEntity = MapManager.Instance.createNewEnemy(5, transform.position);    //固定id5为任务怪物
            childEntity.setPosAndBron(transform.position);
            childEntity.ondestory = enemydead;
            childEntity.gameObject.SetActive(true);
        }
    }
    public override void checkMapOpenRefresh()
    {
        //检测是否已经达成
        var aa = PlayerManager.Instance.getplayerQuestList();
        foreach(var i in aa)
        {
            if (i._data.questType == (int)QUEST_TYPE.特殊触发类型 && i._data.questWeight == specialGUID)   //固定的打怪任务
            {
                guid = i.guid;
                if (i.compCounts[0] < 1)
                {
                    startActive();
                }
                return;
            }
        }
    }
    void enemydead()
    {
        MapManager.Instance.backEnemy(childEntity);
        childEntity = null;
        PlayerManager.Instance.specialSetQuestCompNum(guid, 0, 1);
        PanelManager.Instance.getheader().addQuestWillTip(TranslateConfig.getTranslate("入侵的蘑菇怪") + "1/1");
    }
    public override void hideAction()
    {
        if (childEntity != null)
            MapManager.Instance.backEnemy(childEntity);
        childEntity = null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            PlayerManager.Instance.getPlayerEntity().setSpecialQusetAttackLock(false);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            PlayerManager.Instance.getPlayerEntity().setSpecialQusetAttackLock(true);
        }
    }
}
