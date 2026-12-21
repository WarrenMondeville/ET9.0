using UnityEngine;

namespace ET.Client
{
    [FriendOf(typeof(ET.Item))]
    public static class ItemViewHelper
    {
        public static Color ItemQulityColor(this Item item)
        {
            ItemQuality quality = (ItemQuality)item.Quality;
            switch (quality)
            {
                case ItemQuality.General:
                    return Color.white;
                case ItemQuality.Good:
                    return Color.green;
                case ItemQuality.Excellent:
                    return Color.blue;
                case ItemQuality.Epic:
                    return Color.magenta;
                case ItemQuality.Legend:
                    return Color.yellow;
            }

            return Color.black;
        }
    }
}