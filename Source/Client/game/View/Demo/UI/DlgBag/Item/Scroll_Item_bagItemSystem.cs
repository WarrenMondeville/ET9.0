namespace ET.Client
{
    public static class Scroll_Item_bagItemSystem
    {
        public static void Refresh(this Scroll_Item_bagItem self, long id)
        {
            Item item = self.Root().GetComponent<BagComponent>().GetItemById(id);
            self.E_IconImage.overrideSprite = IconHelper.LoadIconSprite("Icons", item.Config.Icon);
            self.E_QualityImage.color = item.ItemQulityColor();
            self.E_QualityButton.AddListenerWithId(self.OnShowItemEntryPopUpHandler,id);
        }

        public static void OnShowItemEntryPopUpHandler(this Scroll_Item_bagItem self, long id)
        {
            self.Root().GetComponent<UIComponent>().ShowWindow(WindowID.WindowID_ItemProp);
            Item item = self.Root().GetComponent<BagComponent>().GetItemById(id);
            self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgItemProp>().RefreshInfo(item,ItemContainerType.Bag);
        }
    }
}