using System;
using System.Collections.Generic;
using Godot;

namespace ET.Client
{
    public partial class DlgMain : Entity, IUILogic
    {
        public DlgMainViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgMainViewComponent>();

        public void RegisterUIEvent()
        {
            this.View.RoleButton.AddListenerAsync(() => this.OnMainButtonClickHandle(WindowID.WindowID_RoleInfo));
            this.View.AdventureButton.AddListenerAsync(() => this.OnMainButtonClickHandle(WindowID.WindowID_Adventure));
            this.View.BagButton.AddListenerAsync(() => this.OnMainButtonClickHandle(WindowID.WindowID_Bag));
            this.View.ForgeButton.AddListenerAsync(() => this.OnMainButtonClickHandle(WindowID.WindowID_Forge));
            this.View.TaskButton.AddListenerAsync(() => this.OnMainButtonClickHandle(WindowID.WindowID_Task));
            this.View.RankButton.AddListenerAsync(() => this.OnMainButtonClickHandle(WindowID.WindowID_Rank));
            this.View.ChatButton.AddListenerAsync(() => this.OnMainButtonClickHandle(WindowID.WindowID_Chat));

            RedDotHelper.AddRedDotNodeView(this.Root(), "Role", this.View.RoleButton, false);
            RedDotHelper.AddRedDotNodeView(this.Root(), "Forge", this.View.ForgeButton, false);
            RedDotHelper.AddRedDotNodeView(this.Root(), "Task", this.View.TaskButton, false);
        }

        public void OnUnLoadWindow()
        {
            RedDotHelper.RemoveRedDotView(this.Root(), "Role");
            RedDotHelper.RemoveRedDotView(this.Root(), "Forge");
            RedDotHelper.RemoveRedDotView(this.Root(), "Task");
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.Refresh().NoContext();
        }

        public int GetMyUnitLevel()
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesComponent.CurrentScene(this.Root()));
            if (unit == null)
            {
                return 0;
            }
            NumericComponent numeric = unit.GetComponent<NumericComponent>();
            return numeric?.GetAsInt(NumericType.Level) ?? 0;
        }

        public async ETTask Refresh()
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesComponent.CurrentScene(this.Root()));
            if (unit == null)
            {
                Log.Warning("DlgMain refresh skipped: my unit is not ready");
                return;
            }
            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
            if (numericComponent == null)
            {
                return;
            }
            this.View.LvText.SetText($"LV.{numericComponent.GetAsInt(NumericType.Level)}");
            this.View.GoldText.SetText(numericComponent.GetAsInt(NumericType.Gold).ToString());
            this.View.ExpText.SetText(numericComponent.GetAsInt(NumericType.Exp).ToString());
            await ETTask.CompletedTask;
        }

        public async ETTask OnMainButtonClickHandle(WindowID id)
        {
            await this.Root().GetComponent<UIComponent>().ShowWindowAsync(id);
        }
    }
}
