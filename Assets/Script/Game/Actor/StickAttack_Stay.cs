using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StickAttack_Stay : MonoBehaviour
{
    Action ontrigger;
    Action onleave;
    string checkTag;

    public void initData(string tag,Action actionenter,Action actionexit)
    {
        checkTag = tag;
        ontrigger = actionenter;
        onleave = actionexit;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == checkTag)
        {
            ontrigger();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == checkTag)
        {
            onleave();
        }
    }
}
