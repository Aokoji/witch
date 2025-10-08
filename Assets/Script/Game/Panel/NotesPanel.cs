using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NotesPanel : PanelChildBase
{
    public ui_bagNoteTagBar[] fourTag;
    public UIBase[] childpanel;

    public override void init()
    {
        base.init();
        for(int i = 0; i < fourTag.Length; i++)
        {
            fourTag[i].initData(setPanel);
            childpanel[i].initData();
            childpanel[i].gameObject.SetActive(false);
        }
        setPanel(fourTag[0]);
    }

    ui_bagNoteTagBar curchoose;
    void setPanel(ui_bagNoteTagBar page)
    {
        if (curchoose == page) return;
        if (curchoose != null)
        {
            curchoose.resetData();
            childpanel[(int)curchoose.bartype].gameObject.SetActive(false);
        }
        curchoose = page;
        curchoose.setChoose();
        childpanel[(int)curchoose.bartype].reshow();
    }

    public override void reshow()
    {
        base.reshow();
        foreach (var i in fourTag)
        {
            i.resetData();
        }
        setPanel(fourTag[0]);
    }
}
public enum bagNoteType
{
    ¹ÖÎï,
    Ò©²Ä,
    Á¶½ð,
    Ä§·¨,
}