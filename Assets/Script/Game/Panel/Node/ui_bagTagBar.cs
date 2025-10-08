using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using menupageName;

//背包顶上标签栏按钮
public class ui_bagTagBar : UIBase
{
    public Image img_light;
    public Image img_dark;
    public Button btn;
    public Text tagtext;
    public Text tagtext2;
    public GameObject newobj;

    public pagetype btnid;
    public GameObject noteAnim;

    public void initData(Action<pagetype> click)
    {
        tagtext.text = tagtext2.text = TranslateConfig.getTranslate(btnid.ToString());
        newobj.SetActive(false);
        img_light.gameObject.SetActive(false);
        img_dark.gameObject.SetActive(true);
        btn.onClick.AddListener(() => { click?.Invoke(btnid); });
        if (noteAnim != null)
            noteAnim.SetActive(false);
    }
    public void setNewObj() { newobj.SetActive(true); }
    public void setLight(bool islight)
    {
        img_light.gameObject.SetActive(islight);
        img_dark.gameObject.SetActive(!islight);
        if (newobj.activeSelf && pagetype.任务 == btnid)
            PlayerManager.Instance.GetPlayerData().redMainTip = false;
        newobj.SetActive(false);
    }
    public void setNoteHide()
    {
        if (btnid == pagetype.手札)
        {
            gameObject.GetComponent<Animation>().Stop();
            noteAnim.SetActive(false);
        }

    }
}
