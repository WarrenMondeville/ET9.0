using Cysharp.Threading.Tasks;
using System;
using System.Threading.Tasks;

namespace Lemon.Client
{
    public static class ItemApplyHelper
    {
        public static async UniTask<int> SellBagItem(Scene zoneScene, long itemId)
        {
            Item item = ItemHelper.GetItem(zoneScene, itemId, ItemContainerType.Bag);
            if (item==null)
            {
                return ErrorCode.ERR_ItemNotExist;
            }
            M2C_SellItem msg = null;
            try
            {
                msg = await zoneScene.GetNode<ClientSenderNode>().Call(C2M_SellItem.Create().With(__m => { __m.ItemUid = itemId; })) as M2C_SellItem;
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            return msg.Error;
        }

        public static async Task<int> EquipItem(Scene zoneScene, long itemId)
        {
            Item item = ItemHelper.GetItem(zoneScene, itemId, ItemContainerType.Bag);
            if (item==null)
            {
                return ErrorCode.ERR_ItemNotExist;
            }
            M2C_EquipItem msg = null;
            try
            {
                msg = await zoneScene.GetNode<ClientSenderNode>().Call(C2M_EquipItem.Create().With(__m => { __m.ItemUid = itemId; })) as M2C_EquipItem;
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            return msg.Error;
        }

        public static async Task<int> UnEquipItem(Scene zoneScene, long itemId)
        {
            Item item = ItemHelper.GetItem(zoneScene, itemId, ItemContainerType.Equip);
            if (item==null)
            {
                return ErrorCode.ERR_ItemNotExist;
            }
            M2C_UnEquipItem msg = null;
            try
            {
                msg = await zoneScene.GetNode<ClientSenderNode>().Call(C2M_UnEquipItem.Create().With(__m => { __m.EquipPos = item.Config.EquipPosition; })) as M2C_UnEquipItem;
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            return msg.Error;
        }
    }
}