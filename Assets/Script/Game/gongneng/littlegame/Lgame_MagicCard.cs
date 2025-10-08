using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Lgame_MagicCard : MonoBehaviour
{
    public Lgame_MagicCardNode[] cardnodes;
    public Transform[] points;

    Dictionary<int, Dictionary<int, Transform>> cardPosDic;

    public void initDic()
    {
        cardPosDic = new Dictionary<int, Dictionary<int, Transform>>();
    }

    public void startGame(int id)
    {
        //全部初始化
        resetAll();
        //流程
        //展示卡背，翻转卡面
        showallAndWait();
        //显示玩法，等待10s
        //翻面，

        //打乱动画
    }

    void resetAll()
    {
        int row = 1;
        int col = 1;
        //重置随机卡面，卡背朝上，重置位置
        resetQue();
        for (int i = 0; i < points.Length; i++)
        {
            if (!cardPosDic.ContainsKey(row))
                cardPosDic[row] = new Dictionary<int, Transform>();
            cardPosDic[row][col] = points[i];
            cardnodes[i].resetData(randOneContext(), row, col, onclickCard);
            cardnodes[i].transform.position = Vector3.zero;
            cardnodes[i].setShowAnim(points[i].position, 0.4f, null);
            col++;
            if (col > 5)
            {
                col = 1;
                row++;
            }
        }
    }
    void showallAndWait()
    {
        RunSingel.Instance.laterDo(1, () =>
        {
            foreach (var i in cardnodes)
            {
                i.turnFront();
            }
            RunSingel.Instance.laterDo(1, () =>     //调整等待时间
            {
                foreach (var i in cardnodes)
                {
                    i.turnBack();
                }
                RunSingel.Instance.laterDo(1, randAllCard);
            });
        });
    }
    //旋转牌面
    void randAllCard()
    {
        int r, c;
        foreach (var i in cardnodes)
        {
            r = i.startPosY;
            c = 6 - i.startPosX;
            i.RollAll(cardPosDic[r][c].position, 1);
        }
    }
    Lgame_MagicCardNode lastCard;

    //单张牌点击事件
    void onclickCard(Lgame_MagicCardNode carda)
    {
        if (carda.savecontx == "GEM")
        {
            //gem得分
            return;
        }
        if (lastCard == null)
        {
            //点击效果触发+++
            lastCard = carda;
            return;
        }
        if (lastCard.savecontx == carda.savecontx)
        {
            //正确
            lastCard.playChooseSuccess();
            carda.playChooseSuccess();
        }
        else
        {
            //错误特效
            lastCard.playChooseFail();
            carda.playChooseFail();
        }
        lastCard = null;
    }


    List<string> contexList;
    //重置队列
    void resetQue()
    {
        contexList = new List<string>();
        foreach (var i in cardSpace)
            contexList.Add(i);
    }
    string randOneContext()
    {
        if (contexList!=null && contexList.Count == 0) return "GEM";
        var index = Random.Range(0, contexList.Count);
        string result = contexList[index];
        contexList.RemoveAt(index);
        return result;
    }
    string[] cardSpace = { "alpha", "Π", "Ω", "aaa", "bbb", "ccc", "ddd", "eee", "fff", "ggg", "hhh", "iii",
    "alpha", "Π", "Ω", "aaa", "bbb", "ccc", "ddd", "eee", "fff", "ggg", "hhh", "iii"};
}
