using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgRoleInfo : Entity, IUILogic
    {
        public DlgRoleInfoViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgRoleInfoViewComponent>();
        public ES_AttributeItem AttributeItem0 { get; private set; }
        public ES_AttributeItem AttributeItem1 { get; private set; }
        public ES_AttributeItem AttributeItem2 { get; private set; }
        public ES_AttributeItem AttributeItem3 { get; private set; }
        public ES_EquipItem EquipHead { get; private set; }
        public ES_EquipItem EquipClothes { get; private set; }
        public ES_EquipItem EquipShoes { get; private set; }
        public ES_EquipItem EquipRing { get; private set; }
        public ES_EquipItem EquipWeapon { get; private set; }
        public ES_EquipItem EquipShield { get; private set; }

        public void RegisterUIEvent()
        {
            this.RegisterCloseEvent<DlgRoleInfo>(this.View.CloseButton);
            this.AttributeItem0 = this.AddChild<ES_AttributeItem, Control>(this.View.AttributeItem0);
            this.AttributeItem1 = this.AddChild<ES_AttributeItem, Control>(this.View.AttributeItem1);
            this.AttributeItem2 = this.AddChild<ES_AttributeItem, Control>(this.View.AttributeItem2);
            this.AttributeItem3 = this.AddChild<ES_AttributeItem, Control>(this.View.AttributeItem3);
            this.AttributeItem0.RegisterEvent(NumericType.Power);
            this.AttributeItem1.RegisterEvent(NumericType.PhysicStrength);
            this.AttributeItem2.RegisterEvent(NumericType.Agile);
            this.AttributeItem3.RegisterEvent(NumericType.Spirit);

            this.EquipHead = this.AddChild<ES_EquipItem, Control>(this.View.EquipItemHead);
            this.EquipClothes = this.AddChild<ES_EquipItem, Control>(this.View.EquipItemClothes);
            this.EquipShoes = this.AddChild<ES_EquipItem, Control>(this.View.EquipItemShoes);
            this.EquipRing = this.AddChild<ES_EquipItem, Control>(this.View.EquipItemRing);
            this.EquipWeapon = this.AddChild<ES_EquipItem, Control>(this.View.EquipItemWeapon);
            this.EquipShield = this.AddChild<ES_EquipItem, Control>(this.View.EquipItemShield);
            this.EquipHead.RegisterEventHandler(EquipPosition.Head);
            this.EquipClothes.RegisterEventHandler(EquipPosition.Clothes);
            this.EquipShoes.RegisterEventHandler(EquipPosition.Shoes);
            this.EquipRing.RegisterEventHandler(EquipPosition.Ring);
            this.EquipWeapon.RegisterEventHandler(EquipPosition.Weapon);
            this.EquipShield.RegisterEventHandler(EquipPosition.Shield);

            this.View.UpLevelButton.AddListenerAsync(this.OnUpRoleLevelHandler);
            this.View.AttrsList.Configure("res://Assets/UI/Items/Item_attr.tscn", minWidth: 400, minHeight: 32);
            this.View.AttrsList.AddItemRefreshListener(this.OnAttrbuteItemRefreshHandler);

            RedDotHelper.AddRedDotNodeView(this.Root(), "UpLevelButton", this.View.UpLevelButton, false);
            RedDotHelper.AddRedDotNodeView(this.Root(), "AddAttribute", this.View.AttributePointText, false);
        }

        public void OnUnLoadWindow()
        {
            RedDotHelper.RemoveRedDotView(this.Root(), "UpLevelButton");
            RedDotHelper.RemoveRedDotView(this.Root(), "AddAttribute");
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.Refresh();
            this.RefreshEquipshowItems().NoContext();
        }

        public async ETTask RefreshEquipshowItems()
        {
            await this.EquipHead.RefreshShowItem(EquipPosition.Head);
            await this.EquipClothes.RefreshShowItem(EquipPosition.Clothes);
            await this.EquipShoes.RefreshShowItem(EquipPosition.Shoes);
            await this.EquipRing.RefreshShowItem(EquipPosition.Ring);
            await this.EquipWeapon.RefreshShowItem(EquipPosition.Weapon);
            await this.EquipShield.RefreshShowItem(EquipPosition.Shield);
        }

        public void Refresh()
        {
            Scene currentScene = CurrentScenesComponent.CurrentScene(this.Root());
            NumericComponent numericComponent = UnitHelper.GetMyUnitNumericComponent(currentScene);
            if (numericComponent == null)
            {
                Log.Warning("DlgRoleInfo refresh skipped: my unit numeric not ready");
                return;
            }
            this.View.PowerText.SetText($"战力值: {numericComponent.GetAsLong(NumericType.CombatEffectiveness)}");
            this.View.AttributePointText.SetText(numericComponent.GetAsInt(NumericType.AttributePoint).ToString());

            this.AttributeItem0.Refresh($"力量: {numericComponent.GetAsLong(NumericType.Power)}");
            this.AttributeItem1.Refresh($"体力: {numericComponent.GetAsLong(NumericType.PhysicStrength)}");
            this.AttributeItem2.Refresh($"敏捷: {numericComponent.GetAsLong(NumericType.Agile)}");
            this.AttributeItem3.Refresh($"精神: {numericComponent.GetAsLong(NumericType.Spirit)}");

            int count = PlayerNumericConfigCategory.Instance.GetShowConfigCount();
            this.View.AttrsList.SetVisible(true, count);
        }

        public void OnAttrbuteItemRefreshHandler(Control item, int index)
        {
            PlayerNumericConfig config = PlayerNumericConfigCategory.Instance.GetConfigByIndex(index);
            NumericComponent numericComponent = UnitHelper.GetMyUnitNumericComponent(CurrentScenesComponent.CurrentScene(this.Root()));
            if (config == null || numericComponent == null)
            {
                return;
            }
            string value = numericComponent.GetAsLong(config.Id) + (config.isPercent == 0 ? "" : "%");
            item.Find<Label>("E_attrdes")?.SetText($"{config.Name}:{value}");
        }

        public async ETTask OnUpRoleLevelHandler()
        {
            await NumericHelper.RequestUpRoleLevel(this.Root());
            this.Refresh();
        }
    }
}
