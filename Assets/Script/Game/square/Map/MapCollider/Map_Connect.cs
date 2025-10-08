using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//进入范围可交互物体
public class Map_Connect : MonoBehaviour
{
    public GameObject talktips;

    protected bool istrigger;

    private void Start()
    {
        setTips(false);
    }
    public bool getTrigger()
    {
        return istrigger;
    }
    public void refresh()
    {
        istrigger = false;
        setTips(false);
        refreshSelf();
    }
    public virtual void setConnect()
    {
        //交互
    }
    protected virtual void setTips(bool isshow)
    {
        talktips.SetActive(isshow);
    }
    protected virtual void refreshSelf() { }
    protected virtual void triggerIn() { }
    protected virtual void triggerOut() { }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //显示交互提示
        if (collision.tag == ConfigConst.playerTag)
        {
            istrigger = true;
            setTips(true);
            triggerIn();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            istrigger = false;
            setTips(false);
            triggerOut();
        }
    }
}
