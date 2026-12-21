using System;

namespace ET.Client
{
    public static class ItemHelper
    {
        public static void AddItem(Scene zoneScene, ItemInfo itemInfo, ItemContainerType itemContainerType)
        {
            if (itemContainerType == ItemContainerType.Bag)
            {
                var bagComponent = zoneScene.GetComponent<BagComponent>();
                var item = bagComponent.AddChildWithId<Item,int>( itemInfo.ItemUid ,itemInfo.ItemConfigId);
                item?.FromMessage(itemInfo);
                
                zoneScene.GetComponent<BagComponent>().AddItem(item);
            }else if (itemContainerType == ItemContainerType.Equip)
            {
                var equipComponent = zoneScene.GetComponent<EquipmentsComponent>();
                var item = equipComponent.AddChildWithId<Item,int>( itemInfo.ItemUid ,itemInfo.ItemConfigId);
                item?.FromMessage(itemInfo);
                zoneScene.GetComponent<EquipmentsComponent>().AddEquipItem(item);
            }
        }

        public static void RemoveItemById(Scene zoneScene, long itemInfoItemUid, ItemContainerType messageContainerType)
        {
            Item item = GetItem(zoneScene, itemInfoItemUid, messageContainerType);
            if (messageContainerType== ItemContainerType.Bag)
            {
                zoneScene.GetComponent<BagComponent>().RemoveItem(item);
            }else if (messageContainerType==ItemContainerType.Equip)
            {
                zoneScene.GetComponent<EquipmentsComponent>().UnEquipItem(item);
            }
        }

        public static void Clear(Scene zoneScene, ItemContainerType type)
        {
            if (type==ItemContainerType.Bag)
            {
                zoneScene?.GetComponent<BagComponent>()?.Clear();
            }
            else if (type == ItemContainerType.Equip)
            {
                zoneScene?.GetComponent<EquipmentsComponent>()?.Clear();
            }
        }

        public static Item GetItem(Scene zoneScene, long itemId, ItemContainerType messageContainerType)
        {
            Item item = null;
            if (messageContainerType== ItemContainerType.Bag)
            {
                item = zoneScene.GetComponent<BagComponent>().GetItemById(itemId);
            }else if (messageContainerType==ItemContainerType.Equip)
            {
                item = zoneScene.GetComponent<EquipmentsComponent>().GetItemById(itemId);
            }
            return item;
        }
    }
}