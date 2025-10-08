using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_MapQuestPlot9Invasion2_Battle : S_MapQuestActivationBase
{
    EnemyBase childEntity;

    bool ishappend = false;
    public override void checkMapOpenRefresh()
    {
        if (PlayerManager.Instance.getMainIndex() == 37)
        {
            if (ishappend)
                return;
            ishappend = true;
            //创造怪物
            if (childEntity == null)
            {
                childEntity = MapManager.Instance.createNewEnemy(7, transform.position);    //固定id5为任务怪物
                childEntity.setPosAndBron(transform.position);
                childEntity.ondestory = enemydead;
                childEntity.gameObject.SetActive(true);
            }

            PlotManager.Instance.startShortPlot(ConfigConst.talkID_PlotVillage2Attack, () =>
            {
                //开始行动
            });
    
        }
    }


    void enemydead()
    {
        MapManager.Instance.backEnemy(childEntity);
        childEntity = null;
        //清理完成后 
        QuestManager.Instance.questMainSubmit();
        PlayerManager.Instance.getPlayerEntity().setSpecialQusetAttackLock(true);
        gameObject.SetActive(false);
    }
}
