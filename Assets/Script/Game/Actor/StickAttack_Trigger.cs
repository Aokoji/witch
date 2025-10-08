using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StickAttack_Trigger : MonoBehaviour
{
    Action<GameObject> ontrigger;
    string checkTag;

    public void initData(string tag,Action<GameObject> action)
    {
        checkTag = tag;
        ontrigger = action;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == checkTag)
        {
            ontrigger(collision.gameObject);
        }
    }
}
