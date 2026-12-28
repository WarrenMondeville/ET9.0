using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    public partial class DlgMain : Entity, IUILogic
    {
        public DlgMainViewNode View => ((UIBaseWindow)this.Parent).GetNode<DlgMainViewNode>();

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
            this.Refresh().Forget();
        }

        public int GetMyUnitLevel()
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesNode.CurrentScene(this.Root()));
            if (unit == null)
            {
                return 0;
            }
            NumericNode numeric = unit.GetNode<NumericNode>();
            return numeric?.GetAsInt(NumericType.Level) ?? 0;
        }

        public async UniTask Refresh()
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesNode.CurrentScene(this.Root()));
            if (unit == null)
            {
                Log.Warning("DlgMain refresh skipped: my unit is not ready");
                return;
            }
            NumericNode numericNode = unit.GetNode<NumericNode>();
            if (numericNode == null)
            {
                return;
            }
            this.View.LvText.SetText($"LV.{numericNode.GetAsInt(NumericType.Level)}");
            this.View.GoldText.SetText(numericNode.GetAsInt(NumericType.Gold).ToString());
            this.View.ExpText.SetText(numericNode.GetAsInt(NumericType.Exp).ToString());
            await UniTask.CompletedTask;
        }

        public async UniTask OnMainButtonClickHandle(WindowID id)
        {
            await this.Root().GetNode<UINode>().ShowWindowAsync(id);
        }
    }
}
