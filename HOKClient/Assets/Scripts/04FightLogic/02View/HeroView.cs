using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// 英雄表现控制
/// 技能释放显示
/// </summary>
public class HeroView:MainViewUnit
{

    Hero hero;
    public override void Init(LogicUnit logicUnit)
    {
        base.Init(logicUnit);
        hero= logicUnit as Hero;
    }

    protected override Vector3 GetUnitViewDir()
    {
        //玩家朝向使用ui输入位置朝向，不使用逻辑层的朝向，   因为逻辑层的朝向是技能释放时的朝向，可能会和玩家输入的朝向不一致
        return hero.InputDir.ConvertViewVector3();
    }
}
