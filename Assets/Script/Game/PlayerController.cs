using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;
using UnityEngine.Rendering.Universal;
using System.Xml.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine.PlayerLoop;

public class PlayerController : MonoBehaviour
{
    public GameObject body;
    public Light2D lightself;
    public GameObject[] tipPos; //检测点 0123 下左右上
    public GameObject lightSquare;
    public Transform colliderPos;   //碰撞pos

    public StickAttack stickAct;
    public SpriteRenderer getSthItemIcon;

    private MagicAttack attackAct;
    private Animator anim;


    bool specialAttackLock = true; //特殊任务开放区域攻击
    public void setSpecialQusetAttackLock(bool s) {
        specialAttackLock = s; 
        checkCurItemTool(curBagBottomNum);
    }
    Rigidbody2D rigid;

    bool iscontrol;
    float speed = 10;//3.5f;
    statewalk curstate;
    enum directEnum
    {
        down=0,
        left=1,
        right=2,
        up=3,
    }
    int curdirect;      //面朝下左右上1234        播动画用，动画设成1234了
    int eulerDirect { get
        {
            if (curdirect == 2) return 3;
            if (curdirect == 3) return 2;
            return curdirect;
        } }
    string curanim="";
    bool isgod;
    bool isforcemove;   //强制位移
    Vector2 forcedirect;    //位移方向

    BagData curbag;     //当前背包
    Vector2 useSquareEx;        //人物操作正对格
    bool isuseSquare;   //是否显示辅助框

    int curBagBottomNum;

    enum statewalk
    {
        idle,
        walk,
        getsth, //获得
        busy,
        attack,
        stick,  //物理攻击
        moveMagic,
    }

    enum curtake
    {
        none,   //无状态，不可用任何
        magic,  //持有魔法，使用
        farm,   //安全区，强制无状态
    }

