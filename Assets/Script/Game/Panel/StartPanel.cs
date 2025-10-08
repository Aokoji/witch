using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class StartPanel : PanelBase
{
    public Button startbtn;
    public Button setBtn;
    public Button exitbtn;
    public Animation animNode;

    public GameObject tag2Panel;    //存档界面
    public Button backmainbtn;
    public ui_startPanel_savetag part1;
    public ui_startPanel_savetag part2;
    public ui_startPanel_savetag part3;

    bool haveData;      //有存档吗

    public override void init()
    {
        startbtn.onClick.AddListener(startgameShowChooseTag);
        setBtn.onClick.AddListener(setPanel);
        tag2Panel.SetActive(false);
        backmainbtn.onClick.AddListener(() => { tag2Panel.SetActive(false); });
        part1.initData();
        part2.initData();
        part3.initData();
    }
    public override void initAnimType()
    {/*
        AnimationClip clip = animNode.GetClip("StartThroughAnim");
        if (clip == null)
        {
            AnimationClip load = AssetManager.loadAsset<AnimationClip>("anim/panelAnim/StartThroughAnim");
            animNode.AddClip(load, "StartThroughAnim");
            clip = load;
        }
        animNode.clip = clip;
        animNode.Play();*/
    }
    public override void Dispose()
    {
        unregisterEvent();
        Destroy(gameObject);
    }
    void startgameShowChooseTag()
    {
        var d = GameManager.Instance.getsaverData();
        part1.setData(d.saveList[0]);
        part2.setData(d.saveList[1]);
        part3.setData(d.saveList[2]);
        tag2Panel.SetActive(true);
    }

    void setPanel()
    {

    }
}
