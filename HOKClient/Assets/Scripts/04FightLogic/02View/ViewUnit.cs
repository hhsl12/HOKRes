using UnityEngine;

/// <summary>
/// 基础表现层
/// </summary>
public abstract class ViewUnit : MonoBehaviour
{
    //位置
    public bool IsSyncPos;
    public bool PredictPos;

    public int PredictMaxCount;
    public bool SmoothPos;
    public float viewPosAccer;
    //方向
    public bool IsSyncDir;
    public bool SmoothDir;
    public float viewDirAccer;

    public float AngleMultiplier;

    public Transform RoationRoot;

    //预测次数
    int predictCount;
    //预测位置
    protected Vector3 viewTargetPos;
    protected Vector3 viewTargetDir;

    LogicUnit logicUnit = null;

    public virtual void Init(LogicUnit logicUnit)
    {
        this.logicUnit = logicUnit;

        gameObject.name = logicUnit.unitName + "_" + gameObject.name;

        transform.position = logicUnit.LogicPos.ConvertViewVector3();

        if (RoationRoot == null)
        {
            RoationRoot = transform;
        }
        RoationRoot.rotation = CalcRotation(logicUnit.LogicDir.ConvertViewVector3());
    }

    protected virtual void Update()
    {
        if (IsSyncDir)
        {
            UpdateDirection();
        }
        if (IsSyncPos)
        {
            UPdatePosition();
        }
    }

    void UpdateDirection()
    {
        if (logicUnit.isDirChanged)
        {
            viewTargetDir = GetUnitViewDir();
            logicUnit.isDirChanged = false;
        }
        if (SmoothDir)
        {
            float threshold = Time.deltaTime * viewDirAccer;
            float angle = Vector3.Angle(RoationRoot.forward, viewTargetDir);
            float angleMult = (angle / 180) * AngleMultiplier * Time.deltaTime;

            if (viewTargetDir != Vector3.zero)
            {
                Vector3 interDir = Vector3.Lerp(RoationRoot.forward, viewTargetDir, threshold + angleMult);
                RoationRoot.rotation = CalcRotation(interDir);
            }
        }
        else
        {
            RoationRoot.rotation = CalcRotation(viewTargetDir);
        }
    }
    void UPdatePosition()
    {
        if (PredictPos)
        {
            if (logicUnit.isPosChanged)
            {
                //逻辑又tick目标位置更新到最新位置
                viewTargetPos = logicUnit.LogicPos.ConvertViewVector3();
                logicUnit.isPosChanged = false;
                predictCount = 0;
            }
            else
            {
                if (predictCount >= PredictMaxCount)
                {
                    return;
                }
                //逻辑未tick，使用预测
                float delta = Time.deltaTime;
                //预测位置等于逻辑速度*逻辑位置
                Vector3 predictPos = delta * logicUnit.LogicMoveSpeed.RawFloat * logicUnit.LogicDir.ConvertViewVector3();
                //新的目标位置=表现目标位置+预测位置
                viewTargetPos += predictPos;
                ++predictCount;
            }
            //平滑移动
            if (SmoothPos)
            {
                transform.position = Vector3.Lerp(transform.position, viewTargetPos, Time.deltaTime * viewPosAccer);
            }
            else
            {
                transform.position = viewTargetPos;
            }
        }
        else
        {
            //无平滑，强制每帧刷新逻辑层位置
            ForcePosSync();
        }
    }
    public void ForcePosSync()
    {
        transform.position = logicUnit.LogicPos.ConvertViewVector3();
    }

    protected virtual Vector3 GetUnitViewDir()
    {
        return logicUnit.LogicDir.ConvertViewVector3();
    }

    protected Quaternion CalcRotation(Vector3 target)
    {
        return Quaternion.FromToRotation(Vector3.forward, target);
    }

    public abstract void PlayAni(string aniName);
}
