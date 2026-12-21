using System.Collections.Generic;

namespace ET.Client
{
    public static class EUIModelViewHelper
    {
        public static Dictionary<int, T> AddUIScrollItems<K,T>(this K self, Dictionary<int, T> dictionary, int count) where K : Entity,IUILogic  where T : Entity,IAwake,IUIScrollItem
        {
            if (dictionary == null)
            {
                dictionary = new Dictionary<int, T>();
            }
            
            if (count <= 0)
            {
                return dictionary;
            }
            
            foreach (var item in dictionary)
            {
                item.Value.Dispose();
            }
            dictionary.Clear();
            for (int i = 0; i <= count; i++)
            {
                T itemServer = self.AddChild<T>(true);
                dictionary.Add(i , itemServer);
            }
            return dictionary;
        }
    }
}