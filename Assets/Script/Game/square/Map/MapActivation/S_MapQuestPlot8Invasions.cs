using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_MapQuestPlot8Invasions : S_MapQuestActivationBase
{
    EnemyBase childEntity;


    public override void checkMapOpenRefresh()
    {
        if(PlayerManager.Instance.getMainIndex() == 37 && !PlayerManager.Instance.GetPlayerData().plot_isenterVillage)
        {
            PlayerManager.Instance.GetPlayerData().plot_isenterVillage = true;
            PlayerManager.Instance.getPlayerEntity().setSpecialQusetAttackLock(false);

            if (childEntity == null)
            {
                childEntity = MapManager.Instance.createNewEnemy(7, transform.position);    //固定id5为任务怪物
                childEntity.setPosAndBron(transform.position);
                childEntity.ondestory = enemydead;
                childEntity.gameObject.SetActive(true);
            }
            PlotManager.Instance.startShortPlot(ConfigConst.talkID_PlotVillageRound, () =>
            {

            });
        }
    }

    void enemydead()
    {
        MapManager.Instance.backEnemy(childEntity);
        childEntity = null;
        //当前地图清理完成后
        PlayerManager.Instance.GetPlayerData().plot_Invasion_isClearEnemy = true;
        PlotManager.Instance.startShortPlot(ConfigConst.talkID_PlotVillage1finish, () =>
        {

        });
    }
}
