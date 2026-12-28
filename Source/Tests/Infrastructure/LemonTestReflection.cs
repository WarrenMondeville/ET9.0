using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Lemon.Tests.Infrastructure
{
    /// <summary>
    /// 测试用的反射工具：把「按程序集全量枚举」这类断言从用例里抽出来，
    /// 保证每个用例读起来只关心业务不变量。
    /// </summary>
    public static class LemonTestReflection
    {
        /// <summary>被测的服务端 Model 程序集（Lemon.Model，服务端构建）。</summary>
        public static Assembly ServerModelAssembly => typeof (Entry).Assembly;

        /// <summary>所有带 [Config] 的配置表 Category 类型。</summary>
        public static List<Type> ConfigCategoryTypes()
        {
            List<Type> result = new();
            foreach (Type type in ServerModelAssembly.GetTypes())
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

        /// <summary>所有具体的 IMessage 实现（协议报文）。</summary>
        public static List<Type> MessageTypes()
        {
            List<Type> result = new();
            foreach (Type type in ServerModelAssembly.GetTypes())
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

        /// <summary>类型是否标了 [MemoryPackable]（没标说明不是走线上序列化的报文）。</summary>
        public static bool IsMemoryPackable(Type type)
        {
            return type.GetCustomAttributes(typeof (MemoryPack.MemoryPackableAttribute), true).Length > 0;
        }

        /// <summary>所有 [Message] 标注（协议号）。</summary>
        public static List<(Type Type, MessageAttribute Attribute)> MessageAttributes()
        {
            List<(Type, MessageAttribute)> result = new();
            foreach (Type type in ServerModelAssembly.GetTypes())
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

            return result;
        }
    }
}
