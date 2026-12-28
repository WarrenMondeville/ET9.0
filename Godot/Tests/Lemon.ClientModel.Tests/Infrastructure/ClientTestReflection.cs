using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Lemon.ClientTests
{
    public static class ClientTestReflection
    {
        public static Assembly ClientModelAssembly => typeof (Entry).Assembly;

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

        public static IDictionary GetRows(object category)
        {
            MethodInfo method = category.GetType().GetMethod("GetAll", BindingFlags.Public | BindingFlags.Instance);
            if (method == null)
            {
                throw new InvalidOperationException($"{category.GetType().Name} 没有 GetAll()，配置表模板变了？");
            }
            return (IDictionary)method.Invoke(category, null);
        }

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
                result.Add((type, (MessageAttribute)attributes[0]));
            }
            result.Sort((a, b) => string.CompareOrdinal(a.Type.Name, b.Type.Name));
            return result;
        }
    }
}
