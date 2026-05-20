using System;
using UnityEngine;
using UnityServiceLocator; // 引入全局服务定位器系统

public class Hero : MonoBehaviour
{
    // 之前的属性写法（被注释掉了），这种写法容易让外界直接穿透访问内部数据
    // public HeroStats Stats { get; private set; }
    // public HeroHealth Health { get; private set; }

    // 现在的私有字段写法：将具体的属性模块作为内部组件持有
    private HeroStats stats;
    private HeroHealth health;
    private HeroMediator mediator; // 专门负责 Hero 属性通信的中介者

    private void Awake()
    {
        // 在物体唤醒时，实例化各个独立的属性模块
        stats = new HeroStats();
        health = new HeroHealth();
        
        // 实例化中介者，并将属性模块的引用传给它（让中介者能够读取和修改这些属性）
        // 同时，将这个配置好的中介者注册到全局服务定位器中，方便外界系统（如战斗系统、UI系统）调用
        ServiceLocator.Global.Register(mediator = new HeroMediator(stats, health));
    }
}

// 代码下方的注释非常有见地：
// 任何外部类如果直接访问 Hero 的组件（例如：Hero.Stats.AdjustStats(10)），
// 虽然方便，但违反了“迪米特法则（Law of Demeter，也称最少知识原则）”。
// 迪米特法则建议：一个对象应该对其他对象有最少的了解，不要和“陌生人”说话。

// HeroStats：英雄的基础属性模块（如力量、敏捷、智力等）
public class HeroStats
{
    private int currentStats; // 当前属性值

    // 调整属性的方法
    public void AdjustStats(int changeAmount)
    {
        currentStats += changeAmount;
    }
}

// HeroHealth：英雄的生命值模块
public class HeroHealth
{
    private int health; // 当前生命值

    // 恢复生命值的方法
    public void Heal(int healAmount)
    {
        health += healAmount;
    }
    
    // 承受伤害的方法
    public void TakeDamage(int damageAmount)
    {
        health -= damageAmount;
    }
}