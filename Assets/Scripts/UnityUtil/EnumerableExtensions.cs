using System;
using System.Collections.Generic; // 引入泛型集合接口 IEnumerable<T>
using Unity.VisualScripting; // （注：这段代码逻辑上其实不需要引入 VisualScripting，可能是复制时自带的）

namespace UnityUtil
{
    // 静态类：C# 规定扩展方法必须定义在静态类中
    public static class EnumerableExtensions
    {
        // 扩展方法：为所有实现了 IEnumerable<T> 接口的集合（如 List、数组）添加 ForEach 功能
        // <T> 是泛型，代表集合里装的是什么类型的数据
        // this IEnumerable<T> sequence 中的 this 关键字是核心，它告诉编译器这个方法要“扩展”谁
        // Action<T> action 是一个委托（可以理解为一段可传递的代码/函数），用来定义对集合里的每个元素做什么操作
        public static void ForEach<T>(this IEnumerable<T> sequence, Action<T> action)
        {
            // 使用传统的 foreach 循环遍历传入的集合
            foreach (var item in sequence)
            {
                // 对集合中的每一个元素（item），执行传入的动作（action）
                action(item);
            }
        }
    }
}