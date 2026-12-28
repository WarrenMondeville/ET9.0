using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Godot;

namespace Lemon.Client
{
    public partial class ForgeQueueWidget : Entity, IAwake<Control>, IDestroy
    {
        private Control root;
        private long productionId;

        public void Awake(Control control)
        {
            this.root = control;
            this.root?.Find<BaseButton>("E_Recive")?.AddListenerAsync(this.OnReciveButtonHandler);
        }

        public void Destroy()
        {
            this.root = null;
        }

        public async UniTask Refresh(Production production)
        {
            if (this.root == null)
            {
                return;
            }
            if (production == null || !production.IsMakingState())
            {
                this.root.Visible = false;
                return;
            }

            this.root.Visible = true;
            this.productionId = production.Id;
            ForgeProductionConfig config = ForgeProductionConfigCategory.Instance.Get(production.ConfigId);
            string itemName = "";
            if (config != null)
            {
                ItemConfig itemConfig = ItemConfigCategory.Instance.Get(config.ItemConfigId);
                itemName = itemConfig != null ? itemConfig.Name : config.ItemConfigId.ToString();
            }
            this.root.Find<Label>("E_EquipItem")?.SetText(itemName);

            bool canRecive = production.IsMakingTimeOver() && production.IsMakingState();
            this.root.Find<Label>("E_LeftTime")?.SetText(production.GetRemainTimeStr());
            ProgressBar bar = this.root.Find<ProgressBar>("E_MakeTime");
            if (bar != null)
            {
                bar.MinValue = 0;
                bar.MaxValue = 1;
                bar.Value = Mathf.Clamp(production.GetRemainTimeValue(), 0f, 1f);
                bar.Visible = !canRecive;
            }
            this.root.Find<Label>("E_LeftTime")?.SetVisible(!canRecive);
            this.root.Find<BaseButton>("E_Recive")?.SetVisible(canRecive);
            await UniTask.CompletedTask;
        }

        public async UniTask OnReciveButtonHandler()
        {
            if (this.productionId == 0)
            {
                return;
            }
            try
            {
                int errorCode = await ForgeHelper.RecievedProductionItem(this.Root(), this.productionId);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                this.productionId = 0;
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }
}
