using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FishPanel : PanelBase
{
    public Transform fishrodPoint1;
    public Transform fishrodPoint2;
    public Transform fishHeadPoint;
    public Transform endpoint;
    public Transform runpoint;
    public Transform fishObj;  //鱼本体

    public Text playerPhyText;  //体力条
    public Text fishPhyText;
    public Text rodPhyText; //杆
    public Text fishFLevel;

    public UI_Pop_FishSettle popWindow;

    public ButtonPressHandler pageclick;
    public Button giveupclick;
    public RectTransform lineobj;

    bool plock;
    bool isforceing;    //是否在发力
    bool isforceUseup;  //是否力竭
    int rodusePhy = 80;
    int playerphy = 100;
    int fishphy=130;    //体力
    float fishRecover = 1.2f; //恢复系数

    float fishForce;
    float playerForce;
    Vector2 moveDirect; //移动向量

    float fgap; //力量损耗  update计数
    float roduseGap;    //损耗计数

    public override void init()
    {
        fishForce = 0;
        playerForce = 0;
        roduseGap = 0;
        plock = true;
        moveDirect = Vector2.zero;
        isforceing = false;
        isforceUseup = false;
        pixvec= new Vector2(BoxManager.Instance.mainCamera.self.pixelWidth, BoxManager.Instance.mainCamera.self.pixelHeight);
        pageclick.btnpressdown = onclickForce;
        pageclick.btnpressup = onclickRelase;
        lineobj.position = fishrodPoint1.position;
        fishrodPoint2.gameObject.SetActive(false);
        drawLine();
        refreshPlayerPhy();
        refreshRodPhy();
        refreshFishPhy();
        popWindow.initData(onclickPopConfirm);
        popWindow.gameObject.SetActive(false);
        //+++假定一个fish数据
        RunSingel.Instance.laterDo(1f, startFish);
    }

    void startFish()
    {   //开始钓鱼
        plock = false;
    }
    void EndFishComplete()
    {//掉到了
        plock = true;
        popWindow.showPop(56);
    }
    void EndFishRunaway()
    {//鱼跑了
        plock = true;
        popWindow.showPop(0);
    }


    void playerForceUseUp()
    {//力竭
        PanelManager.Instance.showTips3("体力耗尽");
        isforceUseup = true;
        isforceing = false;
    }
    void playerForceRelease()
    {//力竭结束
        isforceUseup = false;
    }


    void refreshPlayerPhy()
    {
        playerPhyText.text = playerphy.ToString();
    }
    void refreshRodPhy()
    {
        rodPhyText.text = rodusePhy.ToString();
    }
    void refreshFishPhy()
    {
        fishPhyText.text = fishphy.ToString();
    }


    void onclickForce()
    {
        if (isforceUseup || plock) return;
        isforceing = true;
        fgap = 0;
    }
    void onclickRelase()
    {
        isforceing = false;
        fgap = 0;
    }
    void onclickGiveUp()
    {

    }
    void onclickPopConfirm()
    {
        commonClose();
    }
    private void Update()
    {
        if (plock) return;
        //Debug.DrawLine(fishrodPoint.position, fishHeadPoint.position, Color.white);
        randomFishState();
        fishMoving();
    }
    void fishMoving()
    {
        //计算玩家力
        if (isforceing)
        {
            playerForce = 1;
            moveDirect.x = fishForce - playerForce;
            fgap += Time.deltaTime * 8 * (moveDirect.x + 1.5f);
            if (fgap > 1)
            {
                playerphy -= 1;
                fgap = 0;
                if (playerphy <= 0)
                    playerForceUseUp();
                refreshPlayerPhy();
            }
        }
        else
        {
            playerForce = 0;
            moveDirect.x = fishForce - playerForce;
            if (playerphy >= 100)
            {
                
            }
            else
            {
                fgap += Time.deltaTime * 15;
                if (fgap > 1)
                {
                    playerphy += 1;
                    fgap = 0;
                    if (isforceUseup && playerphy >= 30)
                        playerForceRelease();
                    refreshPlayerPhy();
                }
            }
        }
        //计算鱼力
        if (moveDirect.x != 0)
        {
            if (moveDirect.x > -0.2f && isforceing)
            {//计算杆子
                roduseGap += Time.deltaTime * 16 * (moveDirect.x + 0.6f);
                if (roduseGap > 1)
                {
                    roduseGap = 0;
                    rodusePhy--;
                    refreshRodPhy();
                    if (rodusePhy <= 0)
                        EndFishRunaway();
                }
            }
            if(moveDirect.x>=0.8f)  //放线保护
                fishObj.Translate(moveDirect * Time.deltaTime * 1.2f);
            else
                fishObj.Translate(moveDirect * Time.deltaTime * 1.8f);
        }
        drawLine();
        if (fishHeadPoint.position.x <= endpoint.position.x)
            EndFishComplete();
        if (fishHeadPoint.position.x >= runpoint.position.x)
            EndFishRunaway();
    }
    //鱼发力系数     60%发力几率，发力分布4321   发力时常1-3  发力消耗-1，1，1.5，2，3    发力系数0，0.5，1，1.2，1.5
    float[] f_spend = { 0.8f, 1.2f, 1.5f, 2f };    //消耗速度
    float[] f_fnum = { 0.5f, 0.9f, 1.2f, 1.5f };   //发力系数
    float f_numGap;
    float fspend;
    bool isfishFup;
    bool isfishForcing;
    bool shortForcing;  //短发力周期
    void randomFishState()
    {
        if (isfishForcing && !isfishFup)
        {
            if (!shortForcing)
            {
                isfishForcing = false;
                return;
            }
            //发力计算
            f_numGap += Time.deltaTime * 15 * fspend;
            if (f_numGap >= 1)
            {
                f_numGap = 0;
                fishphy--;
                refreshFishPhy();
                if (fishphy <= 0)
                {
                    isfishFup = true;
                }
            }
        }
        else
        {
            //得到一个状态
            if (fishphy >= 60)
            {
                //必发力
                isfishForcing = true;
                randFishForce();
                return;
            }

            if (isfishFup)
            {
                isfishForcing = false;
                shortForcing = false;
            }
            //是否发力rand
            if (!shortForcing && !isfishFup)
            {
                shortForcing = true;
                int a = Random.Range(0, 9);
                if (a >= 3)
                {
                    randFishForce();
                    return;
                }
                else
                    RunSingel.Instance.laterDo(1f, setShortRelease);
            }
            f_numGap += Time.deltaTime * 12* fishRecover;
            fishForce = 0;
            fishFLevel.text = fishForce.ToString();
            if (f_numGap >= 1)
            {
                f_numGap = 0;
                fishphy++;
                refreshFishPhy();
            }
            if (isfishFup && fishphy >= 20)
                isfishFup = false;
        }
    }
    void randFishForce()
    {
        int index = 0;
        int rand = Random.Range(0, 9);
        if (rand < 4)
            index = 0;
        else if (rand < 7)
            index = 1;
        else if (rand < 9)
            index = 2;
        else
            index = 3;
        f_numGap = 0;
        fishForce = f_fnum[index];
        fspend = f_spend[index];
        fishFLevel.text = fishForce.ToString();
        isfishForcing = true;
        shortForcing = true;
        RunSingel.Instance.laterDo(Random.Range(0.5f, 1.8f), setShortRelease);
    }
    void setShortRelease()
    {
        shortForcing = false;
    }

    //--------------划线-------------
    Vector2 directcur;
    Vector2 forcepos2;
    Vector2 pixvec;
    void drawLine()
    {
        Vector2 f1 = BoxManager.Instance.cameraUI.WorldToViewportPoint(fishHeadPoint.position);
        if (isforceing)
        {
            lineobj.position = fishrodPoint2.position;
            forcepos2= BoxManager.Instance.cameraUI.WorldToViewportPoint(fishrodPoint2.position);
            fishrodPoint2.gameObject.SetActive(true);
            fishrodPoint1.gameObject.SetActive(false);
        }
        else
        {
            lineobj.position = fishrodPoint1.position;
            forcepos2 = BoxManager.Instance.cameraUI.WorldToViewportPoint(fishrodPoint1.position);
            fishrodPoint2.gameObject.SetActive(false); 
            fishrodPoint1.gameObject.SetActive(true);
        }
        directcur = (f1 - forcepos2) * pixvec;
        float length = directcur.magnitude;
        float angle = Mathf.Atan2(directcur.y, directcur.x) * Mathf.Rad2Deg;

        // 设置线段属性
        lineobj.sizeDelta = new Vector2(length, lineobj.sizeDelta.y); // 长度和粗细
        lineobj.localEulerAngles = new Vector3(0, 0, angle); // 旋转角度
        
    }

    void closeaction()
    {

        commonClose();
    }

}
