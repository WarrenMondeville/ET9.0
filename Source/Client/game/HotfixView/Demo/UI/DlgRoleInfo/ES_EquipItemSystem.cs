using UnityEngine;

namespace ET.Client
{
    public static class ES_EquipItemSystem
    {
        public static void RegisterEventHandler(this ES_EquipItem self, EquipPosition pos)
        {
            self.E_QualityButton.AddListenerWithParam(self.OnSelectedHandler, pos);
        }

        public static void OnSelectedHandler(this ES_EquipItem self, EquipPosition pos)
        {
            Item item = self.Root().GetComponent<EquipmentsComponent>().GetEquipItemByPosition(pos);
            if (item == null)
            {
                return;
            }
            self.Root().GetComponent<UIComponent>().ShowWindow(WindowID.WindowID_ItemProp);
            self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgItemProp>().RefreshInfo(item,ItemContainerType.Equip);
            
        }

        public static void RefreshShowItem(this ES_EquipItem self, EquipPosition pos)
        {
            Item item = self.Root().GetComponent<EquipmentsComponent>().GetEquipItemByPosition(pos);
            if (item != null)
            {
                self.E_IconImage.overrideSprite = IconHelper.LoadIconSprite("Icons", item.Config.Icon);
                self.E_QualityImage.color = item.ItemQulityColor();
            }
            else
            {
                self.E_IconImage.sprite = null;
                self.E_IconImage.overrideSprite = null;
                self.E_QualityImage.color = Color.gray;
            }
        }
        
        public static void RefreshShowItem(this ES_EquipItem self, int id)
        {
            var item = ItemConfigCategory.Instance.Get(id);
            if (item != null)
            {
                self.E_IconImage.overrideSprite = IconHelper.LoadIconSprite("Icons", item.Icon);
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