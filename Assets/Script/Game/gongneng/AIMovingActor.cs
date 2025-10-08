using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIMovingActor : MonoBehaviour
{
    public bool movingLock;
    Vector3 bornPos;
    Vector3 targetPos = Vector3.zero;

    aistate curstate;
    
    private void Start()
    {
        curstate = aistate.round;
        //_data = GetComponent<EnemyBase>().getData();
        bornPos = transform.position;
        inittest();
    }
    enum aistate
    {
        none,       //呆在原地
        round,      //转悠
        jingjie,    //发现敌人 警戒
        found,      //追踪敌人
        attack,     //追踪到的攻击
    }

    // Update is called once per frame
    void Update()
    {
        checkIngPlayer();
        /*
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            //返回原点（测试
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            //寻路到测试点
            targetPos = transform.position + new Vector3(0, -5, 0);
            testFundPos();
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            fundAction(transform.position, PlayerManager.Instance.getPlayerEntity().transform.position);
        }*/
    }
    private void FixedUpdate()
    {
        moving();
    }

    void moving()
    {
        if (targetPos != Vector3.zero)
        {
            normalMoveTo();
            //findMoveTo();
        }
    }

    //基础移动指令
    void normalMoveTo()
    {
        transform.Translate((targetPos - transform.position).normalized * Time.deltaTime);
        if (Vector3.Distance(targetPos, transform.position) < 1f)
        {
            targetPos = Vector3.zero;
            curstate = aistate.attack;
            RunSingel.Instance.laterDo(1.5f, () =>
            {
                curstate = aistate.round;
            });
        }
    }
    Vector2 nowTarget;
    void findMoveTo()
    {
        if (roadpos.Count > 0)
        {
            targetPos = roadpos.Peek();
            if(Vector3.Distance(targetPos, transform.position) < 0.8f)
            {
                targetPos = Vector3.zero;
                roadpos.Pop();
                if (roadpos.Count <= 0)
                {
                    curstate = aistate.attack;
                    RunSingel.Instance.laterDo(1.5f, () =>
                    {
                        curstate = aistate.round;
                    });
                }
            }
            else
            {
                transform.Translate((targetPos - transform.position).normalized * Time.deltaTime);
            }
        }
    }

    void roundMove()
    {

    }

    //监测警戒（含正反面向
    void checkIngPlayer()
    {
        if (curstate == aistate.round || curstate == aistate.found)
        {
            if (Vector3.Distance(PlayerManager.Instance.getPlayerEntity().transform.position, transform.position) <= 8)
            {
                targetPos = PlayerManager.Instance.getPlayerEntity().transform.position;
                curstate = aistate.found;

                if (roadpos.Count <= 0)
                    fundAction(transform.position, targetPos);
            }
            else
            {
                targetPos = Vector3.zero;
                targetPos = bornPos;
                curstate = aistate.round;
            }
        }

    }

    //1巡逻
    //2碰撞周边绕行
    //3正背面警戒
    //4特性追随且攻击
    Stack<Vector3> roadpos = new Stack<Vector3>();
    float gap = 0.2f;       //打点间隔
    void inittest()
    {
        for(int i = -20; i < 20; i++)
        {
            mapmess[i] = new Dictionary<int, bool>();
            for (int k = -15; k < 15; k++)
                mapmess[i][k] = true;
        }
        /*mapmess[2][3] = false;
        mapmess[3][3] = false;
        mapmess[4][3] = false;
        mapmess[5][3] = false;
        mapmess[6][3] = false;
        mapmess[7][3] = false;*/
    }
    IEnumerator gapCheck()
    {
        yield return new WaitForSeconds(0.5f);
        if (curstate == aistate.found)
        {
            testFundPos();
        }
    }
    void testFundPos()
    {
        int num = (int)(Vector2.Distance(transform.position, targetPos)/gap);
        Vector2 addpos = (targetPos - transform.position) / num;
        Vector2 pos = transform.position;

        //射线显示
        for(int i = 0; i < num; i++)
        {
            pos += addpos;
            Collider2D[] hits = Physics2D.OverlapCircleAll(pos, 0.1f);
            if (hits != null && hits.Length != 0)
            {
                bool isbreak = false;
                foreach(var k in hits)
                {
                    if (k.tag == ConfigConst.wallTag)
                    {
                        isbreak = true;
                        break;
                    }
                }
                if (isbreak) break;
            }
        }

    }
    //监测点校准值
    Vector2 calcuConst = new Vector2(-0.5f, -0.5f);

    //记录可行地图位置
    Dictionary<int, Dictionary<int, bool>> mapmess = new Dictionary<int, Dictionary<int, bool>>();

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

    public void fundAction(Vector2 pos,Vector2 target)
    {
        roadpos.Clear();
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

        while (willCheckList.Count > 0)
        {
            var node = willCheckList[0];
            if (node.posx==target.x && node.posy==target.y)      //计算终点
                break;
            willCheckList.RemoveAt(0);

            checkDirectPoint(node, target, 1);
            checkDirectPoint(node, target, 2);
            checkDirectPoint(node, target, 3);
            checkDirectPoint(node, target, 4);
            willCheckList.Sort(compare);
        }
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
    void checkDirectPoint(square anode,Vector2 target,int direct)
    {
        square dicnode = new square();
        dicnode.cost = anode.cost + 1;
        switch (direct)
        {
            case 1:
                dicnode.posx = anode.posx;
                dicnode.posy = anode.posy+1;
                break;
            case 2:
                dicnode.posx = anode.posx;
                dicnode.posy = anode.posy-1;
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
    public int compare(square a,square b)
    {
        if (a.sumCost > b.sumCost)
            return 1;
        else if (a.sumCost == b.sumCost)
            return 0;
        else
            return -1;
    }
    //检查是否在大地图可行 true可以走
    bool checkAlive(int x,int y)
    {
        bool alive = false;
        if (mapmess.ContainsKey(x))
        {
            if (mapmess[x].ContainsKey(y))
            {
                if (mapmess[x][y])
                    alive = true;
            }
        }
        return alive;
    }
    //检查寻路是否已查过，且大地图可走   true可用
    bool checkAliveAndNohave(int x, int y)
    {
        bool nohave = true;
        if (!checkAlive(x, y)) return false;
        if (allSquare.ContainsKey(x))
        {
            if(allSquare[x].ContainsKey(y))
                nohave = false;
        }
        return nohave;
    }
    //四舍五入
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
}
