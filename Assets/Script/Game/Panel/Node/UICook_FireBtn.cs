using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICook_FireBtn : UIBase
{
    public Image fireChild;
    public int level;

    public void initData(Action<int> clickact)
    {
        if (level == 1)
            fireChild.gameObject.SetActive(true);
        else
            fireChild.gameObject.SetActive(false);
        GetComponent<Button>().onClick.AddListener(() => { clickact(level); });
    }

    public void setLevel(int lv)
    {
        fireChild.gameObject.SetActive(level <= lv);
    }
}
