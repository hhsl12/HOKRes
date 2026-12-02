using HOKProtocol;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class GMSystem : SysRoot
{
    public bool isActive = false;
    private uint framID = 0;
    private List<OpKey> opkeyLst = new List<OpKey>();

    public static GMSystem Instance;
    public override void InitSys()
    {
        base.InitSys();
        Instance = this;
        this.Log("Init GMSystem Done.");

    }
    public void StartSimulate()
    {
        isActive = true;
        _ = BattleSimulate();
    }

    public async Task BattleSimulate()
    {
        SimulateLoadRes();
        await Task.Delay(500);
        SimulateBattleStart();
    }

    void SimulateLoadRes()
    {
        HOKMsg msg = new HOKMsg()
        {
            cmd = CMD.NtfLoadRes,
            ntfLoadRes = new NtfLoadRes
            {
                mapID = 102,
                heroList = new List<BattleHeroData>()
                {
                    new BattleHeroData{heroID=102,userName="plane"},
                    new BattleHeroData{heroID=101,userName="plane"}
                },
                posIndex = 0
            }
        };

        LobbySys.Instance.NtfLoadRes(msg);
    }

    void SimulateBattleStart()
    {
        HOKMsg msg = new HOKMsg()
        {
            cmd = CMD.RspBattleStart
        };
        BattleSys.Instance.RspBattleStart(msg);
    }

    public void SimulateServerRcvMsg(HOKMsg msg)
    {
        switch (msg.cmd)
        {
            case CMD.SndOpKey:
                UpdateOpKey(msg.sndOpkey.opKey);
                break;

        }
    }

    void Update()
    {

    }

    void FixedUpdate()
    {
        ++framID;
        HOKMsg msg = new HOKMsg
        {
            cmd = CMD.NtfOpKey,
            ntfOpKey = new NtfOpKey()
            {
                frameID = framID,
                KeyLst = new List<OpKey>()
            }
        };
        int count = opkeyLst.Count;
        if (count > 0)
        {
            for (int i = 0; i < opkeyLst.Count; i++)
            {
                OpKey key = opkeyLst[i];
                msg.ntfOpKey.KeyLst.Add(key);
            }
        }
        opkeyLst.Clear();
        netSvc.AddMsgQue(msg);

    }
    void UpdateOpKey(OpKey key)
    {
        opkeyLst.Add(key);
    }
}
