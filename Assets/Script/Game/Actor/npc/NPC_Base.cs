using customEvent;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.Timeline;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class NPC_Base : MonoBehaviour
{
    protected int faceTo;
    enum facedirect
    {
        down,
        left,
        right,
        up,
    }
    enum actState
    {
        活动,
        待机,
        休眠,
        暂时待机,
        暂时休眠,
    }
    public GameObject body;
    public void setactive()
    {
        if (curActState == actState.暂时休眠)
            gameObject.SetActive(true);
        if (curActState == actState.暂时待机)
            actorActive = true;
    }
    public void setStopCur()
    {//暂时停止 待机
        if(!curComplete)
            curActState = actState.暂时待机;
        actorActive = false;
        playBodyAnim("idle");
    }
    public void setStopHide()
    {//暂停隐藏
        curActState = actState.暂时休眠;
        actorActive = false;
        gameObject.SetActive(false);
    }
    actState curActState;
    bool actorActive;
    public bool curComplete;   //当前是否完成

    public bool getActiving() { return actorActive; }
    public float movespeed = 2f;
    int calcuspeed = 2;    //计算速度系数（游戏内    0.5f一个点

    protected t_Npc _data;
    string curanim;

    public void initData(int id)
    {
        actorActive = true;
        curComplete = false;
        curActState = actState.休眠;
        faceTo = -1;
        curanim = "";
        _data = Config_t_Npc.getOne(id);
        //分析时间 选择进行的任务
        //任务阶段目标点，
        initNpcData();
        EventAction.Instance.AddEventGather<int, int>(eventType.timeChanged_II, timechanged);
    }
    protected virtual void initNpcData() { }
    protected virtual void timechanged(int hour, int half) { }  //地图外的时间变化引发的数据变化（可能

    #region  执行指令
    public void resetState()
    {//创建时重置状态
        actorActive = false;
        curActState = actState.休眠;
        targetPos = Vector3.zero;
        gameObject.SetActive(true);
    }
    public void talkWithPlayer()
    {
        //面向player
        var pos = PlayerManager.Instance.getPlayerEntity().transform.position;
        //判断方向
        var direct = pos - transform.position;
        int face = 0;
        if (Mathf.Abs(direct.x) > Mathf.Abs(direct.y))
        {
            if (direct.x > 0) face = (int)facedirect.right;
            else face = (int)facedirect.left;
        }
        else
        {
            if (direct.y > 0) face = (int)facedirect.up;
            else face = (int)facedirect.down;
        }
        playBodyAnim("idle", face);
    }
    t_NpcLife curStateAction;   //当前执行中的指令
    public t_NpcLife getcurStateAction() { return curStateAction; } //获取

    public void halfAction(t_NpcLife act,float timenow,int clock, int second)
    {//切换地图调用
        //先判断赋值
        if (curStateAction == null || (curStateAction != null && curStateAction.id != act.id))
        {
            curStateAction = act;
            curComplete = false;
        }
        actorActive = false;
        //判断是否地图内
        if (act.actType == 0)
        {
            curComplete = true;
            if (act.houseID > 0)
            {
                houseSleep();
            }
            else
                doneAction(act);
        }
        else if (act.actType == 1 || act.actType == 2)
        {//移动指令
            fundAction(ConfigConst.getPosVec(act.startPos), ConfigConst.getPosVec(act.endPos));  //得到roadpos
            if (roadpos.Count > 0)
            {
                float t = timenow - act.actTime;
                int extra = 0;
                if (t == 0)
                    extra = second - (clock > 0 ? 15 : 0);
                int timegap = (int)(t * 30) + extra;    //计算获得差值时间
                int sum = timegap * calcuspeed;
                for (int i = 0; i < sum; i++)
                {
                    roadpos.Pop();
                    if (roadpos.Count <= 0) break;
                }
                if (roadpos.Count > 0)
                {
                    transform.position = roadpos.Peek();
                    targetPos = Vector3.zero;
                    actorActive = true;
                    curActState = actState.活动;
                }
                else
                    doneAction(act);
         
            }
        }
    }
    //执行指令(当前时间
    public void doAction(t_NpcLife act)
    {
        curStateAction = act;
        actorActive = false;
        transform.position = ConfigConst.getPosVec(act.startPos);
        if(act.actType==1 || act.actType == 2)
        {//移动指令
            curComplete = false;
            fundAction(transform.position, ConfigConst.getPosVec(act.endPos));
            actorActive = true;
        }
        else if (act.actType == 0)//停留
        {
            doneAction(act);
        }

    }
    //时间久了，直接跳到完成
    public void doneAction(t_NpcLife act)
    {
        if (act == null) return;
        actorActive = false;
        curComplete = true;
        if (act.houseID > 0)
        {
            houseSleep();
        }
        else
        {
            transform.position = ConfigConst.getPosVec(act.endPos);
            if(act.actType==0 || act.actType == 1)
            {
                //停留
                faceTo = (int)facedirect.down;
                curanim = "idle";
                faceChanged();
            }
        }
    }
    public void setHouse(t_NpcLife act)
    {
        curStateAction = act;
        curComplete = true;
        actorActive = false;
        faceTo = (int)facedirect.down;
        curanim = "idle";
        playBodyAnim(curanim);
        transform.position = new Vector3(act.housex,act.housey);
    }
    public void houseSleep()
    {
        curActState = actState.休眠;
        roadpos.Clear();
        actorActive = false;
        gameObject.SetActive(false);
    }
    #endregion

    private void FixedUpdate()
    {
        moving();
    }

    void moving()
    {
        if (!actorActive) return;
        if (roadpos.Count > 0)
        {
            findMoveTo();
        }
    }
    void findMoveTo()
    {
        if (targetPos == Vector3.zero)
        {
            targetPos = roadpos.Peek();
            curanim = "walk";
            checkDirect(true);
        }
        if (Vector3.Distance(targetPos, transform.position) < 0.1f)
        {
            roadpos.Pop();
            if (roadpos.Count <= 0)
            {
                targetPos = Vector3.zero;
                doneAction(curStateAction);
            }
            else
            {
                targetPos = roadpos.Peek();
                //校正方向
                checkDirect();
            }
        }
        else
        {
            transform.Translate((targetPos - transform.position).normalized * Time.fixedDeltaTime * movespeed);
        }
    }
    //面朝向改变（改写，加动画
    protected virtual void faceChanged() 
    {
        playBodyAnim(curanim);
    }
    //检查目标方向并改变面朝方向，并处罚changed
    void checkDirect(bool ischangedanim=false)
    {
        var dir = (targetPos - transform.position).normalized;
        int findir;
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {//左右
            findir=dir.x>0? (int)facedirect.right : (int)facedirect.left;
        }
        else
        {//上下
            findir = dir.y > 0 ? (int)facedirect.up : (int)facedirect.down;
        }
        //得到最终方向
        if (faceTo != findir || ischangedanim)
        {
            faceTo = findir;
            faceChanged();
        }
    }

    Vector3 targetPos;      //目标点
    Vector2 targetp = new Vector2(12, 12);
    //监测点校准值
    Vector2 calcuConst = new Vector2(-0.5f, -0.5f);
    Stack<Vector3> roadpos = new Stack<Vector3>();      //最终路径
    //记录可行地图位置
    //protected Dictionary<int, Dictionary<int, bool>> mapmess = new Dictionary<int, Dictionary<int, bool>>();

    public struct square
    {
        public int fromx;        //来向
        public int fromy;        //来向
        public int cost;        //当前代价
        public int wantCost;        //预估代价
        public int sumCost;     //总代价

        public int posx;
        public int posy;
    }
    //寻路已遍历位置
    Dictionary<int, Dictionary<int, square>> allSquare = new Dictionary<int, Dictionary<int, square>>();
    List<square> willCheckList = new List<square>();
    MapSupport curSupportSave;  //临时存的当前地图索引
    
    //从A寻路到B
    public void fundAction(Vector2 pos, Vector2 target)
    {
        roadpos.Clear();
        curSupportSave = MapManager.Instance.getCurMap().support;
        if (curSupportSave == null)
        {
            Debug.LogError("地图索引错误！");
            return;
        }
        target = new Vector2(getnearestInt(target.x), getnearestInt(target.y));
        pos = new Vector2(getnearestInt(pos.x), getnearestInt(pos.y));
        allSquare.Clear();
        willCheckList.Clear();
        square dicnode = new square();
        dicnode.posx = (int)pos.x;
        dicnode.posy = (int)pos.y;
        dicnode.wantCost = (int)(Mathf.Abs(dicnode.posx - target.x) + Mathf.Abs(dicnode.posy - target.y));
        dicnode.sumCost = dicnode.cost + dicnode.wantCost;
        willCheckList.Add(dicnode);
        addAllSquare(dicnode);
        //check取路线记录
        while (willCheckList.Count > 0)
        {
            var node = willCheckList[0];
            if (node.posx == target.x && node.posy == target.y)      //计算终点
            {
                break;
            }
            willCheckList.RemoveAt(0);

            checkDirectPoint(node, target, 1);
            checkDirectPoint(node, target, 2);
            checkDirectPoint(node, target, 3);
            checkDirectPoint(node, target, 4);
            willCheckList.Sort(compare);
        }
        if (willCheckList.Count <= 0)
        {
            Debug.LogError("空值行为报错:" + _data.sname);
            return;
        }
        //填充roadpos
        square node2 = willCheckList[0];
        while (true)
        {
            if (node2.posx == pos.x && node2.posy == pos.y)
                break;
            roadpos.Push(new Vector3(node2.posx, node2.posy));
            node2 = allSquare[node2.fromx][node2.fromy];
        }
        //结束  得到一个roadpos栈
    }

    //检测四个方向
    void checkDirectPoint(square anode, Vector2 target, int direct)
    {
        square dicnode = new square();
        dicnode.cost = anode.cost + 1;
        switch (direct)
        {
            case 1:
                dicnode.posx = anode.posx;
                dicnode.posy = anode.posy + 1;
                break;
            case 2:
                dicnode.posx = anode.posx;
                dicnode.posy = anode.posy - 1;
                break;
            case 3:
                dicnode.posx = anode.posx - 1;
                dicnode.posy = anode.posy;
                break;
            case 4:
                dicnode.posx = anode.posx + 1;
                dicnode.posy = anode.posy;
                break;
        }
        if (!checkAliveAndNohave(dicnode.posx, dicnode.posy)) return;
        //Debug.Log(dicnode.posx + "   " + dicnode.posy);
        dicnode.wantCost = (int)(Mathf.Abs(dicnode.posx - target.x) + Mathf.Abs(dicnode.posy - target.y));
        dicnode.sumCost = dicnode.cost + dicnode.wantCost;
        dicnode.fromx = anode.posx;
        dicnode.fromy = anode.posy;
        willCheckList.Add(dicnode);
        addAllSquare(dicnode);
    }
    //square的排序对比方法
    public int compare(square a, square b)
    {
        if (a.sumCost > b.sumCost)
            return 1;
        else if (a.sumCost == b.sumCost)
            return 0;
        else
            return -1;
    }
    //检查寻路是否已查过，且大地图可走   true可用
    bool checkAliveAndNohave(int x, int y)
    {
        bool nohave = true;
        if (!curSupportSave.getAIPos(x, y)) return false;
        if (allSquare.ContainsKey(x))
        {
            if (allSquare[x].ContainsKey(y))
                nohave = false;
        }
        return nohave;
    }
    //带负数的四舍五入
    int getnearestInt(float num)
    {
        if (Mathf.Abs(num - (int)num) >= 0.5f)
            return num >= 0 ? (int)num + 1 : (int)num - 1;
        else
            return (int)num;
    }
    //添加到走过的路径
    void addAllSquare(square node)
    {
        if (!allSquare.ContainsKey(node.posx))
            allSquare[node.posx] = new Dictionary<int, square>();
        allSquare[node.posx].Add(node.posy, node);
    }

    protected void playBodyAnim(string actcontext)
    {
        AnimationTool.playAnimator2(body, "npcid" + _data.id + actcontext + faceTo);
    }
    protected void playBodyAnim(string actcontext,int face)
    {
        AnimationTool.playAnimator2(body, "npcid" + _data.id + actcontext + face);
    }
}