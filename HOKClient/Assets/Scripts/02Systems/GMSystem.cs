using HOKProtocol;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class GMSystem : SysRoot
{
    public static GMSystem Instance;
    public override void InitSys()
    {
        base.InitSys();
        Instance=this;
        this.Log("Init GMSystem Done.");

    }
    public void StartSimulate()
    {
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
                    new BattleHeroData{heroID=101,userName="plane"},
                    new BattleHeroData{heroID=102,userName="plane"}
                },
                posIndex= 0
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
    void Update()
    {

    }
}
