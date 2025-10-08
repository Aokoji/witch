using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using customEvent;

public class MovieController
{
    Transform parentMovieNode;

    public MovieController()
    {
        parentMovieNode = PanelManager.Instance.maincanvas.transform.Find("Movie");

    }

    public void checkMovie()
    {
        //触发检查节点
    }
}
