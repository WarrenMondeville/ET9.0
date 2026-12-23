using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace ET.ClientTests
{
    /// <summary>
    /// 测试用反射工具：把"按程序集全量枚举"这类断言从用例里抽出来，
    /// 让每个用例只关心业务不变量。
    ///
    /// 与服务端 <c>Source/Tests/Infrastructure/EtTestReflection.cs</c> 的差别只有一个：
    /// 这里枚举的是<b>客户端</b>构建出来的 ET.Model（AssemblyName 与服务端相同，但是另一份 DLL）。
    /// </summary>
    public static class ClientTestReflection
    {
        /// <summary>被测的客户端 Model 程序集（ET.Model）。</summary>
        public static Assembly ClientModelAssembly => typeof (Entry).Assembly;

        /// <summary>被测的客户端 View 程序集（ET.View）。</summary>
        public static Assembly ClientViewAssembly => typeof (ET.Client.UIComponent).Assembly;

        /// <summary>所有带 [Config] 的配置表 Category 类型（按名字排序，失败信息稳定）。</summary>
        public static List<Type> ConfigCategoryTypes()
        {
            List<Type> result = new();
            foreach (Type type in ClientModelAssembly.GetTypes())
            {
                if (type.IsAbstract || type.IsInterface || type.IsGenericTypeDefinition)
                {
                    continue;
                }

                if (type.GetCustomAttributes(typeof (ConfigAttribute), true).Length > 0)
                {
                    result.Add(type);
                }
            }

            result.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
            return result;
        }

        /// <summary>取 <c>Singleton&lt;T&gt;.Instance</c>（配置表都是 Singleton）。</summary>
        public static object GetSingletonInstance(Type singletonType)
        {
            for (Type type = singletonType; type != null; type = type.BaseType)
            {
                if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof (Singleton<>))
                {
                    continue;
                }

                PropertyInfo property = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
                return property?.GetValue(null);
            }

            return null;
        }

        /// <summary>调用配置表 Category 的 <c>GetAll()</c>，返回 Id → 行。</summary>
        public static IDictionary GetRows(object category)
        {
            MethodInfo method = category.GetType().GetMethod("GetAll", BindingFlags.Public | BindingFlags.Instance);
            if (method == null)
            {
                throw new InvalidOperationException($"{category.GetType().Name} 没有 GetAll()，配置表模板变了？");
            }

            return (IDictionary) method.Invoke(category, null);
        }

        /// <summary>所有具体的 IMessage 实现（客户端协议报文）。</summary>
        public static List<Type> MessageTypes()
        {
            List<Type> result = new();
            foreach (Type type in ClientModelAssembly.GetTypes())
            {
                if (type.IsAbstract || type.IsInterface || type.IsGenericTypeDefinition)
                {
                    continue;
                }

                if (typeof (IMessage).IsAssignableFrom(type))
                {
                    result.Add(type);
                }
            }

            result.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
            return result;
        }

        /// <summary>所有 [Message] 标注（协议号）。</summary>
        public static List<(Type Type, MessageAttribute Attribute)> MessageAttributes()
        {
            List<(Type Type, MessageAttribute Attribute)> result = new();
            foreach (Type type in ClientModelAssembly.GetTypes())
            {
                if (type.IsAbstract || type.IsInterface || type.IsGenericTypeDefinition)
                {
                    continue;
                }

                object[] attributes = type.GetCustomAttributes(typeof (MessageAttribute), true);
                if (attributes.Length == 0)
                {
                    continue;
                }

                result.Add((type, (MessageAttribute) attributes[0]));
            }

            result.Sort((a, b) => string.CompareOrdinal(a.Type.Name, b.Type.Name));
            return result;
        }

        /// <summary>View 程序集里所有 <c>Scroll_Item_*</c>（列表 cell 的纯数据绑定层）。</summary>
        public static List<Type> ScrollItemTypes()
        {
            List<Type> result = new();
            foreach (Type type in ClientViewAssembly.GetTypes())
            {
                if (type.IsAbstract || type.IsInterface || type.IsGenericTypeDefinition)
                {
                    continue;
                }

                if (type.Name.StartsWith("Scroll_Item_", StringComparison.Ordinal) && typeof (Entity).IsAssignableFrom(type))
                {
                    result.Add(type);
                }
            }

            result.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
            return result;
        }
    }
}
