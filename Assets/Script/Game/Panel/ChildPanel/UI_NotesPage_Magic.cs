using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_NotesPage_Magic : UIBase
{
    public GameObject childprefab;

    List<GameObject> childlist;

    public override void initData()
    {
        childlist = new List<GameObject>();
        childprefab.gameObject.SetActive(false);
        var haveid = PlayerManager.Instance.GetPlayerData().learndMagic;
        string unknow = TranslateConfig.getTranslate(ConfigConst.txt_bagNote_magicUnknow);
        foreach (var i in Config_t_Magic._data)
        {
            var item = Instantiate(childprefab);
            item.transform.localScale = Vector3.one;
            item.transform.SetParent(transform,false);
            childlist.Add(item);
            if(haveid.Contains(i.Value.id))
                item.GetComponent<ui_notes_magicBar>().setData(i.Value);
            else
                item.GetComponent<ui_notes_magicBar>().setData(unknow);
            item.SetActive(true);
        }
    }
    public override void reshow()
    {
        gameObject.SetActive(true);
    }
}
