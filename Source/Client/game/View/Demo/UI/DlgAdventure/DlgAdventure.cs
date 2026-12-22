using System.Collections.Generic;
using DG.Tweening;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine;

namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgAdventure :Entity,IAwake,IUILogic
	{

		public DlgAdventureViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgAdventureViewComponent>();}

		public Dictionary<int, Scroll_Item_Level> ScrollItemLevels { get; set; } = new();

		public void RegisterUIEvent()
		{
			this.RegisterCloseEvent<DlgAdventure>(this.View.E_closeButton);
			this.View.E_LevelLoopVerticalScrollRect.AddItemRefreshListener((Transform t, int i) => { this.OnBattleLevelItemRefresh(t,i);});
		}

		public void ShowWindow(Entity contextData = null)
		{
			this.View.E_BgImage.rectTransform.DOScale(Vector3.zero, 0f);
			this.View.E_BgImage.rectTransform.DOScale(Vector3.one, 0.1f).onComplete+=()=>this.Refresh();
		}

		public void HideWindow()
		{

		}

		public void Refresh()
		{
			int count = BattleLevelConfigCategory.Instance.GetAll().Count;
			this.ScrollItemLevels = this.AddUIScrollItems(this.ScrollItemLevels, count);
			this.View.E_LevelLoopVerticalScrollRect.SetVisible(true,count);
		}

		public void OnBattleLevelItemRefresh(Transform transform, int index)
		{
			Scroll_Item_Level scrollItemLevel = this.ScrollItemLevels[index].BindTrans(transform);
			BattleLevelConfig config = BattleLevelConfigCategory.Instance.GetConfigByIndex(index);
			Unit unit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesComponent.CurrentScene(this.Root()));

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
			scrollItemLevel.E_EnterButton.AddListenerAsync(() => { return this.OnStartGameLevelClickHandler(config.Id);});
		}

		public async ETTask OnStartGameLevelClickHandler(int levelId)
		{
			try
			{
				int errorCode = await AdventureHelper.RequestStartGameLevel(this.Root(),levelId);
				if (errorCode!=ErrorCode.ERR_Success)
				{
					return;
				}
				//self.Refresh();
				//Game.EventSystem.Publish(new EventType.StartGameLevel{ClientScene = self.Root()});

				this.Root().GetComponent<UIComponent>().HideWindow(WindowID.WindowID_Adventure);
				CurrentScenesComponent.CurrentScene(this.Root()).GetComponent<AdventureComponent>().StartAdventure().NoContext();
			}
			catch (Exception e)
			{
				Log.Error(e.ToString());
			}
		}
	}
}
