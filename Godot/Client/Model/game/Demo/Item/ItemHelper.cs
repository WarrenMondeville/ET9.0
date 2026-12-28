using System;

namespace Lemon.Client
{
    public static class ItemHelper
    {
        public static void AddItem(Scene zoneScene, ItemInfo itemInfo, ItemContainerType itemContainerType)
        {
            if (itemContainerType == ItemContainerType.Bag)
            {
                var bagNode = zoneScene.GetNode<BagNode>();
                var item = bagNode.AddChildWithId<Item,int>( itemInfo.ItemUid ,itemInfo.ItemConfigId);
                item?.FromMessage(itemInfo);
                
                zoneScene.GetNode<BagNode>().AddItem(item);
            }else if (itemContainerType == ItemContainerType.Equip)
            {
                var equipNode = zoneScene.GetNode<EquipmentsNode>();
                var item = equipNode.AddChildWithId<Item,int>( itemInfo.ItemUid ,itemInfo.ItemConfigId);
                item?.FromMessage(itemInfo);
                zoneScene.GetNode<EquipmentsNode>().AddEquipItem(item);
            }
        }

        public static void RemoveItemById(Scene zoneScene, long itemInfoItemUid, ItemContainerType messageContainerType)
        {
            Item item = GetItem(zoneScene, itemInfoItemUid, messageContainerType);
            if (messageContainerType== ItemContainerType.Bag)
            {
                zoneScene.GetNode<BagNode>().RemoveItem(item);
            }else if (messageContainerType==ItemContainerType.Equip)
            {
                zoneScene.GetNode<EquipmentsNode>().UnEquipItem(item);
            }
        }

        public static void Clear(Scene zoneScene, ItemContainerType type)
        {
            if (type==ItemContainerType.Bag)
            {
                zoneScene?.GetNode<BagNode>()?.Clear();
            }
            else if (type == ItemContainerType.Equip)
            {
                zoneScene?.GetNode<EquipmentsNode>()?.Clear();
            }
        }

        public static Item GetItem(Scene zoneScene, long itemId, ItemContainerType messageContainerType)
        {
            Item item = null;
            if (messageContainerType== ItemContainerType.Bag)
            {
                item = zoneScene.GetNode<BagNode>().GetItemById(itemId);
            }else if (messageContainerType==ItemContainerType.Equip)
            {
                item = zoneScene.GetNode<EquipmentsNode>().GetItemById(itemId);
            }
            return item;
        }
    }
}