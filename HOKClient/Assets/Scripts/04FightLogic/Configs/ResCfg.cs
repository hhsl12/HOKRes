using PEMath;
using PEPhysx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class HerData : LogicUnitData
{
    public int heroID;
    public int posIndex;
    public string userName;//玩家名字
}

public class LogicUnitData
{
    public TeamEnum teamNnum;
    public PEVector3 bornPos;
    public UnitCfg unitCfg;
}

/// <summary>
/// 配置
/// </summary>
public class UnitCfg
{
    public int unitID;
    public string unitName;//单位角色名字

    public string resName;//资源

    //核心属性
    public int hp;
    public int def;
    public int moveSpeed;

    //碰撞体
    public ColliderConfig colliCfg;

    //技能id数组
    public int[] skillArr;
}

public class MapCfg
{
    public int mapID;

    public PEVector3 blueBorn;
    public PEVector3 redBorn;

    //小兵
    public int bornDelay;

    public int barnInterval;
    public int waveInterval;
}