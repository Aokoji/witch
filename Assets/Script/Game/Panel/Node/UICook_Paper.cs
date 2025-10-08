using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UICook_Paper : UIBase
{
    public Image titleImg;
    public Text titleName;
    public GameObject[] fireImg;

    public Image food1Img;
    public Image food2Img;
    public Image food3Img;
    public Text food1Txt;
    public Text food2Txt;
    public Text food3Txt;
    public Button backBtn;

    public void initData(UnityAction closeact)
    {
        backBtn.onClick.AddListener(closeact);
    }

    public void showPaper(t_Cook cookbook)
    {
        food2Img.gameObject.SetActive(false);
        food2Txt.gameObject.SetActive(false);
        food3Img.gameObject.SetActive(false);
        food3Txt.gameObject.SetActive(false);
        titleName.text = cookbook.sname;
        titleImg.sprite =GetSprite(A_AtlasNames.a_itemicon.ToString(),Config_t_Item.getOne(cookbook.connectid).iconname);
        //模糊食材区分
        bool iscom = cookbook.compatible > 0;
        if (iscom)
        {
            food1Img.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), gettypename(cookbook.compatible));
            food1Txt.text = TranslateConfig.getTranslate("任意" + ((ITEM_T2)cookbook.compatible).ToString());
        }
        else
        {
            t_Item aa = Config_t_Item.getOne(cookbook.idone);
            food1Img.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), aa.iconname);
            food1Txt.text = aa.sname;
        }
        if (cookbook.idtwo > 0)
        {
            var a = Config_t_Item.getOne(cookbook.idtwo);
            food2Img.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), a.iconname);
            food2Txt.text = a.sname;
            food2Img.gameObject.SetActive(true);
            food2Txt.gameObject.SetActive(true);
        }
        if (cookbook.idthree > 0)
        {
            var a = Config_t_Item.getOne(cookbook.idthree);
            food3Img.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), a.iconname);
            food3Txt.text = a.sname;
            food3Img.gameObject.SetActive(true);
            food3Txt.gameObject.SetActive(true);
        }
        for (int i = 1; i <= 3; i++)
            fireImg[i - 1].SetActive(i >= cookbook.fire);
        gameObject.SetActive(true);
    }


    string gettypename(int id)
    {
        string sname="";
        switch (id)
        {
            case (int)ITEM_T2.水果:sname = ConfigConst.cook_typename_fruit; break;
            case (int)ITEM_T2.蔬菜: sname = ConfigConst.cook_typename_veg; break;
            case (int)ITEM_T2.肉: sname = ConfigConst.cook_typename_meet; break;
            case (int)ITEM_T2.海鲜: sname = ConfigConst.cook_typename_seafood; break;
            case (int)ITEM_T2.调料: sname = ConfigConst.cook_typename_spices; break;
            default:break;
        }
        return sname;
    }

}
