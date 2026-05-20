using UnityEngine;

// AgentMotor：智能体（Agent）的运动驱动组件
public class AgentMotor : MonoBehaviour
{
    // Move 方法：接收来自 AI 决策层的指令，并驱动物体移动
    // update：目前是一个通用的 object 类型。后续通常会替换为具体的 AI 规划结果、目标位置或动作指令
    public void Move(object update)
    {
        // 目前为空实现。
        // 后续将在这里解析传入的 update 指令，并调用 Unity 的物理系统（如 Rigidbody）来改变物体的位置。
    }
}