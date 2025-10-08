using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapMove : MonoBehaviour
{
    public int pointindex;  //点id
    public int moveTo;
    public int targetDirect;//目标点id

    public GameObject bornPos;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            //非封锁状态  正常跳图
            if (!MapManager.Instance.getMapLock() || moveTo == 2)
            {
                sendjumpmap();
                return;
            }
            if (PlayerManager.Instance.getMainIndex() == 37)
            {//特殊情况   剧情1入侵事件
                if (moveTo == 101 && !PlayerManager.Instance.GetPlayerData().plot_isenterVillage)
                {
                    sendjumpmap();
                    return;
                }
                if (moveTo == 102)
                {//第一次进村子
                    if (!PlayerManager.Instance.GetPlayerData().plot_Invasion_isClearEnemy)
                    {
                        sendjumpmap();
                        return;
                    }
                }
                if (moveTo == 108)
                {
                    if (PlayerManager.Instance.GetPlayerData().plot_Invasion_isClearEnemy)
                        sendjumpmap();
                    else if(!PlayerManager.Instance.GetPlayerData().plot_isenterVillage)
                        PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_InvasionLocked));
                    else
                        PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_mapmoveLocked));
                    return;
                }
            }
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_mapmoveLocked));

        }
    }
    void sendjumpmap()
    {
        EventAction.Instance.TriggerAction(eventType.controlClose);
        MapManager.Instance.changeMapTo(moveTo, targetDirect);
    }
    /*
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            if (PlayerManager.Instance.playmovelock)
                PlayerManager.Instance.delockMove();
        }
    }*/
    public Vector3 getBorn() { return bornPos.transform.position; }
}
