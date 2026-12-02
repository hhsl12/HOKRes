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
            
            SetSprite(skillIcon,"ResImages/PlayWnd/"+skillcfg.iconName);
            SetActive(imgCD, false);
            SetActive(txtCD, false);

            OnClickDown(skillIcon.gameObject, (evt, args) =>
            {
                startPos = evt.position;
                SetActive(imgCycle);
                SetActive(imgPoint);
                ShowSkillAtkRange(true);

                if (skillCfg.releaseMode == ReleaseModeEnum.Position)
                {
                    viewHero.SetSkillGuide(skillIndex, true, ReleaseModeEnum.Position, Vector3.zero);
                }
                else if (skillCfg.releaseMode == ReleaseModeEnum.Direction)
                {
                    viewHero.SetSkillGuide(skillIndex,true,ReleaseModeEnum.Direction, Vector3.zero);
                }
            });

            OnDrag(skillIcon.gameObject, (evt, args) =>
            {
                Vector2 dir=evt.position - startPos;

                float len=dir.magnitude;
                if (len>pointDis)
                {
                    Vector2 clamDir = Vector2.ClampMagnitude(dir, pointDis);
                    imgPoint.transform.position = startPos+clamDir;
                }
                else
                {
                    imgPoint.transform.position = evt.position;
                }

                if (skillcfg.releaseMode == ReleaseModeEnum.Position)
                {
                    if (dir == Vector2.zero)
                    {
                        return;
                    }
                    dir = BattleSys.Instance.SkillDisMultipler * dir;
                    Vector2 clampDir = Vector2.ClampMagnitude(dir, skillCfg.targetCfg.selectRange);
                    Vector3 clampDirVector3=new Vector3(clampDir.x,0,clampDir.y);
                    clampDirVector3 = Quaternion.Euler(0, 45, 0) * clampDirVector3;
                    viewHero.SetSkillGuide(skillIndex, true, ReleaseModeEnum.Position, clampDirVector3);
                }
                else if (skillcfg.releaseMode == ReleaseModeEnum.Direction)
                {
                    Vector3 dirVector3=new Vector3(dir.x,0,dir.y);
                    dirVector3=Quaternion.Euler(0,45,0) * dirVector3;
                    viewHero.SetSkillGuide(skillIndex, true, ReleaseModeEnum.Direction, dirVector3.normalized);
                }
                else
                {
                    this.Warn(skillcfg.releaseMode.ToString());
                }

                if (len>=ClientConfig.SkillCancelDis)
                {
                    SetActive(BattleSys.Instance.PlayWnd.imgCancelSkill);
                }
                else
                {
                    SetActive(BattleSys.Instance.PlayWnd.imgCancelSkill,false);

                }
            });

            OnClickUp(skillIcon.gameObject, (evt, args) =>
            {
                Vector2 dir = evt.position - startPos;
                imgPoint.transform.position = transform.position;
                SetActive(imgCycle, false);
                SetActive(imgPoint, false);

                SetActive(BattleSys.Instance.PlayWnd.imgCancelSkill, false);
                ShowSkillAtkRange(false);
                if (dir.magnitude >= ClientConfig.SkillCancelDis)
                {
                    viewHero.DisableSkillGuide(skillIndex);
                    return;
                }

                if (skillcfg.releaseMode == ReleaseModeEnum.Click)
                {
                    this.Log("直接释放技能");
                    ClickSkillItem();
                }
                else if(skillcfg.releaseMode == ReleaseModeEnum.Position)
                {
                    dir = BattleSys.Instance.SkillDisMultipler * dir;
                    Vector2 clampDir = Vector2.ClampMagnitude(dir, skillCfg.targetCfg.selectRange);
                    this.Log("Pos Info" + clampDir.ToString());
                    viewHero.DisableSkillGuide(skillIndex);
                    Vector3 clampDirVector3 = new Vector3(clampDir.x, 0, clampDir.y);
                    clampDirVector3 = Quaternion.Euler(0, 45, 0) * clampDirVector3;

                    ClickSkillItem(clampDirVector3); 
                }
                else if(skillcfg.releaseMode == ReleaseModeEnum.Direction)
                {
                    if (dir == Vector2.zero)
                    {
                        return;
                    }
                    Vector3 dirVector3 = new Vector3(dir.x, 0, dir.y);
                    dirVector3 = Quaternion.Euler(0, 45, 0) * dirVector3;
                    ClickSkillItem(dirVector3);

                }
                else
                {
                    this.Warn("skill release mode not exist");
                }
                ShowEffect();
            });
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
