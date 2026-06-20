using HOKProtocol;
using PENet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 客户端网络链接绘画
/// </summary>
public class ClientSeesion : KCPSession<HOKMsg>
{
    protected override void OnConnected()
    {
        GameRoot.Instance.AddTips("链接服务器成功");
    }

    protected override void OnDisConnected()
    {
        GameRoot.Instance.AddTips("断开服务器链接");

    }

    protected override void OnReciveMsg(HOKMsg msg)
    {
        NetSvc.Instance.AddMsgQue(msg);
    }

    protected override void OnUpdate(DateTime now)
    {
    }
}
