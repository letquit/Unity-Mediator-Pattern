// IGoapMultithread：多线程版 GOAP 决策系统的主控类
public class IGoapMultithread
{
    // Update 方法：在主线程（通常是 Unity 的 MonoBehaviour.Update）中被每帧调用
    // deltaTime：传入上一帧到当前帧的时间间隔，用于驱动 AI 逻辑或计时器
    // 返回值 object：通常用于返回当前 AI 的执行状态（如正在移动、正在攻击）或需要主线程处理的指令
    public object Update(float deltaTime)
    {
        // 目前为空实现，后续将用于同步工作线程的规划结果，并驱动 AI 执行当前的行动计划
        return null;
    }

    // PlanActions 方法：触发 AI 进行行动规划的核心入口
    // goal：传入 AI 当前想要达成的目标（AgentAction 或 AgentGoal）
    public void PlanActions(AgentAction goal)
    {
        // 目前为空实现
        // 后续这里会启动一个后台工作线程（Worker Thread）或使用任务（Task），
        // 将繁重的 GOAP 寻路/规划算法（如 A* 或 DFS）放入其中运行，避免阻塞主线程
    }
}