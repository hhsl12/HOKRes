using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 技能配置数据
/// </summary>
public class ResSkillConfigs
{
    #region Arthur技能配置
    /// <summary>
    /// Arthur普攻
    /// </summary>
    public static SkillCfg sk_1010 = new SkillCfg
    {
        skillID = 1010,
        iconName = null,
        aniName = "atk",
        releaseMode = ReleaseModeEnum.None,
        //攻击目标 最近的的敌方目标
        targetCfg = new TargetCfg()
        {
            targetTeam = TargetTeamEnum.Enemy,
            selectRule = SelectRuleEnum.TargetClosestSingle,
            targetTypeArr = new UnitTypeEnum[]
            {
                UnitTypeEnum.Hero,
                UnitTypeEnum.Soldier,
                UnitTypeEnum.Tower
            },
            selectRange = 2f,
            searchDis=10f
        },
        cdTime = 0,
        spellTime = 800,
        isNormalAttack = true,
        skillTime = 1400,
        damage = 45

    };

    /// <summary>
    /// Arthur技能1:誓约这盾
    /// 在接下来的3秒内提升30%的移速，并强化下一次普通攻击，
    /// 增加其伤害，并沉默命中目标1.5秒
    /// 同时标记目标，持续5秒。技能和普攻会对标记目标可额外造成目标最大生命1%的伤害
    /// 标记附近的友军会增加10%的移速
    /// </summary>
    public static SkillCfg sk_1011 = new SkillCfg
    {
        skillID = 1011,
        iconName = "arthur_sk1",
        aniName = null,
        releaseMode = ReleaseModeEnum.Click,
        targetCfg =null,
        cdTime = 5000,
        spellTime = 0,
        isNormalAttack = false,
        skillTime = 0,
        damage = 0
    };
    /// <summary>
    /// Arthur技能2:回旋打击
    /// 召唤持续5秒的圣盾对周围目标每秒造成50点伤害
    /// </summary>
    public static SkillCfg sk_1012 = new SkillCfg
    {
        skillID = 1012,
        iconName = "arthur_sk2",
        aniName = null,
        releaseMode = ReleaseModeEnum.Click,
        targetCfg = null,
        cdTime = 5000,
        spellTime = 0,
        isNormalAttack = false,
        skillTime = 0,
        damage = 0
    };
    /// <summary>
    /// Arthur技能3：圣剑裁决
    /// 跃向目标英雄，造成其最大生命12%的伤害并会将范围内的敌人击飞0.5秒，
    /// 在目标区域留下的圣印将持续5秒对敌人造成伤害。
    /// </summary>
    public static SkillCfg sk_1013 = new SkillCfg
    {
        skillID = 1013,
        iconName = "arthur_sk3",
        aniName = "sk3",
        releaseMode = ReleaseModeEnum.Click,
        targetCfg = new TargetCfg
        {
            targetTeam = TargetTeamEnum.Enemy,
            selectRule=SelectRuleEnum.TargetClosestSingle,
            targetTypeArr=new UnitTypeEnum[]
            {
                UnitTypeEnum.Hero
            },
            selectRange = 4f,
            searchDis = 10f
        },
        cdTime = 10000,
        spellTime = 100,
        isNormalAttack = false,
        skillTime = 0,
        damage = 0
    };
    #endregion
}
