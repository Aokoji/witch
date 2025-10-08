using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NodeTalkingActor : MonoBehaviour
{
    public GameObject tipnode;

    int npcid;

    public void initData(int id)
    {
        tipnode.SetActive(false);
        npcid = id;
    }
    private void Start()
    {
        tipnode.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == ConfigConst.playerTag)
        {
            tipnode.SetActive(true);
            TalkActionManager.Instance.setTalkActive(npcid);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == ConfigConst.playerTag)
        {
            tipnode.SetActive(false);
            TalkActionManager.Instance.unsetTalkActive(npcid);
        }
    }
}
