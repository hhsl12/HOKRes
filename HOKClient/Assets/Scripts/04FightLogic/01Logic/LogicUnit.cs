using PEMath;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 基础逻辑单位
/// </summary>
public abstract class LogicUnit : ILogic
{
    #region Key Properties
    //逻辑位置
    public PEVector3 logicPos;
    public PEVector3 LogicPos
    {
        set
        {
            logicPos = value;
        }
        get
        {
            return logicPos;
        }
    }
    //逻辑方向
    PEVector3 logicDir;
    public PEVector3 LogicDir
    {
        set
        {
            logicDir = value;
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