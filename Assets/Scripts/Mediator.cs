using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityUtil; // 引入你之前封装的 ForEach 扩展方法工具库

// 抽象中介者基类：使用泛型 T，并约束 T 必须同时是 Unity 的 Component 且实现 IVisitable 接口
public abstract class Mediator<T> : MonoBehaviour where T : Component, IVisitable
{
    // 内部维护一个受保护的实体（同事）列表，用于存储所有注册到该中介者的对象
    private readonly List<T> entities = new List<T>();

    // 注册方法：将某个实体加入中介者的管理列表
    public void Register(T entity)
    {
        // 防御性编程：防止同一个实体被重复添加
        if (!entities.Contains(entity))
        {
            entities.Add(entity);
            OnRegistered(entity); // 触发注册成功的钩子方法，供子类重写扩展逻辑
        }
    }

    // 虚拟钩子方法：当实体注册成功时触发，默认为空操作（noop），子类可按需重写
    protected virtual void OnRegistered(T entity)
    {
        // noop
    }

    // 注销方法：将某个实体从中介者的管理列表中移除
    public void Deregister(T entity)
    {
        if (entities.Contains(entity))
        {
            entities.Remove(entity);
            OnDeregistered(entity); // 触发注销成功的钩子方法
        }
    }
    
    // 虚拟钩子方法：当实体注销成功时触发，默认为空操作，子类可按需重写
    protected virtual void OnDeregistered(T entity)
    {
        // noop
    }

    // 点对点消息传递：从源实体向指定的目标实体发送消息
    public void Message(T source, T target, IVisitor message)
    {
        // 使用 LINQ 的 FirstOrDefault 在列表中精准查找目标实体
        // 如果找到了，就调用它的 Accept 方法，将消息（访问者）传递给它
        entities.FirstOrDefault(entity => entity.Equals(target))?.Accept(message);
    }

    // 广播消息：向满足特定条件的多个实体发送消息
    public void Broadcast(T source, IVisitor message, Func<T, bool> predicate = null)
    {
        // 使用 LINQ 对实体列表进行高级过滤：
        entities.Where(target =>
                // 1. 不能发给自己（source != target）
                source != target && 
                // 2. 满足外部传入的自定义过滤条件（如：只发给活着的敌人）
                SenderConditionMet(target, predicate) && 
                // 3. 满足中介者内部定义的固有过滤条件（由子类实现，如：只发给同一阵营的单位）
                MediatorConditionMet(target))
            // 过滤完成后，调用你封装的 ForEach 扩展方法，将消息批量投递给所有符合条件的目标
            .ForEach(target => target.Accept(message));
    }

    // 外部条件判断工具：如果外部没有传入过滤条件（predicate 为 null），则默认通过
    private bool SenderConditionMet(T target, Func<T, bool> predicate) => predicate == null || predicate(target);
    
    // 抽象方法：强制子类（具体的中介者）必须实现内部的固有过滤逻辑
    protected abstract bool MediatorConditionMet(T target);
}