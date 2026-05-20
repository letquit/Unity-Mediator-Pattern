using UnityEngine;

// Payload<TData>：抽象的“有效载荷”基类
// 它既是一个泛型的数据容器，又是一个具体的访问者（IVisitor）
public abstract class Payload<TData> : IVisitor
{
    // 抽象属性：强制子类必须实现具体的“内容”存取逻辑
    public abstract TData Content { get; set; }
    
    // 抽象方法：强制子类必须实现具体的“访问”逻辑
    // 当访问者“访问”一个可访问对象（IVisitable）时，具体要执行什么操作
    public abstract void Visit<T>(T visitable) where T : Component, IVisitable;
}

// MessagePayload：具体的“消息载荷”类，继承自 Payload，并指定泛型 TData 为 string（字符串消息）
public class MessagePayload : Payload<string>
{
    public Agent Source { get; set; } // 消息的发送者（Agent 是你项目中的角色基类）
    public override string Content { get; set; } // 重写基类属性，存储具体的消息文本内容
    
    // 私有构造函数：核心防御！禁止外界通过 new MessagePayload() 直接创建对象
    // 强制要求外界必须使用下方的 Builder 建造者来生成实例，保证数据初始化的完整与安全
    private MessagePayload() {}
    
    // 重写 Visit 方法：定义当这条消息“访问”到某个组件时，具体要做什么
    public override void Visit<T>(T visitable)
    {
        // 打印调试日志，展示是谁（Source）向谁（visitable）发送了什么消息（Content）
        Debug.Log($"{visitable.name} received message from {Source.name} : {Content}");
        // 在这里可以扩展执行具体的业务逻辑，比如触发对话、造成伤害等
    }

    // Builder：嵌套的建造者类，用于优雅、安全地构建 MessagePayload 对象
    public class Builder
    {
        private readonly MessagePayload payload = new MessagePayload(); // 内部持有一个待构建的 Payload 实例

        // 建造者的构造函数：强制要求传入消息的发送者（Agent）
        public Builder(Agent source) => payload.Source = source;

        // 链式调用方法：设置消息内容，并返回建造者自身（this），方便连续调用
        public Builder WithContent(string content)
        {
            payload.Content = content;
            return this;
        }
        
        // 最终构建方法：返回构建完成的 MessagePayload 实例
        public MessagePayload Build() => payload;
    }
}