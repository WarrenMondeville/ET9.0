using UnityEngine;

namespace ET.Client
{
    public static class ES_EquipItemSystem
    {
        public static void RegisterEventHandler(this ES_EquipItem self, EquipPosition pos)
        {
            self.E_QualityButton.AddListenerAsync(() => { return self.OnSelectedHandler(pos); });
        }

        public static async ETTask OnSelectedHandler(this ES_EquipItem self, EquipPosition pos)
        {
            Item item = self.Root().GetComponent<EquipmentsComponent>().GetEquipItemByPosition(pos);
            if (item == null)
            {
                return;
            }
            await self.Root().GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_ItemProp);
            DlgItemProp dlgItemProp = self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgItemProp>();
            if (dlgItemProp == null)
            {
                Log.Error("DlgItemProp is null after ShowWindowAsync");
                return;
            }
            await dlgItemProp.RefreshInfo(item,ItemContainerType.Equip);
        }

        public static async ETTask RefreshShowItem(this ES_EquipItem self, EquipPosition pos)
        {
            Item item = self.Root().GetComponent<EquipmentsComponent>().GetEquipItemByPosition(pos);
            if (item != null)
            {
                self.E_IconImage.overrideSprite = await IconHelper.LoadIconSpriteAsync("Icons", item.Config.Icon);
                self.E_QualityImage.color = item.ItemQulityColor();
            }
            else
            {
                self.E_IconImage.sprite = null;
                self.E_IconImage.overrideSprite = null;
                self.E_QualityImage.color = Color.gray;
            }
        }
        
        public static async ETTask RefreshShowItem(this ES_EquipItem self, int id)
        {
            var item = ItemConfigCategory.Instance.Get(id);
            if (item != null)
            {
                self.E_IconImage.overrideSprite = await IconHelper.LoadIconSpriteAsync("Icons", item.Icon);
            }
            else
            {
                self.E_IconImage.sprite = null;
                self.E_IconImage.overrideSprite = null;
                self.E_QualityImage.color = Color.gray;
            }
        }
    }
}
