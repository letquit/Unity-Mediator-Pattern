using System;
using UnityEngine;
using UnityEngine.InputSystem; // 引入 Unity 新版输入系统，用于监听按键
using UnityServiceLocator; // 引入全局服务定位器系统

// [RequireComponent] 特性：强制要求挂载此脚本的物体必须同时拥有 AgentMotor 组件
// 如果缺少，Unity 会自动帮你添加，从根源上防止了“有脑子没腿”的配置错误
[RequireComponent(typeof(AgentMotor))]
public class Agent : MonoBehaviour, IVisitable // 实现 IVisitable 接口，表明它可以被“访问者（消息）”访问
{
    private IGoapMultithread goapSystem; // 多线程版 GOAP 决策大脑（目前处于注释待接入状态）
    private Mediator<Agent> mediator; // 专属的 Agent 通信中介者
    private AgentMotor motor; // 负责物理移动的底层执行器

    // 对外暴露的只读属性：当前智能体的状态（默认为 Active 激活状态）
    public AgentStatus Status { get; set; } = AgentStatus.Active;

    private void Start()
    {
        // 核心初始化：通过服务定位器获取全局唯一的 AgentMediator 和自身的 AgentMotor
        // goapSystem = ServiceLocator.For(this).Get<GoapFactory<Agent>>().CreateMultithread(this);
        mediator = ServiceLocator.For(this).Get<Mediator<Agent>>();
        motor = GetComponent<AgentMotor>();
        
        // 核心注册：将自己加入全局的 Agent 通信网络中
        mediator.Register(this);
    }
    
    // 生命周期销毁时，自动从通信网络中注销，防止内存泄漏或向已销毁对象发送消息
    private void OnDestroy() => mediator.Deregister(this);

    private void Update()
    {
        // 驱动 AI 大脑思考并驱动 Motor 移动（目前处于注释待接入状态）
        // motor.Move(goapSystem.Update(Time.deltaTime));
        
        // 调试逻辑：当按下键盘上的数字键 1 时，向周围 5 米内的友军打招呼
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            // 构建一条 "Hello" 消息，并附带一个“是否在附近”的过滤条件发送出去
            Send(new MessagePayload.Builder(this).WithContent("Hello").Build(), IsNearby);
        }
    }

    // 广播重载1：无差别向所有 Active 状态的 Agent 发送消息
    private void Send(IVisitor message) => mediator.Broadcast(this, message);
    // 广播重载2：向满足特定条件（predicate）的 Agent 发送消息
    private void Send(IVisitor message, Func<Agent, bool> predicate) => mediator.Broadcast(this, message, predicate);

    private const float k_radius = 5.0f; // 定义附近的判定半径为 5 米

    // 核心过滤逻辑：返回一个 Lambda 表达式（委托），用于判断目标（target）是否在 5 米范围内
    private Func<Agent, bool> IsNearby =>
        target => Vector3.Distance(transform.position, target.transform.position) <= k_radius; 

    // 实现 IVisitable 接口的核心方法：接受消息，并让消息（访问者）访问自己
    public void Accept(IVisitor message) => message.Visit(this);

    // 对外暴露的规划接口：接收一个目标（Goal），并交给 GOAP 大脑去规划行动序列
    public void PlanActions(AgentAction goal) => goapSystem.PlanActions(goal);
}

// Agent 的状态枚举：当前分为“激活（Active）”和“休息（Rest）”两种状态
public enum AgentStatus
{
    Active,
    Rest
}