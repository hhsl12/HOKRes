using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Hero : MainLogicUnit
{
    public int heroID;
    public int posIndex;
    public string userName;//玩家名字

    public Hero(HerData hd) : base(hd)
    {
        
        heroID = hd.heroID;
        posIndex = hd.posIndex;
        userName = hd.userName;

        unitType=UnitTypeEnum.Hero;
        unitName = ud.unitCfg.unitName + "_" + userName;
        pathPrefix = "ResChars";
    }


}
