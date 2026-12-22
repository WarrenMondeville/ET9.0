using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine;

namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgRoleInfo :Entity,IAwake,IUILogic
	{

		public DlgRoleInfoViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgRoleInfoViewComponent>();} 

		public Dictionary<int, Scroll_Item_attr> ScrollItemAttrs { get; set; } = new();

		public void RegisterUIEvent()
		{
		 this.RegisterCloseEvent<DlgRoleInfo>(this.View.E_closeButton);
		 this.View.ES_AttributeItem.RegisterEvent(NumericType.Power);
		 this.View.ES_AttributeItem1.RegisterEvent(NumericType.PhysicStrength);
		 this.View.ES_AttributeItem2.RegisterEvent(NumericType.Agile);
		 this.View.ES_AttributeItem3.RegisterEvent(NumericType.Spirit);
		 this.View.E_UpLevelButton.AddListenerAsync(this.OnUpRoleLevelHandler);
		 this.View.E_attrsLoopVerticalScrollRect.AddItemRefreshListener(( transform, index) =>
		 {
			 this.OnAttrbuteItemRefreshHandler(transform,index);
		 });
		 this.View.E_UpLevelButton.AddListenerAsync(this.OnUpRoleLevelHandler);

		 this.View.ES_EquipItem_Head.RegisterEventHandler(EquipPosition.Head);
		 this.View.ES_EquipItem_Clothes.RegisterEventHandler(EquipPosition.Clothes);
		 this.View.ES_EquipItem_Shoes.RegisterEventHandler(EquipPosition.Shoes);
		 this.View.ES_EquipItem_Ring.RegisterEventHandler(EquipPosition.Ring);
		 this.View.ES_EquipItem_Weapon.RegisterEventHandler(EquipPosition.Weapon);
		 this.View.ES_EquipItem_Shield.RegisterEventHandler(EquipPosition.Shield);

		 RedDotHelper.AddRedDotNodeView(this.Root(),"UpLevelButton",this.View.E_UpLevelButton.gameObject,Vector3.one,Vector3.zero);
		 RedDotHelper.AddRedDotNodeView(this.Root(),"AddAttribute",this.View.E_attributePointText.gameObject,Vector3.one,Vector3.zero);
		}

		public void OnUnLoadWindow()
		{
			RedDotMonoView redDotMonoView = this.View.E_UpLevelButton.GetComponent<RedDotMonoView>();
			RedDotHelper.RemoveRedDotView(this.Root(),"UpLevelButton",out redDotMonoView);

			redDotMonoView = this.View.E_attributePointText.GetComponent<RedDotMonoView>();
			RedDotHelper.RemoveRedDotView(this.Root(),"AddAttribute",out redDotMonoView);
		}

		public void ShowWindow(Entity contextData = null)
		{
			this.Refresh();
			this.RefreshEquipshowItems().NoContext();
		}

		public async ETTask RefreshEquipshowItems()
		{
			await this.View.ES_EquipItem_Head.RefreshShowItem(EquipPosition.Head);
			await this.View.ES_EquipItem_Clothes.RefreshShowItem(EquipPosition.Clothes);
			await this.View.ES_EquipItem_Shoes.RefreshShowItem(EquipPosition.Shoes);
			await this.View.ES_EquipItem_Ring.RefreshShowItem(EquipPosition.Ring);
			await this.View.ES_EquipItem_Weapon.RefreshShowItem(EquipPosition.Weapon);
			await this.View.ES_EquipItem_Shield.RefreshShowItem(EquipPosition.Shield);
		}

		public void Refresh()
		{
			NumericComponent numericComponent = UnitHelper.GetMyUnitNumericComponent(CurrentScenesComponent.CurrentScene(this.Root()));
			this.View.E_powerText.text = $"战力值: {numericComponent.GetAsLong(NumericType.CombatEffectiveness).ToString()}";
			this.View.E_attributePointText.text = numericComponent.GetAsInt(NumericType.AttributePoint).ToString();

			this.View.ES_AttributeItem.Refresh($"力量: {numericComponent.GetAsLong(NumericType.Power).ToString()}");
			this.View.ES_AttributeItem1.Refresh($"体力: {numericComponent.GetAsLong(NumericType.PhysicStrength).ToString()}");
			this.View.ES_AttributeItem2.Refresh($"敏捷: {numericComponent.GetAsLong(NumericType.Agile).ToString()}");
			this.View.ES_AttributeItem3.Refresh($"精神: {numericComponent.GetAsLong(NumericType.Spirit).ToString()}");

			//刷新属性
			int count = PlayerNumericConfigCategory.Instance.GetShowConfigCount();
			this.ScrollItemAttrs = this.AddUIScrollItems(this.ScrollItemAttrs, count);
			this.View.E_attrsLoopVerticalScrollRect.SetVisible(true,count);
		}

		public void OnAttrbuteItemRefreshHandler(Transform transform, int index)
		{
			Scroll_Item_attr scrollItemAttr = this.ScrollItemAttrs[index].BindTrans(transform);
			PlayerNumericConfig config = PlayerNumericConfigCategory.Instance.GetConfigByIndex(index);
			var value = config.isPercent == 0?
					UnitHelper.GetMyUnitNumericComponent(CurrentScenesComponent.CurrentScene(this.Root())).GetAsLong(config.Id).ToString() :
					UnitHelper.GetMyUnitNumericComponent(CurrentScenesComponent.CurrentScene(this.Root())).GetAsLong(config.Id) + "%";
			scrollItemAttr.E_attrdesText.text = config.Name + ":" + value;

		}

		public async ETTask OnUpRoleLevelHandler()
		{
			await NumericHelper.RequestUpRoleLevel(this.Root());
		}
	}
}
