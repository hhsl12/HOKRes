using PEMath;

/// <summary>
/// 基础逻辑单位
/// </summary>
public abstract class LogicUnit : ILogic
{
    /// <summary>
    /// 逻辑单位角色名称
    /// </summary>
    public string unitName;
    #region Key Properties

    //是否逻辑预测位置
    public bool isPosChanged = false;
    //逻辑位置
    PEVector3 logicPos;
    public PEVector3 LogicPos
    {
        set
        {
            logicPos = value;
            isPosChanged = true;
        }
        get
        {
            return logicPos;
        }
    }
    public bool isDirChanged = false;
    //逻辑方向
    PEVector3 logicDir;
    public PEVector3 LogicDir
    {
        set
        {
            logicDir = value;
            isDirChanged = true;
        }
        get
        {
            return logicDir;
        }
    }
    //逻辑速度
    PEInt logicMoveSpeed;
    public PEInt LogicMoveSpeed
    {
        set
        {
            logicMoveSpeed = value;
        }
        get
        {
            return logicMoveSpeed;
        }
    }

    /// <summary>
    /// 基础速度
    /// </summary>
    public PEInt moveSpeedBase;
    #endregion

    public abstract void LogicInit();

    public abstract void LogicTick();

    public abstract void LogicUnInit();


}

interface ILogic
{
    void LogicInit();
    void LogicTick();
    void LogicUnInit();
}