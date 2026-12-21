using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
	[FriendOf(typeof(DlgRoleInfo))]
	public static  class DlgRoleInfoSystem
	{

		public static void RegisterUIEvent(this DlgRoleInfo self)
		{
		 self.RegisterCloseEvent<DlgRoleInfo>(self.View.E_closeButton);
		 self.View.ES_AttributeItem.RegisterEvent(NumericType.Power);
		 self.View.ES_AttributeItem1.RegisterEvent(NumericType.PhysicStrength);
		 self.View.ES_AttributeItem2.RegisterEvent(NumericType.Agile);
		 self.View.ES_AttributeItem3.RegisterEvent(NumericType.Spirit);
		 self.View.E_UpLevelButton.AddListenerAsync(self.OnUpRoleLevelHandler);
		 self.View.E_attrsLoopVerticalScrollRect.AddItemRefreshListener(( transform, index) =>
		 {
			 self.OnAttrbuteItemRefreshHandler(transform,index);
		 });
		 self.View.E_UpLevelButton.AddListenerAsync(self.OnUpRoleLevelHandler);
		 
		 self.View.ES_EquipItem_Head.RegisterEventHandler(EquipPosition.Head);
		 self.View.ES_EquipItem_Clothes.RegisterEventHandler(EquipPosition.Clothes);
		 self.View.ES_EquipItem_Shoes.RegisterEventHandler(EquipPosition.Shoes);
		 self.View.ES_EquipItem_Ring.RegisterEventHandler(EquipPosition.Ring);
		 self.View.ES_EquipItem_Weapon.RegisterEventHandler(EquipPosition.Weapon);
		 self.View.ES_EquipItem_Shield.RegisterEventHandler(EquipPosition.Shield);
		 
		 RedDotHelper.AddRedDotNodeView(self.Root(),"UpLevelButton",self.View.E_UpLevelButton.gameObject,Vector3.one,Vector3.zero);
		 RedDotHelper.AddRedDotNodeView(self.Root(),"AddAttribute",self.View.E_attributePointText.gameObject,Vector3.one,Vector3.zero);
		}

		public static void OnUnLoadWindow(this DlgRoleInfo self)
		{
			RedDotMonoView redDotMonoView = self.View.E_UpLevelButton.GetComponent<RedDotMonoView>();
			RedDotHelper.RemoveRedDotView(self.Root(),"UpLevelButton",out redDotMonoView);
			
			redDotMonoView = self.View.E_attributePointText.GetComponent<RedDotMonoView>();
			RedDotHelper.RemoveRedDotView(self.Root(),"AddAttribute",out redDotMonoView);
		}
		public static void ShowWindow(this DlgRoleInfo self, Entity contextData = null)
		{
			self.Refresh();
			self.RefreshEquipshowItems().NoContext();
		}

		public static async ETTask RefreshEquipshowItems(this DlgRoleInfo self)
		{
			await self.View.ES_EquipItem_Head.RefreshShowItem(EquipPosition.Head);
			await self.View.ES_EquipItem_Clothes.RefreshShowItem(EquipPosition.Clothes);
			await self.View.ES_EquipItem_Shoes.RefreshShowItem(EquipPosition.Shoes);
			await self.View.ES_EquipItem_Ring.RefreshShowItem(EquipPosition.Ring);
			await self.View.ES_EquipItem_Weapon.RefreshShowItem(EquipPosition.Weapon);
			await self.View.ES_EquipItem_Shield.RefreshShowItem(EquipPosition.Shield);
		}

		public static void Refresh(this DlgRoleInfo self)
		{
			NumericComponent numericComponent = UnitHelper.GetMyUnitNumericComponent(self.Root().CurrentScene());
			self.View.E_powerText.text = $"战力值: {numericComponent.GetAsLong(NumericType.CombatEffectiveness).ToString()}";
			self.View.E_attributePointText.text = numericComponent.GetAsInt(NumericType.AttributePoint).ToString();
			
			self.View.ES_AttributeItem.Refresh($"力量: {numericComponent.GetAsLong(NumericType.Power).ToString()}");
			self.View.ES_AttributeItem1.Refresh($"体力: {numericComponent.GetAsLong(NumericType.PhysicStrength).ToString()}");
			self.View.ES_AttributeItem2.Refresh($"敏捷: {numericComponent.GetAsLong(NumericType.Agile).ToString()}");
			self.View.ES_AttributeItem3.Refresh($"精神: {numericComponent.GetAsLong(NumericType.Spirit).ToString()}");
			
			//刷新属性
			int count = PlayerNumericConfigCategory.Instance.GetShowConfigCount();
			self.ScrollItemAttrs = self.AddUIScrollItems(self.ScrollItemAttrs, count);
			self.View.E_attrsLoopVerticalScrollRect.SetVisible(true,count);
		}

		public static void OnAttrbuteItemRefreshHandler(this DlgRoleInfo self, Transform transform, int index)
		{
			Scroll_Item_attr scrollItemAttr = self.ScrollItemAttrs[index].BindTrans(transform);
			PlayerNumericConfig config = PlayerNumericConfigCategory.Instance.GetConfigByIndex(index);
			var value = config.isPercent == 0?
					UnitHelper.GetMyUnitNumericComponent(self.Root().CurrentScene()).GetAsLong(config.Id).ToString() :
					UnitHelper.GetMyUnitNumericComponent(self.Root().CurrentScene()).GetAsLong(config.Id) + "%";
			scrollItemAttr.E_attrdesText.text = config.Name + ":" + value;

		}

		public static async  ETTask OnUpRoleLevelHandler(this DlgRoleInfo self)
		{
			await NumericHelper.RequestUpRoleLevel(self.Root());
		}
	}
}
