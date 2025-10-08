using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;

public class PoolManager : CSingel<PoolManager>
{
    //现成的所有物体实例池
    Dictionary<string, Queue<PoolBase>> mainpool;
    //针对弹道粒子    原型
    Dictionary<int, GameObject> bulletPref;
    Dictionary<string, GameObject> fatherObjPool;

    //----- 活动中变量

    List<PoolBase> activingBullet;          //全部活动池

    string path = "ui/particle/";

    public void init()
    {
        mainpool = new Dictionary<string, Queue<PoolBase>>();
        bulletPref = new Dictionary<int, GameObject>();
        fatherObjPool = new Dictionary<string, GameObject>();
        activingBullet = new List<PoolBase>();
        EventAction.Instance.AddEventGather(eventType.mainUpdate, onUpdate);
    }
    public PoolBase CreateObj(string path,string name)
    {
        PoolBase result;
        if (mainpool.ContainsKey(name) && mainpool[name].Count>0)
            result = mainpool[name].Dequeue();
        else
        {
            if (!fatherObjPool.ContainsKey(name))
            {
                var obj = new GameObject(name + "Pool");
                obj.transform.SetParent(BoxManager.Instance.getPoolRank());
                obj.transform.localPosition = Vector3.zero;
                fatherObjPool.Add(name, obj);
                mainpool[name] = new Queue<PoolBase>();
            }
            var b = AssetManager.loadAsset<GameObject>(path + name);
            result = UnityEngine.Object.Instantiate(b).GetComponent<PoolBase>();
            result.transform.SetParent(fatherObjPool[name].transform);
        }
        return result;
    }
    public void BackObj(string sname, PoolBase obj)
    {
        obj.gameObject.SetActive(false);
        obj.onBack();
        mainpool[sname].Enqueue(obj);
    }


    public void onUpdate()
    {
        if (activingBullet.Count > 0)
        {
            for (int i = 0; i < activingBullet.Count; i++)
            {
                activingBullet[i].moving();
            }
        }
    }
}

