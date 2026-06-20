
using HOKProtocol;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 战斗系统
/// </summary>
public class BattleSys : SysRoot
{
    public static BattleSys Instance;

    public LoadWnd loadWnd;

    public PlayWnd PlayWnd;

    private int mapID;

    private List<BattleHeroData> heroLst = null;
    private GameObject fightGO;

    private FightMgr fightMgr;

    private AudioSource battleAudio;

    public override void InitSys()
    {
        base.InitSys();

        Instance = this;
        this.Log("Init BattleSys Done.");
    }

    public void EnterBattle()
    {
        audioSvc.StopBGMMusi();
        loadWnd.SetWndState();


        mapID = root.MapId;
        heroLst = root.HeroLst;
        resSvc.AsyncLoadScene("map_" + mapID, SceneLoadProgress, SceneLoadDone);
    }
    int lastPercent = 0;

    void SceneLoadProgress(float val)
    {
        int percent = (int)(val * 50);
        if (lastPercent != percent)
        {

            HOKMsg msg = new HOKMsg()
            {
                cmd = CMD.SndLoadPrg,
                sndLoadPrg = new SndLoadPrg()
                {
                    roomID = root.RoomID,
                    percent = percent
                }
            };
            netSvc.SendMsg(msg);
            lastPercent = percent;
        }
    }

    void SceneLoadDone()
    {
        //TODO

        PlayWnd.SetWndState();
        //加载角色资源
        //初始化战斗
        fightGO = new GameObject()
        {
            name = "fight"
        };

        fightMgr = fightGO.AddComponent<FightMgr>();
        battleAudio=fightGO.AddComponent<AudioSource>();
        MapCfg mapCfg=resSvc.GetMapConfigByID(mapID);
        fightMgr.Init(heroLst, mapCfg);

        HOKMsg msg = new HOKMsg()
        {
            cmd = CMD.ReqBattleStart,
            reqBattleStart = new ReqBattleStart()
            {
                roomID = root.RoomID
            }
        };
        netSvc.SendMsg(msg);
    }

    public void NtfLoadPrg(HOKMsg msg)
    {
        loadWnd.RefreshPrgData(msg.ntfLoadPrg.percentLst);
    }

    public void RspBattleStart(HOKMsg msg)
    {
        loadWnd.SetWndState(false);

        audioSvc.PlayBGMusic(NameDefine.BattleBGMusic);
    }
}
