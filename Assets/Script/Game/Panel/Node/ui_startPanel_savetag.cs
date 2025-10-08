using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static Main;

public class ui_startPanel_savetag : UIBase
{
    public Button deleteSaver;
    public GameObject messfather;
    public GameObject nosave;

    public Text txt_sname;
    public Text txt_date;
    public Text txt_creatime;
    public Button choosebtn;

    public override void initData()
    {
        deleteSaver.onClick.AddListener(ondelete);
        choosebtn.onClick.AddListener(onchoose);
    }

    AsaveData _data;
    public void setData(AsaveData dat)
    {
        _data = dat;
        if (dat.id == 0)
        {
            nosave.SetActive(true);
            messfather.SetActive(false);
        }
        else
        {
            nosave.SetActive(false);
            messfather.SetActive(true);
            txt_sname.text = dat.sname;
            txt_date.text = TranslateConfig.getTranslate(dat.dateseason) + dat.dateday + " " + TranslateConfig.getTranslate(dat.dateweek);
            txt_creatime.text = dat.savertime;
        }
    }

    void onchoose()
    {
        if (_data.id == 0)
        {
            //创建新存档
            PanelManager.Instance.showTips2("是否创建新存档", () =>
            {
                var aa = GameManager.Instance.getsaverData();
                _data.sname = "Lilith";
                _data.id = aa.guid;
                _data.dateseason = "春";
                _data.dateday = "1";
                _data.dateweek = "星期一";
                aa.guid++;
                //_data.savertime = DateTime.Now;
                setData(_data);
                GameManager.Instance.saveGameData();
            });
        }
        else
        {
            GameManager.Instance.loadGame(_data);
        }
    }

    void ondelete()
    {
        PanelManager.Instance.showTips2("确定删除记录？", () =>
        {
            GameManager.Instance.deleteGameData(_data.id);
            _data.id = 0;
            setData(_data);
            GameManager.Instance.saveGameData();
        });
    }
}
