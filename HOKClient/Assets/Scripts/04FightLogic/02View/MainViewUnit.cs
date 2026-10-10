using System;
using UnityEngine;

/// <summary>
/// 主要表现控制
/// 攻速移速动画表现
/// 技能动画播放
/// 血条信息显示
/// 小地图显示
/// </summary>
public class MainViewUnit : ViewUnit
{
    public Animation ani;

    public float fade;

    float aniMoveSpeedBase;
    MainLogicUnit mainLogicUnit = null;

    public override void Init(LogicUnit logicUnit)
    {
        base.Init(logicUnit);

        mainLogicUnit = logicUnit as MainLogicUnit;

        //移速
        aniMoveSpeedBase = mainLogicUnit.LogicMoveSpeed.RawFloat;
    }

    private void Update()
    {
        if (mainLogicUnit.isDirChanged)
        {
            if (mainLogicUnit.LogicDir.ConvertViewVector3().Equals(Vector3.zero))
            {
                PlayAni("free");

            }
            else
            {
                PlayAni("walk");
            }
        }

        base.Update();
    }


    public override void PlayAni(string aniName)
    {
        if(aniName.Contains("walk"))
        {
            float moveRate=mainLogicUnit.LogicMoveSpeed.RawFloat / aniMoveSpeedBase;
            ani[aniName].speed=moveRate;
            ani.CrossFade(aniName,fade/moveRate);
        }
        else
        {
            if (ani == null)
            {
                this.Log("ani is null");

            }
            ani.CrossFade(aniName, fade);
        }
    }
}
