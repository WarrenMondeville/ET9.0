namespace ET.Client
{
    [FriendOf(typeof(Scroll_Item_bagItem))]
    public static class Scroll_Item_bagItemSystem
    {
        public static async ETTask Refresh(this Scroll_Item_bagItem self, long id)
        {
            Item item = self.Root().GetComponent<BagComponent>().GetItemById(id);
            if (item == null)
            {
                Log.Warning($"bag item not found: {id}");
                return;
            }
            self.E_QualityButton.AddListenerAsync(() => { return self.OnShowItemEntryPopUpHandler(id); });
            var sprite = await IconHelper.LoadIconSpriteAsync("Icons", item.Config.Icon);
            if (self.IsDisposed || self.uiTransform == null)
            {
                return;
            }
            self.E_IconImage.overrideSprite = sprite;
            self.E_QualityImage.color = item.ItemQulityColor();
        }

        public static async ETTask OnShowItemEntryPopUpHandler(this Scroll_Item_bagItem self, long id)
        {
            await self.Root().GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_ItemProp);
            Item item = self.Root().GetComponent<BagComponent>().GetItemById(id);
            if (item == null)
            {
                Log.Warning($"bag item not found: {id}");
                return;
            }
            DlgItemProp dlgItemProp = self.Root().GetComponent<UIComponent>().GetDlgLogic<DlgItemProp>();
            if (dlgItemProp == null)
            {
                Log.Error("DlgItemProp is null after ShowWindowAsync");
                return;
            }
            await dlgItemProp.RefreshInfo(item,ItemContainerType.Bag);
        }
    }
}
