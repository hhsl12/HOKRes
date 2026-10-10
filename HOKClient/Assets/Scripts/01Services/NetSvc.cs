

using HOKProtocol;
using PENet;
using PEUtils;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
/// <summary>
/// 网络服务
/// </summary>
public class NetSvc : MonoBehaviour
{
    public static NetSvc Instance;

    public static readonly string pkgque_lock = "kgque_lock";

    private KCPNet<ClientSeesion, HOKMsg> client = null;

    private Queue<HOKMsg> msgPacks = null;

    private Task<bool> checkTask = null;

    /// <summary>
    /// 初始化并且尝试链接
    /// </summary>
    public void InitSvc()
    {
        Instance = this;
        client = new KCPNet<ClientSeesion, HOKMsg>();
        msgPacks = new Queue<HOKMsg>();

        KCPTool.LogFunc = this.Log;
        KCPTool.WarnFunc = this.Warn;
        KCPTool.ErrorFunc = this.Error;
        KCPTool.ColorLogFunc = (Color, msg) =>
        {
            this.ColorLog((LogColor)Color, msg);
        };

        string srvIP = ServerConfig.LocalDevItnerIP;



        if (LoginSys.Instance != null)
        {
            if (LoginSys.Instance.loginWnd.togSrv.isOn)
            {

            }
        }

        client.StartAsClient(srvIP, ServerConfig.UdpPort);
        checkTask = client.ConnectServer(100);


        this.Log("Init NetSvc Done.");
    }

    public void AddMsgQue(HOKMsg msg)
    {
        lock (pkgque_lock)
        {
            msgPacks.Enqueue(msg);
        }
    }

    private int counter = 0;
    public void Update()
    {
        if (checkTask != null && checkTask.IsCompleted)
        {
            if (checkTask.Result)
            {
                // GameRoot.Instance.AddTips("链接服务器成功");
                this.ColorLog(PEUtils.LogColor.Green, "ConnectServer Success.");
                checkTask = null;
                //TODO send ping msg
            }
            else
            {
                ++counter;
                if (counter > 4)
                {
                    this.Error(string.Format("Connect Failed{0} Times,Check Your NetWork Connection.", counter));
                    GameRoot.Instance.AddTips("无法链接服务器 请检查网络状况");
                }
                else
                {
                    this.Warn(string.Format("Connect Failed{0}Times,Retry...", counter));
                    checkTask = client.ConnectServer(100);
                }
            }
        }

        if (client != null && client.clientSession != null)
        {
            if (msgPacks.Count > 0)
            {
                lock (pkgque_lock)
                {
                    HOKMsg msg = msgPacks.Dequeue();
                    HandoutMsg(msg);
                }
            }
            return;
        }
        if (GMSystem.Instance.isActive)
        {
            if (msgPacks.Count > 0)
            {
                lock (pkgque_lock)
                {
                    HOKMsg msg = msgPacks.Dequeue();
                    HandoutMsg(msg);
                }
            }
        }

    }


    public void SendMsg(HOKMsg msg, Action<bool> cb = null)
    {
        if (GMSystem.Instance.isActive)
        {
            GMSystem.Instance.SimulateServerRcvMsg(msg);
            cb?.Invoke(true);
            return;
        }

        if (client.clientSession != null && client.clientSession.IsConnected())
        {
            client.clientSession.SendMsg(msg);
            cb?.Invoke(true);
        }
        else
        {
            GameRoot.Instance.AddTips("服务器未链接");
            this.Error("服务器未连接");
            cb?.Invoke(false);
        }
    }

    //消息数据
    public void HandoutMsg(HOKMsg msg)
    {
        if (msg.error != ErrorCode.None)
        {
            switch (msg.error)
            {

                case ErrorCode.AcctIsOnLine:
                    GameRoot.Instance.AddTips("当前账号已经上线");
                    break;
                default:
                    return;
            }
            return;
        }

        switch (msg.cmd)
        {
            
            case CMD.RspLogin:
                LoginSys.Instance.RspLogin(msg);
                break;
            case CMD.RspMatch:
                LobbySys.Instance.RspMatch(msg);
                break;
            case CMD.NtfConfirm:
                LobbySys.Instance.NtfConfirm(msg);
                break;
            case CMD.NtfSelect:
                LobbySys.Instance.NtfSelect(msg);
                break;
            case CMD.NtfLoadRes:
                LobbySys.Instance.NtfLoadRes(msg);
                break;
            case CMD.NtfLoadPrg:
                BattleSys.Instance.NtfLoadPrg(msg);
                break;
            case CMD.RspBattleStart:
                BattleSys.Instance.RspBattleStart(msg);
                break;
            case CMD.NtfOpKey:
                BattleSys.Instance.NtfOpKey(msg);
                break;
            default:
                return;
        }
    }



}
