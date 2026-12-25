using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgAdventure : Entity, IUILogic
    {
        public DlgAdventureViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgAdventureViewComponent>();

        public void RegisterUIEvent()
        {
            this.RegisterCloseEvent<DlgAdventure>(this.View.CloseButton);
            this.View.LevelList.Configure("res://Assets/UI/Items/Item_Level.tscn", minWidth: 560, minHeight: 78);
            this.View.LevelList.AddItemRefreshListener(this.OnBattleLevelItemRefresh);
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.Refresh();
        }

        public void Refresh()
        {
            int count = BattleLevelConfigCategory.Instance.GetAll().Count;
            this.View.LevelList.SetVisible(true, count);
        }

        public void OnBattleLevelItemRefresh(Control item, int index)
        {
            BattleLevelConfig config = BattleLevelConfigCategory.Instance.GetConfigByIndex(index);
            if (config == null)
            {
                return;
            }
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesComponent.CurrentScene(this.Root()));
            NumericComponent numeric = unit?.GetComponent<NumericComponent>();
            int unitLevel = numeric?.GetAsInt(NumericType.Level) ?? 0;
            bool isInAdventure = (numeric?.GetAsInt(NumericType.AdventureState) ?? 0) != 0;
            bool canEnter = unitLevel >= config.MinEnterLevel && unitLevel < config.MaxEnterLevel;

            item.Find<Label>("E_LevelName")?.SetText(config.Name);
            item.Find<Label>("E_LevelDes")?.SetText($"Lv.{config.MinEnterLevel}--Lv.{config.MaxEnterLevel}");
            BaseButton enter = item.Find<BaseButton>("E_Enter");
            if (enter != null)
            {
                enter.SetText(canEnter ? (isInAdventure ? "战斗中" : "前往") : "未开启");
                enter.Disabled = !canEnter;
                enter.AddListenerAsync(() => this.OnStartGameLevelClickHandler(config.Id));
            }
        }

        public async ETTask OnStartGameLevelClickHandler(int levelId)
        {
            try
            {
                int errorCode = await AdventureHelper.RequestStartGameLevel(this.Root(), levelId);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                this.Root().GetComponent<UIComponent>().HideWindow(WindowID.WindowID_Adventure);
                CurrentScenesComponent.CurrentScene(this.Root()).GetComponent<AdventureComponent>()?.StartAdventure().NoContext();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }
}
