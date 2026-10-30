using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 技能配置
/// </summary>
public class SkillCfg
{
    public int skillID;
    /// <summary>
    /// 技能图标
    /// </summary>
    public string iconName;

    /// <summary>
    /// 技能动画
    /// </summary>
    public string aniName;
    /// <summary>
    /// 释放的方式
    /// </summary>
    public ReleaseModeEnum releaseMode;
    /// <summary>
    /// 目标选择配置
    /// </summary>
    public TargetCfg targetCfg;
    /// <summary>
    /// cd时间 ms
    /// </summary>
    public int cdTime;

    /// <summary>
    /// 施法时间 ms
    /// </summary>
    public int spellTime;

    /// <summary>
    /// 是否为普通攻击
    /// </summary>
    public bool isNormalAttack;

    /// <summary>
    /// 技能全长时间 前摇后摇
    /// 后摇动作均可移动中断 但技能时间不能变短
    /// </summary>
    public int skillTime;

    /// <summary>
    /// 基础伤害数值
    /// </summary>
    public int damage;

    /// <summary>
    /// 附加buff
    /// </summary>
    public int[] buffIDArr;

    
}

public enum ReleaseModeEnum
{
    None,
    Click,//点击释放
    Position,//位置释放
    Direction,//方向释放
}