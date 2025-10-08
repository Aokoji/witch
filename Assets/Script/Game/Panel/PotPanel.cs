using customEvent;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PotPanel : PanelBase
{
    public GameObject potFather;    //锅组件
    public GameObject leftFather;   //配方选择
    public coreplay_potCreate_peifangMessage leftMessage;  //该配方信息
    public GameObject rightFather;  //背包物品
    public GameObject cookFather;  //炼药信息
    public GameObject messageFather;    //添加物品
    public GameObject fireRoot;

    public GameObject scrollBagPrefab;
    public UITool_ScrollView scrollBagItems;    //背包物品
    public GameObject scrollBookPrefab;
    public UITool_ScrollView scrollBookWill;    //配方
    public GameObject scrollHadAddShowPrefab;
    public UITool_ScrollView scrollHadAdd;  //已加入的物品，简略图

    public Text noPeifangText;
    public Button peifangMessStart; //配方详情的开始配置
    public Button potOpenBtn;   //锅交互按钮
    public Button endpotBtn;    //结束炼制
    public Button back;
    public Button backChoose;   //返回选择
    //锅
    public GameObject potNofire;    //不加热锅
    public GameObject potInfire;    //加热锅图片
    public GameObject fireAnim;     //火焰动画
    public Image waterFeiteng; //沸腾动画
    public Image waterPutIn;   //加入水花
    public Image yanwuAnim;    //烟雾动画
    public GameObject stickAnim;    //搅拌动画
    public Image stickchild;    //搅拌水花

    //面板
    public RectTransform prop_wendu;    //温度
    public RectTransform prop_ronghe;   //融合
    public RectTransform prop_yaoxing;  //药性
    public GameObject highLight_wendu;
    public GameObject highLight_ronghe;
    public GameObject highLight_yaoxing;
    public Text txt_wendu;  //温度显示
    public RectTransform prop_1R;
    public RectTransform prop_1L;
    public RectTransform prop_2R;
    public RectTransform prop_2L;
    public RectTransform prop_3R;
    public RectTransform prop_3L;
    public RectTransform prop_4R;
    public RectTransform prop_4L;
    public Text prop_tx1R;
    public Text prop_tx1L;
    public Text prop_tx2R;
    public Text prop_tx2L;
    public Text prop_tx3R;
    public Text prop_tx3L;
    public Text prop_tx4R;
    public Text prop_tx4L;
    public GameObject prop_hundun;
    public RectTransform prop5;
    public Text prop_tx5;
    public RectTransform tag_wendu1;
    public RectTransform tag_wendu2;
    public RectTransform tag_yaocai;
    public ui_potLine_allowSpeed prop_sp1;
    public ui_potLine_allowSpeed prop_sp2;

    //已添加
    public ui_itemNodeSmall zhuyao1;
    public ui_itemNodeSmall zhuyao2;
    public ui_itemNodeSmall potMainFinal;

    //火控
    public ButtonPressHandler btn_firePlus;
    public ButtonPressHandler btn_fireMinus;
    public Text fireNum;
    public Image firePoint; //当前显示

    public Image dropImg;   //拖拽图片

    bool IsMoveItem;    //物品移动
    bool Isadded;   //添加过物品后开始降低融合
    bool islockline;    //更新进度开关，计时器代替的低频update
    List<ui_itemNodeSmall> addedItems;

    List<ui_itemNodeChoose> curbagList;
    public override void init()
    {
        base.init();
        addedItems = new List<ui_itemNodeSmall>();
        curbagList = new List<ui_itemNodeChoose>();
        scrollBagItems.initConfig(scrollBagPrefab);
        scrollBookWill.initConfig(scrollBookPrefab);
        scrollHadAdd.initConfig(scrollHadAddShowPrefab);
        IsMoveItem = false;
        Isadded = false;
        islockline = true;
        curisWaterFeiteng = false;
        //初始化配方界面和数据
        var pscroll = PlayerManager.Instance.GetPlayerData().peifang_med;
        if (pscroll.Count <= 0)
        {
            noPeifangText.gameObject.SetActive(true);
            scrollBookWill.gameObject.SetActive(false);
        }
        else
        {
            noPeifangText.gameObject.SetActive(false);
            scrollBookWill.gameObject.SetActive(true);
            foreach (var i in pscroll)
            {
                var b = scrollBookWill.addItemDefault().GetComponent<ui_barNode_potChooseScroll>();
                b.initData(i, onChooseBookMessage);
            }
        }
        scrollBookWill.reCalculateHeigh();
        cookFather.gameObject.SetActive(false);
        dropImg.gameObject.SetActive(false);
        potOpenBtn.onClick.AddListener(onClickPotAdded);
        endpotBtn.onClick.AddListener(() => { onclickSettleBtn(); });
        back.onClick.AddListener(closeaction);
        peifangMessStart.onClick.AddListener(setPageChooseMainmed);
        backChoose.onClick.AddListener(onClickBackChooseBook);
        btn_firePlus.btnpressdown = onclickFirePlus;
        btn_fireMinus.btnpressdown = onclickFireMinus;
        btn_firePlus.btnpressup = onleaveFire;
        btn_fireMinus.btnpressup = onleaveFire;
        setPageChooseBook();
    }

    #region 界面控制---------
    Color waterNormal = new Color(0.75f, 0.85f, 1);   //普通水
    Color curcolor;
    Color lastColor;
    //选择配方
    void setPageChooseBook()
    {
        //显示选择配方
        addedItems.Clear();
        curIndexColor = 0;
        AnimationTool.playAnimation(leftFather, "pot_peifangShow");   //显示选项
        //隐藏物品和信息板
        rightFather.SetActive(false);
        messageFather.SetActive(false);
        fireRoot.SetActive(false);
        cookFather.SetActive(false);
        leftMessage.gameObject.SetActive(false);
        endpotBtn.gameObject.SetActive(false);

        potNofire.SetActive(true);
        potInfire.SetActive(false);
        fireAnim.SetActive(false);
        curcolor = lastColor = waterNormal;
        waterFeiteng.color = curcolor;
        AnimationTool.playAnimator2(waterFeiteng.gameObject, "pot_waterNormal");
        waterPutIn.gameObject.SetActive(false);
        yanwuAnim.gameObject.SetActive(false);
        stickAnim.gameObject.SetActive(false);
}
    //显示配方详细信息
    ui_barNode_potChooseScroll curobj;
    void onChooseBookMessage(ui_barNode_potChooseScroll obj)
    {
        if (curobj == obj) return;
        if (curobj != null)
            curobj.setUnchoose();
        else
            AnimationTool.playAnimation(leftMessage.gameObject, "pot_peifangMessShow");
        curobj = obj;
        leftMessage.setData(obj.getID());
    }
    //二阶段 选择主药(由按钮开启）
    void setPageChooseMainmed()
    {
        //开启应该检测是否满足主药都有
   
        //配方缩回
        AnimationTool.playAnimation(leftFather, "pot_peifangHide");
        AnimationTool.playAnimation(leftMessage.gameObject, "pot_peifangMessHide");
        AnimationTool.playAnimation(fireRoot, "pot_fireCtrlShow");
        AnimationTool.playAnimation(messageFather, "pot_yaocaiShow");
        curcolor = lastColor = waterNormal;
        waterFeiteng.color = curcolor;
        curpotion = curobj.getData();
        //药材初始化
        potMainFinal.initData(curpotion.id);
        zhuyao1.initData(curpotion.medMain1);
        zhuyao1.setGray(true);
        med1ok = false;
        curFireAnimRank = 0;
        if (curpotion.medMain2 > 0)
        {
            zhuyao2.gameObject.SetActive(true);
            zhuyao2.initData(curpotion.medMain2);
            zhuyao2.setGray(true);
            med2ok = false;
        }
        else
        {
            med2ok = true;
            zhuyao2.gameObject.SetActive(false);
        }
        scrollHadAdd.recycleAll();
        //混沌
        prop_hundun.SetActive(curpotion.propNeed5 > 0);
        //物品加载
        scrollBagItems.recycleAll();
        var bag = BagManager.Instance.bagitem;
        string trans = TranslateConfig.getTranslate(ConfigConst.tip_peifangCreate_chooseMainMed);
        foreach (var i in bag)
        {
            if (i.Value.itemType2 == (int)ITEM_T2.药材 || i.Value.itemType2 == (int)ITEM_T2.怪物素材 || i.Value.itemType2 == (int)ITEM_T2.蘑菇)
            {
                ui_itemNodeChoose t = scrollBagItems.addItemDefault().GetComponent<ui_itemNodeChoose>();
                t.initData(onClickBagList);
                t.setData(i.Value);
                t.setLockShadowUsed(true);
                t.setShadowTip(trans);
                if (i.Value.id == curpotion.medMain1 || i.Value.id == curpotion.medMain2)
                    t.setShadow(false);
                else
                    t.setShadow(true);
                curbagList.Add(t);
            }
        }
        scrollBagItems.reCalculateHeigh();
        AnimationTool.playAnimation(rightFather, "pot_bagShow");
        resetWendu();//重置数值
        highLight_wendu.SetActive(false);
        highLight_ronghe.SetActive(false);
        highLight_yaoxing.SetActive(false);
        refreshTagBarText();//初始化数据
        onChangeFireControl();  //更新火
        iswenduOK = false;
        speed1_wendu = 0; speed2_ronghe = 0;
        resetSpeedState();
        refreshYaoMess();
        //设置区间
        tag_wendu1.gameObject.SetActive(true);
        tag_wendu1.localPosition = new Vector2(curobj.getData().tempNeed1 * lineWidthConst / 100, 0);
        tag_wendu2.gameObject.SetActive(true);
        tag_wendu2.localPosition = new Vector2(curobj.getData().tempNeed2 * lineWidthConst / 100, 0);
        tag_yaocai.gameObject.SetActive(true);
        tag_yaocai.localPosition = new Vector2(curobj.getData().drugNeed * lineWidthConst / 100, 0);
        AnimationTool.playAnimation(cookFather, "pot_cookMessShow");
        ismainRank = true;
        islockline = false;
        StartCoroutine(movingLines());//开计时器
    }
    //自由选择
    void setPageFreeChoose()
    {
        ismainRank = false;
        foreach (var i in curbagList)
            i.setShadow(false);
    }
    //返回配方选择
    void onClickBackChooseBook()
    {
        if (curobj != null)
        {
            curobj.setUnchoose();
            curobj = null;
        }
        if (addedItems.Count > 0 || (zhuyao1.getData() != null || zhuyao2.getData() != null))
            onclickSettleBtn();
        else
            setPageChooseBook();
    }
    #endregion
    t_Potion curpotion;
    int lineWidthConst = 160;   //进度条标量160统一改
    int yaoxing_mainConst = 4;    //主药额外提升
    float yaoxing_mainLess = 0.75f;    //主药负面抵抗消减
    float ronghe_stickAdd = 0.06f;  //搅拌影响率

    bool med1ok;
    bool med2ok;

    bool ismainRank;    //主药阶段
    float speed1_wendu;   //温度变化速率      =火焰速率+短期速率+长期速率
    float speed2_ronghe;   //融合变化速率

    float curWendu; //当前温度
    float curRonghe;
    float curYaoxing;

    float wendu_Fire;    //火焰温度 （自控
    float wendu_FireSpeed;//火焰速率    
    float wendu_shortItem;  //材料短期影响（速率
    float wendu_longItem;   //材料长期影响（速率
    float ronghe_cailiaoDown;   //材料影响的下降率  //基础下降系数0.05
    float ronghe_cailiaoUp;     //材料影响上升率//一般外物提升

    float wendu_fewSpeed=0.005f;   //最低变化率（防止靠近过低

    bool iswenduOK;

    int yaoxing_prop1;  //硬化，黏着
    int yaoxing_prop2;  //毒性，恢复
    int yaoxing_prop3;  //幻觉，清醒
    int yaoxing_prop4;  //寒冷，灼热
    int yaoxing_hundun;

    int curFireAnimRank;    //当前火焰等级
    bool curisWaterFeiteng;
    /// <summary>
    /// 刷新速度箭头提示
    /// </summary>
    void resetSpeedState()
    {
        if(speed1_wendu==wendu_fewSpeed)
            prop_sp1.setData(0);
        else
            prop_sp1.setData(speed1_wendu);
        prop_sp2.setData(speed2_ronghe);

        //同时跟新火焰动画
        if (wendu_Fire <= 0)
        {
            curFireAnimRank = 0;
            potNofire.SetActive(true);
            potInfire.SetActive(false);
            fireAnim.SetActive(false);
        }
        else
        {
            potNofire.SetActive(false);
            potInfire.SetActive(true);
            if (wendu_Fire >= 70)//大火
            {
                if (curFireAnimRank != 3)
                {
                    curFireAnimRank = 3;
                    AnimationTool.playAnimator2(fireAnim, "pot_fireRank3");
                }
            }
            else if (wendu_Fire >= 30)
            {
                if (curFireAnimRank != 2)
                {
                    curFireAnimRank = 2;
                    AnimationTool.playAnimator2(fireAnim, "pot_fireRank2");
                }
            }
            else
            {
                if (curFireAnimRank != 1)
                {
                    curFireAnimRank = 1;
                    AnimationTool.playAnimator2(fireAnim, "pot_fireRank1");
                }
            }
        }

        //沸腾动画
        if (curWendu >= 30)
        {
            if (!curisWaterFeiteng)
            {
                curisWaterFeiteng = true;
                AnimationTool.playAnimator2(waterFeiteng.gameObject, "pot_waterFeiteng");
            }
        }
        else
        {
            if (curisWaterFeiteng)
            {
                curisWaterFeiteng = false;
                AnimationTool.playAnimator2(waterFeiteng.gameObject, "pot_waterNormal");
            }
        }
    }
    void resetWendu()
    {//重置数值
        wendu_Fire = 0;
        wendu_FireSpeed = 0;
        wendu_shortItem = 0;
        wendu_longItem = 0;
        curWendu = 0;
        curRonghe = 100;
        curYaoxing = 0;
        ronghe_cailiaoDown = 0;
        ronghe_cailiaoUp = 0;

        yaoxing_prop1 = 0;
        yaoxing_prop2 = 0;
        yaoxing_prop3 = 0;
        yaoxing_prop4 = 0;
        yaoxing_hundun = 0;
    }
    void onChangeFireControl()
    {//火焰变化更新
        fireNum.text = ((int)wendu_Fire).ToString();
        //150-30
        firePoint.transform.rotation = Quaternion.Euler(0, 0, Mathf.Lerp(150, 30, wendu_Fire / 100));
    }
    void checkWendu()           //更新检查温度
    {
        if(curWendu >= curpotion.tempNeed1 && curWendu <= curpotion.tempNeed2)
        {
            if (!iswenduOK)
            {//新满足
                highLight_wendu.SetActive(true);
                iswenduOK = true;
                padding_Ronghe();
            }
        }
        else
        {
            if (iswenduOK)
            {//新不满足
                highLight_wendu.SetActive(false);
                iswenduOK = false;
                padding_Ronghe();
            }
        }
    }
    IEnumerator movingLines()
    {//循环检测
        while (true)
        {
            if (isclickingFire)
            {
                if (isplusFire)
                {
                    wendu_Fire += 1;
                    wendu_Fire = Mathf.Min(100, wendu_Fire);
                }
                else
                {
                    wendu_Fire -= 1;
                    wendu_Fire = Mathf.Max(0, wendu_Fire);
                }
                onChangeFireControl();
            }
            //重新计算火焰温度
            wendu_FireSpeed = (wendu_Fire - curWendu) / 200;    //最高一秒5度提升/10=0.5一刻度
            padding_Wendu();
            yield return new WaitForSeconds(0.1f);
            curWendu += speed1_wendu;
            checkWendu();
            if (Isadded)
            {
                curRonghe += speed2_ronghe;
                curRonghe = Mathf.Min(100, curRonghe);
                highLight_ronghe.SetActive(curRonghe >= 100);
                if (curRonghe <= 0)
                {
                    //失败
                    Debug.LogError("失败了");
                }
            }
            resetSpeedState();
            refreshTagBarText();
            updatecolor();
            if (islockline)
                break;
        }
    }
    //颜色变化更新函数 及 参数
    float gapcolor;
    void updatecolor()
    {
        if (waterFeiteng.color != curcolor)
        {
            gapcolor += 0.04f;
            waterFeiteng.color = new Color(Mathf.Lerp(lastColor.r, curcolor.r, gapcolor), Mathf.Lerp(lastColor.g, curcolor.g, gapcolor), Mathf.Lerp(lastColor.b, curcolor.b, gapcolor));
            if (gapcolor >= 1)
            {
                lastColor = curcolor;
                waterFeiteng.color = curcolor;
                gapcolor = 0;
            }
        }
    }

    public void Update()
    {
        if (IsMoveItem)
        {//鼠标移动的材料
            dropImg.rectTransform.anchoredPosition = (Vector2)Input.mousePosition - BoxManager.Instance.screenGap;
        }
    }
    /// <summary>
    /// 刷新进度条具体值，和温度显示
    /// </summary>
    void refreshTagBarText()
    {//刷新信息板数值
        txt_wendu.text = ((int)curWendu).ToString();
        prop_wendu.sizeDelta = new Vector2(Mathf.Max(0, Mathf.Min(100, curWendu)) * lineWidthConst / 100, 16);
        prop_ronghe.sizeDelta = new Vector2(curRonghe * lineWidthConst / 100, 16);
    }
    void refreshYaoMess()
    {
        prop_yaoxing.sizeDelta = new Vector2(curYaoxing * lineWidthConst / 100, 16);

        if (curpotion.propNeed5 > 0)
        {//显示混沌并更新

        }
        prop_1R.sizeDelta = new Vector2(yaoxing_prop1 > 0 ? yaoxing_prop1 : 0, 16);
        prop_1L.sizeDelta = new Vector2(yaoxing_prop1 < 0 ? -yaoxing_prop1 : 0, 16);
        prop_2R.sizeDelta = new Vector2(yaoxing_prop2 > 0 ? yaoxing_prop2 : 0, 16);
        prop_2L.sizeDelta = new Vector2(yaoxing_prop2 < 0 ? -yaoxing_prop2 : 0, 16);
        prop_3R.sizeDelta = new Vector2(yaoxing_prop3 > 0 ? yaoxing_prop3 : 0, 16);
        prop_3L.sizeDelta = new Vector2(yaoxing_prop3 < 0 ? -yaoxing_prop3 : 0, 16);
        prop_4R.sizeDelta = new Vector2(yaoxing_prop4 > 0 ? yaoxing_prop4 : 0, 16);
        prop_4L.sizeDelta = new Vector2(yaoxing_prop4 < 0 ? -yaoxing_prop4 : 0, 16);
        prop_tx1R.text = (yaoxing_prop1 > 0 ? yaoxing_prop1 : 0).ToString();
        prop_tx1L.text = (yaoxing_prop1 < 0 ? -yaoxing_prop1 : 0).ToString();
        prop_tx2R.text = (yaoxing_prop2 > 0 ? yaoxing_prop2 : 0).ToString();
        prop_tx2L.text = (yaoxing_prop2 < 0 ? -yaoxing_prop2 : 0).ToString();
        prop_tx3R.text = (yaoxing_prop3 > 0 ? yaoxing_prop3 : 0).ToString();
        prop_tx3L.text = (yaoxing_prop3 < 0 ? -yaoxing_prop3 : 0).ToString();
        prop_tx4R.text = (yaoxing_prop4 > 0 ? yaoxing_prop4 : 0).ToString();
        prop_tx4L.text = (yaoxing_prop4 < 0 ? -yaoxing_prop4 : 0).ToString();
        prop5.sizeDelta = new Vector2(yaoxing_hundun, 16);
        prop_tx5.text = yaoxing_hundun.ToString();
    }


    ui_itemNodeChoose curchooseNode;    //当前跟随的node
    void onClickBagList(ui_itemNodeChoose obj)
    {//点击背包物品取走或切换
        if (curchooseNode != null)
        {
            curchooseNode.refresh();
            IsMoveItem = false;
            dropImg.gameObject.SetActive(false);
            curchooseNode = null;
            return;
        }
        setDropshow(obj);
    }
    void setDropshow(ui_itemNodeChoose obj)
    {
        curchooseNode = obj;
        obj.letClickState(true);
        obj.letItemHide();
        obj.setFakeNumMinusOne();
        dropImg.sprite = GetSprite(A_AtlasNames.a_itemicon.ToString(), obj.getBagData().icon);
        dropImg.gameObject.SetActive(true);
        IsMoveItem = true;
    }

    void onClickPotAdded()
    {//加到锅里
        if (curchooseNode != null)
        {
            if(!Isadded)
                endpotBtn.gameObject.SetActive(true);
            Isadded = true;
            var fdata = curchooseNode.getBagData();
            t_PotionMater pdata = Config_t_PotionMater.getOne(fdata.id);
            int multi = ismainRank ? yaoxing_mainConst : 1;
            float dangerMulti = ismainRank ? yaoxing_mainLess : 1;
            //属性
            curRonghe -= pdata.stability * dangerMulti;   //降低融合
            ronghe_cailiaoDown += pdata.stabAffect * dangerMulti;     //隐性融合降低
            curWendu += pdata.tempPower * dangerMulti;    //温度短降
            wendu_shortItem += pdata.tempChangeGap * dangerMulti;
            //wendu_longItem += pdata.tempChangeAlways * dangerMulti;
            yaoxing_prop1 += pdata.prop1 * multi;   //药性增加
            yaoxing_prop2 += pdata.prop2 * multi;
            yaoxing_prop3 += pdata.prop3 * multi;
            yaoxing_prop4 += pdata.prop4 * multi;
            yaoxing_hundun += pdata.prophundun * multi;
            //计算添加变化
            if (ismainRank)
            {//主药数值不一样，危险度更低
                //记录图标状态
                if (fdata.id == curpotion.medMain1)
                {
                    med1ok = true;
                    zhuyao1.setGray(false);
                }
                else
                {
                    med2ok = true;
                    zhuyao2.setGray(false);
                }
                //测算是否完成
                if (med1ok && med2ok)
                    setPageFreeChoose();
            }
            else
            {//正常计算
                var item = scrollHadAdd.addItemDefault().GetComponent<ui_itemNodeSmall>();
                item.setData(fdata.id);
                addedItems.Add(item);
            }
            padding_Wendu();
            padding_Ronghe();
            padding_Yaoxing();
            StartCoroutine(wenduChangeTimer(pdata.tempChangeTime, pdata.tempChangeGap * dangerMulti)); //温度影响
            refreshTagBarText();            //更新显示
            refreshYaoMess();   //刷新药性
            if (fdata.num <= 1)
            {
                scrollBagItems.removeOne(curchooseNode.gameObject);
                curbagList.Remove(curchooseNode);
            }
            BagManager.Instance.deleteOneItem(fdata.id, 1);
            curchooseNode.refresh();
            if(ismainRank)
                curchooseNode.setShadow(true);
            IsMoveItem = false;
            dropImg.gameObject.SetActive(false);
            curchooseNode = null;
            waterPutIn.color = curcolor;
            AnimationTool.playAnimator2(waterPutIn.gameObject, "pot_waterIn", () => { waterPutIn.gameObject.SetActive(false); });
        }
        else
        {
            //加速搅拌
            stickchild.color = curcolor;
            if (!issticking)
            {
                if (Isadded)
                {
                    issticking = true;
                    padding_Ronghe();
                }
                AnimationTool.playAnimator2(stickAnim, "pot_stickMix", () =>
                {
                    stickAnim.SetActive(false);
                    issticking = false;
                    if (Isadded)
                        padding_Ronghe();
                });
            }
        }
    }
    bool issticking;    //是否在搅拌
    bool isplusFire;    //是否在加温度
    bool isclickingFire;    //是否开启温控
    void onclickFirePlus()
    {
        isplusFire = true;
        isclickingFire = true;
    }
    void onclickFireMinus()
    {
        isplusFire = false;
        isclickingFire = true;
    }
    void onleaveFire()
    {
        isclickingFire = false;
    }

    void closeaction()
    {
        if (addedItems.Count > 0 || (zhuyao1.getData() != null || zhuyao2.getData() != null))
            onclickSettleBtn(commonClose);
        else
            commonClose();
    }
    IEnumerator wenduChangeTimer(int time,float changenum)
    {//短温度影响
        yield return new WaitForSeconds(time);
        wendu_shortItem -= changenum;
        padding_Wendu();
        prop_sp1.setData(speed1_wendu);
    }
    void padding_Wendu()
    {
        speed1_wendu = wendu_FireSpeed + wendu_shortItem + wendu_longItem;
        if (speed1_wendu == 0) return;
        if (speed1_wendu > 0)
            speed1_wendu = Mathf.Max(wendu_fewSpeed, speed1_wendu);
        else
            speed1_wendu = Mathf.Min(-wendu_fewSpeed, speed1_wendu);
    }
    void padding_Ronghe()
    {
        if (iswenduOK)
        {
            if(issticking)
                speed2_ronghe = 0.08f + ronghe_cailiaoUp + ronghe_stickAdd;
            else
                speed2_ronghe = 0.08f + ronghe_cailiaoUp;
        }
        else
        {
            if (issticking)
                speed2_ronghe = -0.05f + ronghe_cailiaoDown - (ronghe_stickAdd / 2);
            else
                speed2_ronghe = -0.05f + ronghe_cailiaoDown;
        }
    }
    int curIndexColor;
    void padding_Yaoxing()
    {
        int a = Mathf.Abs(curpotion.propNeed1) + Mathf.Abs(curpotion.propNeed2) + Mathf.Abs(curpotion.propNeed3) + Mathf.Abs(curpotion.propNeed4) + curpotion.propNeed5;    //所有需要值
        int b = Mathf.Abs(curpotion.propNeed1 - yaoxing_prop1) + Mathf.Abs(curpotion.propNeed2 - yaoxing_prop2) + Mathf.Abs(curpotion.propNeed3 - yaoxing_prop3) + Mathf.Abs(curpotion.propNeed4 - yaoxing_prop4) + curpotion.propNeed5 - yaoxing_hundun;   //所有当前差值
        int c = b < a ? b : b - a;
        if (c > a)
            curYaoxing = 0;
        else
            curYaoxing = (a-c) * 100 / a ;
        highLight_yaoxing.SetActive(curYaoxing >= curpotion.drugNeed);

        //更新颜色
        int cc=0, index=0;
        List<int> ls = new List<int>() { yaoxing_prop1, yaoxing_prop2, yaoxing_prop3, yaoxing_prop4, yaoxing_hundun };  //01234
        for(int i = 0; i < ls.Count; i++)
        {
            if (Mathf.Abs(ls[i]) > cc)
            {
                cc = Mathf.Abs(ls[i]);
                index = i;
            }
        }
        if (ls[index] > 0)
            cc = (index + 1) * 2;
        else
            cc = (index+1) * 2 - 1;
        if (curIndexColor != cc)
        {
            lastColor = curcolor;
            curcolor = chanceIndexColor(cc);
        }

    }
    Color chanceIndexColor(int index)
    {
        switch (index)
        {
            case 1:return ConfigConst.color_Yellow;
            case 2:return ConfigConst.color_GrayWhite;
            case 3:return ConfigConst.color_Purple;
            case 4:return ConfigConst.color_Green;
            case 5:return ConfigConst.color_GrayWhite;
            case 6:return ConfigConst.color_Blue;
            case 7:return ConfigConst.color_Blue;
            case 8:return ConfigConst.color_Red;
            default:return waterNormal;
        }
    }
    //结束按钮
    void onclickSettleBtn(Action nextaction=null)
    {
        //确定结束则关闭更新
        int finalLevel = 0; //0失败1成功2全满
        if(curYaoxing>=curpotion.drugNeed && curRonghe >= 100)
        {
            finalLevel = 1;
            if (curYaoxing >= 95)
                finalLevel = 2;
        }
        if (finalLevel == 0)
        {
            PanelManager.Instance.showTips2(TranslateConfig.getTranslate(ConfigConst.tip_potActivingShutFail), "当前的药剂还没有完成，消耗的材料无法返还。", () =>
            {//结束事件（领取一个失败药剂
                islockline = true;
                yanwuAnim.color = ConfigConst.color_GrayBlack;
                AnimationTool.playAnimator2(yanwuAnim.gameObject, "pot_yanwu", () =>
                {
                    PanelManager.Instance.showTips4(new List<int>() { ConfigConst.pot_fail }, TranslateConfig.getTranslate(ConfigConst.txt_potCreateFail), () =>
                    {
                        BagManager.Instance.getItemBag(ConfigConst.pot_fail, 1);  //失败药剂id
                    });
                    if (nextaction != null)
                        nextaction.Invoke();
                    else
                        setPageChooseBook();
                });
            });
        }
        else
        {
            islockline = true;
            string title = ConfigConst.txt_potCreateSuccess;
            List<int> finalGift = new List<int>();
            finalGift.Add(curpotion.id);
            if (finalLevel == 2)
            {
                finalGift.Add(curpotion.id);
                title = ConfigConst.txt_potCreateSuperSuccess;
            }
            yanwuAnim.color = curcolor;
            AnimationTool.playAnimator2(yanwuAnim.gameObject, "pot_yanwu", () =>
            {
                //弹窗一个成功药剂或大成功
                PanelManager.Instance.showTips4(finalGift, TranslateConfig.getTranslate(title), () =>
                {
                    BagManager.Instance.getItemBag(curpotion.id, finalLevel == 1 ? 1 : 2);
                    if (nextaction != null)
                        nextaction.Invoke();
                    else
                        setPageChooseBook();
                });
            });
        }
    }
}