    public void initData()
    {
        attackAct = GetComponent<MagicAttack>();
        attackAct.initData(magicTakeShoot);
        stickAct.initData();
        curstate = statewalk.idle;
        isgod = false;
        isforcemove = false;
        isuseSquare = false;
        iscontrol = true;
        curdirect = 0;
        getSthItemIcon.gameObject.SetActive(false);
        lightself.gameObject.SetActive(false);
        anim = body.GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        lightSquare.SetActive(false);
        curBagBottomNum = 0;
        setSpecialQusetAttackLock(true);
        EventAction.Instance.TriggerAction<int>(eventType.onChangeBottomBar, curBagBottomNum);
    }
    private void Start()
    {
        EventAction.Instance.AddEventGather(eventType.mainUpdate, onUpdate);//buyong
        EventAction.Instance.AddEventGather(eventType.timetoMoring, tomoring);      //时间变化
        EventAction.Instance.AddEventGather(eventType.timetoNight, tonight);
        EventAction.Instance.AddEventGather(eventType.timetoLate, tolate);
        EventAction.Instance.AddEventGather<int>(eventType.onChangeBottomBar, checkCurItemTool);    //改变当前物品
        EventAction.Instance.AddEventGather<int, Vector3>(eventType.onHitPlayer_IV, behit);
        EventAction.Instance.AddEventGather(eventType.controlOpen, controlopen);
        EventAction.Instance.AddEventGather(eventType.controlClose, controlclose);
        EventAction.Instance.AddEventGather<int,int,bool>(eventType.all_GetSthAction_IIB, listenCollectAction);//播获得动画用的
        EventAction.Instance.AddEventGather(eventType.resetHeaderBottom,listenBagChanged);
        EventAction.Instance.AddEventGather(eventType.onPageOpen, listenPageOpenForSkill);
        EventAction.Instance.AddEventGather(eventType.onPageClose, controlopen);
    }
    void controlopen() { iscontrol = true; }
    void controlclose() { 
        iscontrol = false;
        curstate = statewalk.idle;
        curanim = curstate.ToString() + curdirect;
        anim.Play(curanim);
    }
    #region  人物光时间变化
    void tomoring()
    {
        lightself.gameObject.SetActive(false);
    }
    void tonight()
    {
        lightself.intensity = 0;
        lightself.pointLightOuterRadius = 5;
        gaplight = 0;
        gapn = 0;
        RunSingel.Instance.runTimer(runlightChanged(true));
        lightself.gameObject.SetActive(true);
    }
    void tolate()
    {
        gaplight = 0;
        gapn = 0;
        RunSingel.Instance.runTimer(runlightChanged(false));
        lightself.gameObject.SetActive(true);
    }
    float gaplight;
    float gaptime = 5;
    float gapn;
    IEnumerator runlightChanged(bool isnewshow)
    {
        gaplight += Time.deltaTime;
        yield return null;
        if (gaplight > gaptime)
            gaplight = gaptime;
        gapn = gaplight / gaptime;
        if (isnewshow)
            lightself.intensity = 0.75f * gapn;
        else
        {
            lightself.intensity = 0.75f - gapn * 0.15f;
            lightself.pointLightOuterRadius = 5 - gapn;
        }
        if (gapn != 1)
            StartCoroutine(runlightChanged(isnewshow));
    }
    #endregion
    int curcheckTag; //当前检查tag          检查标记    1土地 2普通可挖洞地面
    bool isbingo;
    private void onUpdate()
    {

    }
    private void FixedUpdate()
    {
        moveControl();
        forceMove();
        if (isuseSquare)
        {
            useSquareEx.x = Mathf.Round(tipPos[curdirect].transform.position.x);
            useSquareEx.y = Mathf.Round(tipPos[curdirect].transform.position.y);
            if (checkTakeSquare(curcheckTag))
            {
                lightSquare.transform.position = useSquareEx;
                lightSquare.SetActive(true);
                isbingo = true;
            }
            else
            {
                isbingo = false;
                lightSquare.SetActive(false);
            }
        }
    }
    //开启/关闭 辅助方框
    void takeSquareOpen(bool open)
    {
        isuseSquare = open;
        if (!open)
        {
            isbingo = false;
        }

        /*useSquareEx = tipPos[curDirect].transform.position;
        useSquareEx.x = Mathf.Round(useSquareEx.x);
        useSquareEx.y = Mathf.Round(useSquareEx.y);
        lightSquare.transform.position = useSquareEx;
        lightSquare.SetActive(open);*/
    }
    //检查交互是否符合tag
    bool checkTakeSquare(int tag)
    {
        if (tag == 0) return true;
        bool success = false;
        if (tag == 1)
        {
            success = MapManager.Instance.getCurMap().getTianSquare((int)useSquareEx.x, (int)useSquareEx.y);
        }
        else if (tag == 2) 
            success = MapManager.Instance.getCurMap().getGroundSquare((int)useSquareEx.x, (int)useSquareEx.y);
        else
        {
            //var settle = Physics2D.OverlapPoint(tipPos[curDirect].transform.position);
            //if (settle != null && (settle.tag == tag))
                success = true;
        }
        return success;
    }
    void behit(int num,Vector3 from)
    {
        if (isgod) return;
        isgod = true;
        forcedirect =  (transform.position- from).normalized;
        shutCurAction(true);
        curstate = statewalk.busy;
        iscontrol = false;
        curanim = "behit";
        if (from != Vector3.zero)
        {
            isforcemove = true;
            RunSingel.Instance.laterDo(ConfigConst.hittime, () => { isforcemove = false; });
        }
        playanim(() => { 
            iscontrol = true; curstate = statewalk.idle;
        }); //anim短 无敌长
        RunSingel.Instance.laterDo(ConfigConst.godtime, () => { isgod = false; });
        PlayerManager.Instance.addhp(-num);
    }
    //打断当前动作
    public void shutCurAction(bool ishit=false)
    {
        if (curstate == statewalk.attack)
        {
            if (!ishit)
            {
                iscontrol = true;
                curstate = statewalk.idle;
                PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_attackRelease));
            }
            attackAct.shutAtk();
            EventAction.Instance.TriggerAction(eventType.onAttackClose);
        }
        if(curstate == statewalk.stick)
        {
            stickAct.shutAction();
        }
    }

    //外接按键E
    public void useBagItem()
    {
        if (curbag == null) return;
        if (!iscontrol) return;
        if (curstate != statewalk.idle && curstate !=statewalk.walk) return;
        var dt = Config_t_Item.getOne(curbag.id);

        //判断施法
        if (dt.type1 == (int)ITEM_TYPE.魔法)
            useMagic(dt);
        if (dt.type1 == (int)ITEM_TYPE.工具)
            useTool(dt);
        if (dt.type1 == (int)ITEM_TYPE.种子)
            useSeed(dt);
        if (dt.type1 == (int)ITEM_TYPE.菌菇孢子)
            useMushSeed(dt);
        if (dt.type1 == (int)ITEM_TYPE.消耗品)
            useUsed(dt);
        if (dt.type1 == (int)ITEM_TYPE.杖)
            useCanes(dt);
        if (dt.type1 == (int)ITEM_TYPE.药剂)
            useAgentia(dt);
    }
    #region 使用物品操作      useitem
    void useTool(t_Item item)
    {//判定为工具
        t_Tool tool = Config_t_Tool.getOne(item.connect);
        if (!PlayerManager.Instance.checkHpEnough(tool.spendPhy))
        {//体力不足
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_error_hpNotEnough));
            return;
        }
        //操作不受限制但要检查是否生效
        if (!isbingo)
        {
            //进入特殊检查
            Vector2Int pos = new Vector2Int((int)Mathf.Round(tipPos[curdirect].transform.position.x), (int)Mathf.Round(tipPos[curdirect].transform.position.y));
            if (MapManager.Instance.getCurMap().checkSpecialCanUse(pos.x, pos.y, item))
            {
                PlayerManager.Instance.addhp(-tool.spendPhy);
                nromalBusyUse(tool.connectAnim);
                RunSingel.Instance.laterDo(tool.lateplay, () => {
                    MapManager.Instance.getCurMap().specialObjUseSth(pos.x, pos.y, item);
                });
                return;
            }
            else
            {//不满足条件也不bingo
                PanelManager.Instance.showTips3(TranslateConfig.getTranslate(tool.unuseTip));
                return;
            }
        }
        //先播放操作
        PlayerManager.Instance.addhp(-tool.spendPhy);
        nromalBusyUse(tool.connectAnim);
        if (tool.lateplay == 0)
            MapManager.Instance.getCurMap().takeNewEntityNode(item, (int)useSquareEx.x, (int)useSquareEx.y);
        else
            RunSingel.Instance.laterDo(tool.lateplay, () =>
            {
                MapManager.Instance.getCurMap().takeNewEntityNode(item, (int)useSquareEx.x, (int)useSquareEx.y);
            });
    }
    void useSeed(t_Item item)
    {
        t_Tool tool = Config_t_Tool.getOne(3);
        //检查
        if (!isbingo)//!checkTakeSquare(tool.checktag))
        {
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(tool.unuseTip));  //种子只能种在土地上
            return;
        }
        if (!MapManager.Instance.getCurMap().checkSeedHaven((int)useSquareEx.x, (int)useSquareEx.y, item.connect))
        {
            nromalBusyUse(tool.connectAnim);
            //播种动作+++
            RunSingel.Instance.laterDo(tool.lateplay, () => {
                BagManager.Instance.deleteOneItem(item.id);
                MapManager.Instance.getCurMap().takeNewEntityNode(item, (int)useSquareEx.x, (int)useSquareEx.y);
            });
        }
        else
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_seedRePlantError));  //重复播种
    }
    void useMushSeed(t_Item item)
    {
        Vector2Int pos = new Vector2Int((int)Mathf.Round(tipPos[curdirect].transform.position.x), (int)Mathf.Round(tipPos[curdirect].transform.position.y));
        t_Tool tool = Config_t_Tool.getOne(5);
        if (MapManager.Instance.getCurMap().checkSpecialCanUse(pos.x, pos.y, item)) 
        {//满足使用条件
            nromalBusyUse(tool.connectAnim);
            RunSingel.Instance.laterDo(tool.lateplay, () => {
                BagManager.Instance.deleteOneItem(item.id);
                MapManager.Instance.getCurMap().specialObjUseSth(pos.x, pos.y, item);
            });
        }
        else
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(tool.unuseTip));
    }
    void useUsed(t_Item item)
    {
        var pdata = PlayerManager.Instance.GetPlayerData();
        if (item.type2 == (int)ITEM_T2.食谱)
        {
            return;
        }
        if (item.type2 == (int)ITEM_T2.药剂配方)
        {
            if (!PlayerManager.Instance.learnedPeifang_med(item))
            {
                PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_peifang_med_learned));
                return;
            }
        }
        if (item.type2 == (int)ITEM_T2.除虫剂)
        {
            var udata = Config_t_Used.getOne(item.connect);
            if (!isbingo || !MapManager.Instance.getCurMap().checkSthCanUse((int)useSquareEx.x, (int)useSquareEx.y, item)) 
            {
                PanelManager.Instance.showTips3(TranslateConfig.getTranslate(udata.unuseTip));  //不能用杀虫剂
                return;
            }
            nromalBusyUse(udata.connectAnim);
            RunSingel.Instance.laterDo(udata.lateplay, () =>
            {
                BagManager.Instance.deleteOneItem(item.id);
                MapManager.Instance.getCurMap().takeNewEntityNode(item, (int)useSquareEx.x, (int)useSquareEx.y);
            });
        }
        if (item.type2 == (int)ITEM_T2.蘑菇干燥粉 || item.type2 == (int)ITEM_T2.蘑菇营养剂)
        {
            Vector2Int pos = new Vector2Int((int)Mathf.Round(tipPos[curdirect].transform.position.x), (int)Mathf.Round(tipPos[curdirect].transform.position.y));
            if (MapManager.Instance.getCurMap().checkSpecialCanUse(pos.x, pos.y, item))
            {//满足使用条件
                t_Used tool = Config_t_Used.getOne(item.connect);
                nromalBusyUse(tool.connectAnim);
                RunSingel.Instance.laterDo(tool.lateplay, () => {
                    BagManager.Instance.deleteOneItem(item.id);
                    MapManager.Instance.getCurMap().specialObjUseSth(pos.x, pos.y, item);
                });
            }
        }
    }
    void useCanes(t_Item item)
    {
        t_Weapon wpn = Config_t_Weapon.getOne(item.connect);
        curstate = statewalk.stick;
        curanim = wpn.actanim + curdirect;
        stickAct.transform.eulerAngles = new Vector3(0, 0, eulerDirect * -90);
        stickAct.doAttack(wpn);
        //+++更改动画中挥动的武器图片
        //stickAct.reshow();
        AnimationTool.playAnimator2(body, curanim, () =>
        {
            curstate = statewalk.idle;
        }, 0.8f + (wpn.stickSpeed - 1) * 0.2f);
    }
    string magicfrontAnim = "readyMagic"; //前置动画
    string magicloopAnim = "loopmagic";  //吟唱动画
    string magictakingAnim = "usemagic";//施法动画
    int mg_spendmana;
    void useMagic(t_Item item)
    {
        //判断能否使用魔法
        var magic = Config_t_Magic.getOne(item.id);
        var pdata = PlayerManager.Instance.GetPlayerData();
        //计算蓝耗
        mg_spendmana = Mathf.Max(1, magic.spendMana * (100 - pdata.p_manaSave) / 100);
        if (!PlayerManager.Instance.checkmp(mg_spendmana))
        {//mana限制
            PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_error_manaNotEnough));
            return;
        }
        if(specialAttackLock)
            if(item.type2==(int)ITEM_T2.法术 && MapManager.Instance.getCurMap().getmapData().stype != (int)MAP_TYPE.冒险)
            {//场地限制
                PanelManager.Instance.showTips3(TranslateConfig.getTranslate(ConfigConst.tip_error_cityCantMagicDanger));
                return;
            }
        curstate = statewalk.attack;
        curdirect = attackAct.getCurDirectMouse();
        curanim = magicfrontAnim;// + curdirect;
        //判断施法  施法-cd，*移动施法，无前摇
        if (pdata.p_magicSpeed >= 100 || magic.looptime<=0)
        {
            //无吟唱
            playanim(() =>
            {
                attackAct.magicStart(magic);
                //快速判断施法方向
                curdirect = attackAct.getCurDirectMouse();
                //施法动画
                magicTakeShoot();
            });
        }
        else
        {//有吟唱
            float castTime = magic.looptime * (100 - pdata.p_magicSpeed) / 100;
            playanim(() => {
                attackAct.magicStart(magic, castTime);//读条后施法
                curanim = magicloopAnim;// + curdirect;
                playanim();//播放吟唱
            });
        }
        EventAction.Instance.TriggerAction(eventType.onAttackOpen);
        //移动施法 开关
        if (pdata.p_durationUp < 100)
            iscontrol = false;
    }
    //吟唱结束开始施法的动作
    void magicTakeShoot()
    {
        PlayerManager.Instance.addmp(-mg_spendmana);
        curstate = statewalk.attack;
        curanim = magictakingAnim + attackAct.getCurDirectMouse();
        playanim(() =>
        {
            iscontrol = true;
            curstate = statewalk.idle;
            EventAction.Instance.TriggerAction(eventType.onAttackClose);
        });
    }
    void useAgentia(t_Item item)
    {//使用药剂
        var udata = Config_t_Used.getOne(item.connect);
        if (udata.useType == 1) //放置
        {
            if (!isbingo || !MapManager.Instance.getCurMap().checkSthCanUse((int)useSquareEx.x, (int)useSquareEx.y, item))
            {
                PanelManager.Instance.showTips3(TranslateConfig.getTranslate(udata.unuseTip));
                return;
            }
            curstate = statewalk.busy;
            curanim = udata.connectAnim + curdirect;
            iscontrol = false;
            playanim(() => {
                curstate = statewalk.idle;
                iscontrol = true;
            });
            RunSingel.Instance.laterDo(udata.lateplay, () =>
            {
                BagManager.Instance.deleteOneItem(item.id);
                MapManager.Instance.getCurMap().takeNewEntityNode(item, (int)useSquareEx.x, (int)useSquareEx.y);
            });
        }
        else if (udata.useType == 2)    //投掷
        {

        }
        else if (udata.useType == 3)    //服用
        {

        }
    }
    #endregion
    void nromalBusyUse(string animname)
    {
        curstate = statewalk.busy;
        curanim = animname + curdirect;
        iscontrol = false;
        playanim(() => {
            curstate = statewalk.idle;
            iscontrol = true;
        });
    }

    //touch操作
    public void useActionCheck()
    {
        if (curstate != statewalk.idle && curstate != statewalk.walk) return;
        //分辨操作
        useSquareEx = tipPos[curdirect].transform.position;
        useSquareEx.x = Mathf.Round(useSquareEx.x);
        useSquareEx.y = Mathf.Round(useSquareEx.y);
        //触摸地图
        MapManager.Instance.getCurMap().touchNode((int)useSquareEx.x, (int)useSquareEx.y);
    }


    public void moveKeyboard()
    {

    }
    void moveControl()
    {
        if (!iscontrol) return;
        if (curstate==statewalk.idle || curstate==statewalk.walk)
        {
            float axisx = Input.GetAxis("Horizontal");
            float axisy = Input.GetAxis("Vertical");
            if (axisx != 0 || axisy != 0)
            {
                curstate = statewalk.walk;
                transform.Translate(new Vector2(axisx * Time.fixedDeltaTime * speed, axisy * Time.fixedDeltaTime * speed));
                //方向和动画
                if (axisx == 0)
                {//上或下
                    if (axisy > 0) curdirect = 3;
                    else curdirect = 0;
                }
                else
                {
                    if (axisx > 0) curdirect = 2;
                    else curdirect = 1;
                }
                playdirectanim();
            }
            else
            {
                curstate = statewalk.idle;
                playdirectanim();
            }
        }
    }
    void forceMove()
    {
        if (isforcemove)
        {
            transform.Translate(new Vector2(forcedirect.x * Time.fixedDeltaTime * ConfigConst.hitrefer, forcedirect.y * Time.fixedDeltaTime * ConfigConst.hitrefer));
        }
    }
    //监听获得事件
    void listenCollectAction(int getid,int num,bool islong)
    {
        if (islong)
        {
            curstate = statewalk.getsth;
            getSthItemIcon.sprite = UIResourceManager.Instance.GetSpriteAtlas(A_AtlasNames.a_itemicon.ToString(), Config_t_Item.getOne(getid).iconname);
            curanim = statewalk.getsth.ToString();
            playanim(() => {
                curstate = statewalk.idle;
            });
        }
    }
    //播放方向动画
    void playdirectanim()
    {
        var name = curstate.ToString() + curdirect;
        if (!curanim.Equals(name))
        {
            curanim = name;
            anim.Play(curanim);
        }
    }
    //监听切换当前道具
    void checkCurItemTool(int num)
    {
        curBagBottomNum = num;
        BagData b = BagManager.Instance.getCurBagPos(0, num);
        curbag = b;
        takeSquareOpen(false);
        attackAct.shutMagicWillSkill();
        if (b!=null)
        {
            t_Item item = Config_t_Item.getOne(b.id);
            if (item.type1 == (int)ITEM_TYPE.工具)
            {
                curcheckTag = Config_t_Tool.getOne(item.connect).checktarget;
                if (curcheckTag != 0)
                    takeSquareOpen(true);
            }
            if (item.type1 == (int)ITEM_TYPE.种子)
            {
                curcheckTag = 1;    //是土地
                takeSquareOpen(true);
            }
            if (item.type1 == (int)ITEM_TYPE.消耗品 || item.type1 == (int)ITEM_TYPE.药剂) 
            {
                curcheckTag = Config_t_Used.getOne(item.connect).checktarget;
                if(curcheckTag != 0)
                    takeSquareOpen(true);
            }
            if (item.type1 == (int)ITEM_TYPE.魔法)
            {
                if (MapManager.Instance.getCurMap().getmapData().stype == (int)MAP_TYPE.冒险 || !specialAttackLock)
                {
                    attackAct.showMagicWillSkill(Config_t_Magic.getOne(item.id));
                }
            }
        }
    }
    void listenBagChanged()
    {
        checkCurItemTool(curBagBottomNum);
    }
    void listenPageOpenForSkill()
    {
        attackAct.shutMagicWillSkill();
        iscontrol = false;
    }

    void playanim(Action callback=null)
    {
        AnimationTool.playAnimator2(body, curanim, callback);
    }
    private void OnDestroy()
    {
        EventAction.Instance.RemoveAction(eventType.mainUpdate, onUpdate);
        EventAction.Instance.RemoveAction(eventType.timetoMoring, tomoring);
        EventAction.Instance.RemoveAction(eventType.timetoNight, tonight);
        EventAction.Instance.RemoveAction(eventType.timetoLate, tolate);
        EventAction.Instance.RemoveAction<int>(eventType.onChangeBottomBar, checkCurItemTool);
        EventAction.Instance.RemoveAction<int, Vector3>(eventType.onHitPlayer_IV, behit);
    }
}
