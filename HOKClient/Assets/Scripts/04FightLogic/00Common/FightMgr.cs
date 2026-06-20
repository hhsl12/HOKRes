using HOKProtocol;
using System.Collections.Generic;
using UnityEngine;
using PEPhysx;
using PEMath;
public class FightMgr : MonoBehaviour
{
    MapRoot mapRoot;
    EnvColliders logicEnv;

    public void Init(List<BattleHeroData> battleHeroLst, MapCfg mapCfg)
    {
        //初始化碰撞环境
        InitEnv();
        //防御塔

        //英雄

        //小兵

        //delay 以后出生小兵

    }

    void InitEnv()
    {
        Transform transMapRoot = GameObject.FindGameObjectWithTag("MapRoot").transform;
        mapRoot = transMapRoot.GetComponent<MapRoot>();
        List<ColliderConfig> envColliCfgLst = GenerateEnvColliCfgs(mapRoot.transEnvCollider);
        logicEnv = new EnvColliders()
        {
            envColliCfgLst = envColliCfgLst,
        };
        logicEnv.Init();
    }

    List<ColliderConfig> GenerateEnvColliCfgs(Transform transEnvRoot)
    {
        List<ColliderConfig> envColliCfgLst = new List<ColliderConfig>();

        BoxCollider[] boxArr = transEnvRoot.GetComponentsInChildren<BoxCollider>();
        for (int i = 0; i < boxArr.Length; i++)
        {
            Transform trans = boxArr[i].transform;
            ColliderConfig cfg = new ColliderConfig()
            {
                mPos = new PEVector3(trans.position),
            };
            cfg.mSize = new PEVector3(trans.localScale / 2);
            cfg.mType = ColliderType.Box;
            cfg.mAxis = new PEVector3[3];
            cfg.mAxis[0] = new PEVector3(trans.right);
            cfg.mAxis[1] = new PEVector3(trans.up);
            cfg.mAxis[2] = new PEVector3(trans.forward);

            envColliCfgLst.Add(cfg);
        }
        CapsuleCollider[] cylindderArr = transEnvRoot.GetComponentsInChildren<CapsuleCollider>();

        for (int i = 0; i < cylindderArr.Length; i++)
        {
            Transform trans = cylindderArr[i].transform;
            ColliderConfig cfg = new ColliderConfig()
            {
                mPos = new PEVector3(trans.position),
            };
            cfg.mType = ColliderType.Cylinder;
            cfg.mRadius = (PEInt)(trans.localScale.x / 2);

            envColliCfgLst.Add(cfg);
        }
        return envColliCfgLst;
    }

}
