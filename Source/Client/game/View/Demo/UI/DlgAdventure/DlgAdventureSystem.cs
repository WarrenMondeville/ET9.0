using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace ET.Client
{
	[FriendOf(typeof(DlgAdventure))]
	public static  class DlgAdventureSystem
	{

		public static void RegisterUIEvent(this DlgAdventure self)
		{
			self.RegisterCloseEvent<DlgAdventure>(self.View.E_closeButton);
			self.View.E_LevelLoopVerticalScrollRect.AddItemRefreshListener((Transform t, int i) => { self.OnBattleLevelItemRefresh(t,i);});
		}

		public static void ShowWindow(this DlgAdventure self, Entity contextData = null)
		{
			self.View.E_BgImage.rectTransform.DOScale(Vector3.zero, 0f);
			self.View.E_BgImage.rectTransform.DOScale(Vector3.one, 0.1f).onComplete+=()=>self.Refresh();
		}

		public static void HideWindow(this DlgAdventure self)
		{
			
		}
		public static void Refresh(this DlgAdventure self)
		{
			int count = BattleLevelConfigCategory.Instance.GetAll().Count;
			self.ScrollItemLevels = self.AddUIScrollItems(self.ScrollItemLevels, count);
			self.View.E_LevelLoopVerticalScrollRect.SetVisible(true,count);
		}

		public static void OnBattleLevelItemRefresh(this DlgAdventure self, Transform transform, int index)
		{
			Scroll_Item_Level scrollItemLevel = self.ScrollItemLevels[index].BindTrans(transform);
			BattleLevelConfig config = BattleLevelConfigCategory.Instance.GetConfigByIndex(index);
			Unit unit = UnitHelper.GetMyUnitFromCurrentScene(self.Root().CurrentScene());

			int unitLevel = unit.GetComponent<NumericComponent>().GetAsInt(NumericType.Level);
			bool isInAdventrue = unit.GetComponent<NumericComponent>().GetAsInt(NumericType.AdventureState) != 0;
			if (unitLevel>=config.MinEnterLevel&&unitLevel<config.MaxEnterLevel)
			{
				scrollItemLevel.E_LevelStateText.text = isInAdventrue? "战斗中" : "前往";
			}
			else
			{
				scrollItemLevel.E_LevelStateText.text = "未开启";
			}

			
			scrollItemLevel.E_LevelNameText.text = config.Name;
			scrollItemLevel.E_LevelDesText.text = $"Lv.{config.MinEnterLevel}--Lv.{config.MaxEnterLevel}";
			scrollItemLevel.E_EnterButton.AddListenerAsync(() => { return self.OnStartGameLevelClickHandler(config.Id);});
		}
		
		public static async  ETTask OnStartGameLevelClickHandler(this DlgAdventure self,int levelId)
		{
			try
			{
				int errorCode = await AdventureHelper.RequestStartGameLevel(self.Root(),levelId);
				if (errorCode!=ErrorCode.ERR_Success)
				{
					return;
				}
				//self.Refresh();
				//Game.EventSystem.Publish(new EventType.StartGameLevel{ClientScene = self.Root()});
				
				self.Root().GetComponent<UIComponent>().HideWindow(WindowID.WindowID_Adventure);
				self.Root().CurrentScene().GetComponent<AdventureComponent>().StartAdventure().NoContext();
			}
			catch (Exception e)
			{
				Log.Error(e.ToString());
			}
		}
	}
}
