using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Rendering.InspectorCurveEditor;

public class Mush_ui_FloatBar : UIBase
{
    public GameObject titleNone;
    public Text title;
    public Text curstate;       //空，成长中，可收获，营养不足，湿度不足,湿度过高
    public RectTransform linewet;
    public RectTransform linenut;

    public RectTransform needline1;
    public RectTransform needline2;

    public void resetData(MapMushData dat)
    {
        //显示数据
        if (dat.mushid == 0)
        {
            titleNone.SetActive(true);
            title.gameObject.SetActive(false);
            curstate.gameObject.SetActive(false);
            needline1.gameObject.SetActive(false);
            needline2.gameObject.SetActive(false);
        }
        else
        {
            title.text = TranslateConfig.getTranslate(dat.sname);
            string fintext = "成长中";
            Color c = ConfigConst.color_green_complete;
            if (dat.nutNum < dat.nutcost)
            {
                fintext = "营养不足";
                c = ConfigConst.color_red_undo;
            }
            if (dat.wetneed2>0 && dat.wetNum > dat.wetneed2)
            {
                fintext = "湿度过高";
                c = ConfigConst.color_red_undo;
            }
            if (dat.wetNum < dat.wetneed)
            {
                fintext = "湿度不足";
                c = ConfigConst.color_red_undo;
            }
            if (dat.growNeedDay == dat.growDay)
            {
                fintext = "可收获";
                c = ConfigConst.color_green_complete;
            }
            curstate.text = fintext;
            curstate.color = c;

            titleNone.SetActive(false);
            title.gameObject.SetActive(true);
            curstate.gameObject.SetActive(true);

            needline1.localPosition = new Vector3(dat.wetneed * 80 / 100, 0);
            needline1.gameObject.SetActive(true);
            if (dat.wetneed2 > 0)
            {
                needline2.localPosition = new Vector3(dat.wetneed2 * 80 / 100, 0);
                needline2.gameObject.SetActive(true);
            }
        }
        linewet.sizeDelta = new Vector2(dat.wetNum * 80 / 100, 8.5f);
        linenut.sizeDelta = new Vector2(dat.nutNum * 80 / 100, 8.5f);
    }
}
