using HOKProtocol;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 开始界面
/// </summary>
public class StartWnd : WindowRoot
{
    public Text txtName;


    private UserData ud = null;
    protected override void InitWnd()
    {
        base.InitWnd();
        ud = root.UserData;
        txtName.text = ud.name;

    }

    public void ClickStartBtn()
    {
        audioSvc.PlayUIAudio("com_click1");
        LoginSys.Instance.EnterLobby();
    }

    public void ClickAreaBtn()
    {

    }
    public void ClickExitBtn()
    {
        
    }

}
