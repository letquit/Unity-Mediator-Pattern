using UnityEngine;

// IVisitor：抽象访问者接口
// 定义了“访问者”必须具备的能力——即“访问”某个对象的方法
public interface IVisitor
{
    // 泛型访问方法：定义一个通用的访问接口
    // <T> 代表泛型，可以适配任何具体的组件类型
    // where T : Component, IVisitable 是泛型约束，它规定了传入的类型 T 必须同时满足两个条件：
    // 1. 必须继承自 Unity 的 Component（确保它是挂载在 GameObject 上的脚本组件）
    // 2. 必须实现 IVisitable 接口（确保它具备“被访问”的资格）
    void Visit<T>(T visitable) where T : Component, IVisitable;
}

// IVisitable：抽象元素（被访问者）接口
// 定义了“被访问者”必须履行的义务——即“接受”访问者的访问
public interface IVisitable
{
    // 接受方法：接收一个访问者对象作为参数
    // 这是访问者模式的核心入口，通常内部会调用 visitor.Visit(this) 把控制权交还给访问者
    void Accept(IVisitor visitor);
}