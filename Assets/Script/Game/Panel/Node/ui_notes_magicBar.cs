using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ui_notes_magicBar : UIBase,IPointerEnterHandler,IPointerExitHandler
{
    public GameObject activeImg;
    public GameObject unactiveImg;
    public Text context;
    public Transform messpos;

    t_Magic _data;
    string translate;
    //Î´ÖªµÄÄ§·¨
    public void setData(t_Magic data)
    {
        _data = data;
        context.text = data.sname;
        activeImg.SetActive(true);
        unactiveImg.SetActive(false);
        translate = TranslateConfig.getTranslate(Config_t_Item.getOne(data.fanxiang).describe);
    }
    public void setData(string unknow)
    {
        _data = null;
        context.text = unknow;
        activeImg.SetActive(false);
        unactiveImg.SetActive(true);
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_data != null)
        {
            PanelManager.Instance.showMessTip2(translate, messpos.position);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_data != null)
            PanelManager.Instance.hideMessTip();
    }
}
