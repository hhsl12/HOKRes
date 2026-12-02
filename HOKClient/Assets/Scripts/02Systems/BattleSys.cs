
using HOKProtocol;
using PEMath;
using PEPhysx;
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

    public float SkillDisMultipler;

    public bool isTickFight = false;

    private int mapID;

    private List<BattleHeroData> heroLst = null;
    private GameObject fightGO;

    private FightMgr fightMgr;

    private AudioSource battleAudio;

    uint keyID = 0;
    public uint KeyID
    {
        get
        {
            keyID++;
            return keyID;
        }
    }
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
        battleAudio = fightGO.AddComponent<AudioSource>();
        MapCfg mapCfg = resSvc.GetMapConfigByID(mapID);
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
        fightMgr.InitCamFollowTrans(root.SelfIndex);
        loadWnd.SetWndState(false);
        PlayWnd.InitSkillInfo();
        audioSvc.PlayBGMusic(NameDefine.BattleBGMusic);

        isTickFight = true;
    }

    public void NtfOpKey(HOKMsg msg)
    {
        if (isTickFight)
        {
            fightMgr.InputKey(msg.ntfOpKey.KeyLst);
            fightMgr.Tick();
        }
    }

    public MainLogicUnit GetSelfHero()
    {
        return fightMgr.GetSelfHero(root.SelfIndex);
    }

    public List<PEColliderBase> GetEnvColliders()
    {
        return fightMgr.GetEnvColliders();
    }

    #region API Func
    /// <summary>
    /// 发送移动操作到服务器
    /// </summary>
    public bool SendMoveKey(PEVector3 logicDir)
    {
        HOKMsg msg = new HOKMsg()
        {
            cmd = CMD.SndOpKey,
            sndOpkey = new SndOpKey()
            {
                roomID = root.RoomID,
                opKey = new OpKey()
                {
                    opIndex = root.SelfIndex,
                    keyType = KeyType.Move,
                    moveKey = new MoveKey()
                }
            }
        };

        msg.sndOpkey.opKey.moveKey.x = logicDir.x.ScaledValue;
        msg.sndOpkey.opKey.moveKey.z = logicDir.z.ScaledValue;
        msg.sndOpkey.opKey.moveKey.keyID = KeyID;
        NetSvc.Instance.SendMsg(msg);
        return true;
    }

    /// <summary>
    /// TODO发送技能
    /// </summary>
    public void SendSkillKey(int skillID, Vector3 vector)
    {
        this.Log($"Rls Skill:{skillID} with Data {vector}");
    }

    #endregion
}
