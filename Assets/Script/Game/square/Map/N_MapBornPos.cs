using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//地图怪物出生点信息
public class N_MapBornPos : MonoBehaviour
{
    public int[] id;  //出生怪物id
    public int[] rareid;        //稀有
    int curid;      //当天怪物id
    bool broked;
    EnemyBase obj;

    int days;

    public void refreshData()
    {
        if (days != PlayerManager.Instance.GetPlayerData().days)
        {
            broked = false;
            days = PlayerManager.Instance.GetPlayerData().days;
            if (id.Length > 0)
            {
                curid = id[Random.Range(0, id.Length)]; //随机id
                createnewobj();
            }
        }
        else
        {
            if (!broked && curid != 0)
                createnewobj();
        }
    }
    void createnewobj()
    {
        backobj();
        obj = MapManager.Instance.createNewEnemy(curid, transform.position);
        obj.setPosAndBron(transform.position);
        obj.ondestory = enemydead;
        obj.gameObject.SetActive(true);
    }

    void enemydead()
    {
        MapManager.Instance.backEnemy(obj);
        broked = true;
        obj = null;
    }
    public void backobj()
    {
        if (obj != null)
        {
            MapManager.Instance.backEnemy(obj);
            obj = null;
        }

    }
    public void createFirstEnemyTest()
    {
        backobj();
        obj = MapManager.Instance.createNewEnemy(id[0], transform.position);
        obj.setPosAndBron(transform.position);
        obj.ondestory = enemydead;
        obj.gameObject.SetActive(true);
    }
}
