using UnityEngine;

/// <summary>
/// 业务系统基类 业务系统需要持有服务类来完成业务
/// </summary>
public class SysRoot : MonoBehaviour {
    protected GameRoot root;
    protected NetSvc netSvc;
    protected ResSvc resSvc;
    protected AudioSvc audioSvc;

    public virtual void InitSys() {
        root = GameRoot.Instance;
        netSvc = NetSvc.Instance;
        resSvc = ResSvc.Instance;
        audioSvc = AudioSvc.Instance;
    }
}
