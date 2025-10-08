using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;

public class Lgame_MagicCardNode : MonoBehaviour
{
    public GameObject frontImg;
    public GameObject backImg;

    public Text context;    //符号 理论上是图案  目前用文字代替

    public int startPosX;
    public int startPosY;
    Vector2 endPos;

    public string savecontx;

    Button btn;
    Anim_Simple_Move animnode;
    bool isclick;

    public void resetData(string contex,int r,int c,Action<Lgame_MagicCardNode> onclick)   //理论上是图片
    {
        if (btn == null)
        {
            btn = GetComponent<Button>();
            btn.onClick.AddListener(() => {
                if (!isclick) return;
                isclick = false;
                turnFront();
                onclick(this);
            });
        }
        animnode = GetComponent<Anim_Simple_Move>();
        frontImg.SetActive(false);
        backImg.SetActive(true);
        context.text = contex;
        savecontx = contex;
        startPosX = r;
        startPosY = c;
        isclick = false;
    }

    #region     动画
    public void setShowAnim(Vector2 pos,float time,Action callback)
    {
        animnode.setAndPlay(pos, time, callback);
    }
    public void turnFront()
    {
        animnode.setScaleAndMidPlay(0.4f, () =>
        {
            frontImg.SetActive(true);
            backImg.SetActive(false);
        });
    }
    public void turnBack()
    {
        animnode.setScaleAndMidPlay(0.4f, () =>
        {
            frontImg.SetActive(false);
            backImg.SetActive(true);
        });
    }

    //旋转
    public void RollAll(Vector2 pos,float time)
    {
        animnode.setAndPlay(pos, time, () => { isclick = true; });
        
    }
    //正确错误特效
    public void playChooseSuccess()
    {

    }
    public void playChooseFail()
    {
        gameObject.SetActive(false);
    }
    #endregion

}
