using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PEMath;
/// <summary>
/// 属性状态处理
/// </summary>
public partial class MainLogicUnit
{



    #region 属性状态数据
    private PEInt hp;
    public PEInt Hp
    {
        private set
        {
            hp = value;
        }
        get
        {
            return hp;
        }
    }

    private PEInt def;
    public PEInt Def
    {
        private set
        {
            def = value;
        }
        get
        {
            return def;
        }
    }
    #endregion

    void InitProperties()
    {
        Hp=ud.unitCfg.hp;
        Def=ud.unitCfg.def;

    }
}
