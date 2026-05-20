using System;
using UnityEngine;
using UnityServiceLocator; // 引入你项目中的全局服务定位器系统

// AgentMediator：专门管理 Agent 智能体的具体中介者
// 继承自你之前定义的泛型中介者基类 Mediator<Agent>
public class AgentMediator : Mediator<Agent>
{
    // Awake 方法：在脚本初始化时自动执行
    private void Awake() 
    {
        // 核心注册：将自己（作为 Mediator<Agent>）注册到全局服务定位器中
        // 这样，游戏里的任何系统（比如 UI、任务系统）都可以通过 ServiceLocator.Global.Get<Mediator<Agent>>() 轻松获取到这个中介者
        ServiceLocator.Global.Register(this as Mediator<Agent>);
    }

    // 重写内部过滤条件：只有状态为“激活（Active）”的智能体才有资格接收广播消息
    protected override bool MediatorConditionMet(Agent target) 
    {
        return target.Status == AgentStatus.Active;
    }

    // 重写注册钩子：当某个 Agent 成功加入中介者管理列表时触发
    protected override void OnRegistered(Agent entity)
    {
        // 打印调试日志，记录是哪个 Agent 加入了
        Debug.Log($"{entity.name} registered");
        
        // 核心逻辑：向当前所有的 Agent 广播一条“注册”消息
        // 使用 MessagePayload.Builder 优雅地构建一条包含发送者（entity）和文本内容（"Registered"）的消息载荷
        Broadcast(entity, new MessagePayload.Builder(entity).WithContent("Registered").Build());
    }
    
    // 重写注销钩子：当某个 Agent 从中介者管理列表中移除时触发
    protected override void OnDeregistered(Agent entity)
    {
        // 打印调试日志，记录是哪个 Agent 离开了
        Debug.Log($"{entity.name} deregistered");
        
        // 核心逻辑：向当前所有的 Agent 广播一条“注销”消息
        Broadcast(entity, new MessagePayload.Builder(entity).WithContent("Deregistered").Build());
    }

    // 在这里可以继续扩展更多针对 Agent 的专属通信逻辑（比如阵营筛选、距离限制等）
}