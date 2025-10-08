using customEvent;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Map_Pot : Map_Connect
{
    public GameObject fire; //开火
    public GameObject soup;//煮汤

    SpriteRenderer soupSprite;      //改汤颜色
    private void Start()
    {
        soupSprite = soup.GetComponent<SpriteRenderer>();
    }

    protected override void refreshSelf()
    {
        base.refreshSelf();

    }

    public override void setConnect()
    {
        base.setConnect();
        //打开锅
        PanelManager.Instance.OpenPanel(E_UIPrefab.PotPanel);
    }

    public void playPotAnim()
    {
        //设置汤色

        openfire();
        openSoup();
    }
    

    void openfire()
    {
        AnimationTool.playAnimator2(fire, "house_potfire");
    }
    void openSoup()
    {
        AnimationTool.playAnimator2(soup, "house_potsoup");
    }
}
