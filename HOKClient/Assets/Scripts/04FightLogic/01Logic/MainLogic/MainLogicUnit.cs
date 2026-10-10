using HOKProtocol;
using PEMath;
using UnityEngine;
public enum UnitStateEnum
{
    Alive,
    Dead
}
public enum UnitTypeEnum
{
    Hero,
    Soldier,
    Tower
}

public enum TeamEnum
{
    None,
    Red,
    Blue,
    Neutral//中立
}

/// <summary>
/// 主要逻辑单位
/// </summary>
public abstract partial class MainLogicUnit : LogicUnit
{
    public LogicUnitData ud;
    public UnitStateEnum unitState;
    public UnitTypeEnum unitType;

    protected string pathPrefix = "";

    public MainViewUnit mainViewUnit;
    public MainLogicUnit(LogicUnitData ud)
    {
        this.ud = ud;
        unitName = ud.unitCfg.unitName;

    }

    public override void LogicInit()
    {
        //初始化属性
        InitProperties();
        //初始化技能
        InitSkill();
        //初始化移动
        InitMove();

        GameObject go=ResSvc.Instance.LoadPrefab(pathPrefix+"/"+ud.unitCfg.resName);
        mainViewUnit = go.GetComponent<MainViewUnit>();
        if (mainViewUnit == null)
        {
            this.Error("Get MainViewUnit Error:" + unitName);
            
        }
        mainViewUnit.Init(this);



        // GameObject go
        unitState = UnitStateEnum.Alive;
    }

    public override void LogicTick()
    {
        TickSkill();
        TickMove();

    }

    public override void LogicUnInit()
    {
        UnInitSkill();
        UnInitMove();
    }

    public void InputKey(OpKey key)
    {
        switch (key.keyType)
        {
            case KeyType.Move:
                PEInt x = PEInt.zero;
                x.ScaledValue = key.moveKey.x;
                PEInt z = PEInt.zero;
                z.ScaledValue = key.moveKey.z;
                InputMoveKey(new PEVector3(x, 0, z));
                break;
            case KeyType.Skill:
                break;
            case KeyType.None:
                this.Error("key is not exist");
                break;
        }
    }

}
