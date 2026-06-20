using HOKProtocol;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 英雄选择界面
/// </summary>
public class SelectWnd : WindowRoot
{

    public Image imgHeroShow;
    public Text txtCountTime;
    public Transform transScrollRoot;
    public GameObject heroItem;
    public Button btnSure;
    public Transform transSkillIconRoot;

    private int timeCount;
    private List<HeroSelectData> heroSelectLst = null;
    private bool isSelected = false;

    private int selectHeroID;

    protected override void InitWnd()
    {
        base.InitWnd();

        btnSure.interactable = true;

        isSelected = false;

        timeCount = ServerConfig.SelectCountDown;
        heroSelectLst = root.UserData.heroSelectDatas;


        for (int i = 0; i < transScrollRoot.childCount; i++)
        {
            DestroyImmediate(transScrollRoot.GetChild(i).gameObject);
        }

        for (int i = 0; i < heroSelectLst.Count; i++)
        {
            int herID = heroSelectLst[i].heroID;

            GameObject go = Instantiate(heroItem);

            go.name = herID.ToString();

            RectTransform rect = go.GetComponent<RectTransform>();
            rect.SetParent(transScrollRoot);
            rect.localScale = Vector3.one;
            UnitCfg cfg = resSvc.GetUnitConfigByID(herID);
            Image mg = GetImage(go.transform, "imgIcon");
            SetSprite(mg, "ResImages/SelectWnd/" + cfg.resName + "_head");
            SetText(GetText(go.transform, "txtName"), cfg.unitName);

            OnClick(go, ClickHeroItem, go, herID);

            if (i == 0)
            {
                ClickHeroItem(null, new object[] { go, herID });
            }

        }

    }

    void ClickHeroItem(PointerEventData ped, object[] args)
    {
        audioSvc.PlayUIAudio("selectHeroClick");

        if (isSelected)
        {
            root.AddTips("已经选定了英雄");
            return;
        }

        GameObject go = args[0] as GameObject;

        for (int i = 0; i < transScrollRoot.childCount; i++)
        {
            Transform item = transScrollRoot.GetChild(i);
            Image selectGlow = GetImage(item, "state");
            if (item.gameObject.Equals(go))
            {
                SetSprite(selectGlow, "ResImages/SelectWnd/selectGlow");
            }
            else
            {
                SetSprite(selectGlow, "ResImages/MatchWnd/frame_normal");
            }

        }

        selectHeroID = (int)args[1];

        UnitCfg cfg = resSvc.GetUnitConfigByID(selectHeroID);
        SetSprite(imgHeroShow, "ResImages/SelectWnd/" + cfg.resName + "_show");

        for (int i = 0; i < transSkillIconRoot.childCount; i++)
        {
            Image icon = GetImage(transSkillIconRoot.GetChild(i));
            SetSprite(icon, "ResImages/PlayWnd/" + cfg.resName + "_sk" + i);
        }
    }
    private float deltCount;
    private void Update()
    {
        float delta = Time.deltaTime;
        deltCount += delta;

        if (deltCount >= 1)
        {
            deltCount -= 1;
            timeCount -= 1;
            if (timeCount < 0)
            {
                timeCount = 0;
                //倒计时完成点击
                ClickSureBtn();
            }

            int min = timeCount / 60;
            int sec = timeCount % 60;
            string minStr = min < 10 ? "0" + min + ":" : min.ToString() + ":";
            string secStr = sec < 10 ? "0" + sec : sec.ToString();

            txtCountTime.text = minStr + secStr;
        }
    }

    public void ClickSureBtn()
    {
        audioSvc.PlayUIAudio("com_click2");

        if (isSelected)
        {
            return;
        }
        HOKMsg msg = new HOKMsg()
        {
            cmd = CMD.SndSelect,
            sndSelect = new SndSelect()
            {
                roomID = root.RoomID,
                heroID = selectHeroID
            }
        };
        netSvc.SendMsg(msg);
        btnSure.interactable = false;
        isSelected = true;
    }

}
