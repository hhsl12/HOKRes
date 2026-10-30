using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 技能button
/// </summary>
public class SkillItem : WindowRoot
{
    public Image imgCycle;
    public Image skillIcon;
    public Image imgCD;
    public Text txtCD;

    public Image imgPoint;
    public Image imgForbid;
    public Transform EffctRoot;

    HeroView viewHero;

    int skillIndex;
    SkillCfg skillCfg;
    float pointDis;
    Vector2 startPos = Vector2.zero;
    public void InitSkillItem(SkillCfg skillcfg, int skillIndex)
    {
        SetActive(EffctRoot, false);
        InitWnd();

        viewHero=BattleSys.Instance.GetSelfHero().mainViewUnit as HeroView;

        this.skillIndex = skillIndex;
        this.skillCfg = skillcfg;

        pointDis = Screen.height * 1.0f / ClientConfig.ScreenStandardHeight * ClientConfig.SkillOPDis;

        if (skillcfg.isNormalAttack == false)
        {

        }
        else
        {
            //普通攻击
            OnClickDown(skillIcon.gameObject, (evt, args) =>
            {
                ShowSkillAtkRange(true);
                ClickSkillItem();
            });

            OnClickUp(skillIcon.gameObject, (evt, args) =>
            {
                ShowEffect();
                ShowSkillAtkRange(false);

                //disable range

            });
        }
    }

    Coroutine ct = null;

    void ShowEffect()
    {
        if (ct != null)
        {
            StopCoroutine(ct);
            SetActive(EffctRoot, false);
        }
        SetActive(EffctRoot, true);
        ct = StartCoroutine(DisableEffect());
    }

    IEnumerator DisableEffect()
    {
        yield return new WaitForSeconds(0.5f);
        SetActive(EffctRoot, false);
    }

    private void ShowSkillAtkRange(bool state)
    {
        if (skillCfg.targetCfg != null)
        {
            viewHero.SetAtkSkillRange(state, skillCfg.targetCfg.selectRange);
        }
    }
    public void ClickSkillItem(Vector3 vec)
    {
        BattleSys.Instance.SendSkillKey(skillIndex, vec);
    }
    public void ClickSkillItem()
    {
        BattleSys.Instance.SendSkillKey(skillIndex, Vector2.zero);

    }
    public void SetForbidState(bool state)
    {
        SetActive(imgForbid, state);
    }
}
