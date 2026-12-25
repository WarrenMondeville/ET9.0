using System;
using System.Collections.Generic;
using ET.GodotClient;
using Godot;

namespace ET.Client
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

        public async ETTask Refresh(Production production)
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
            await ETTask.CompletedTask;
        }

        public async ETTask OnReciveButtonHandler()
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

    [Invoke(TimerInvokeType.MakeQueueUI)]
    public class DlgForgeMakeQueueTimer : ATimer<DlgForge>
    {
        protected override void Run(DlgForge t)
        {
            if (t != null)
            {
                t.RefreshMakeQueue().NoContext();
            }
        }
    }

    public partial class DlgForgeViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseButton => this.root.Find<BaseButton>("E_close");
        public UIList ProductionList => this.root.Find<UIList>("E_Production");
        public Label Mat1Text => this.root.Find<Label>("E_Mat1");
        public Label Mat2Text => this.root.Find<Label>("E_Mat2");
        public Control Queue1Control => this.root.Find<Control>("ES_MakeQueue1");
        public Control Queue2Control => this.root.Find<Control>("ES_MakeQueue2");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }

    public partial class DlgForge : Entity, IUILogic
    {
        public DlgForgeViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgForgeViewComponent>();
        public long MakeQueueTimer;
        public ForgeQueueWidget Queue1 { get; private set; }
        public ForgeQueueWidget Queue2 { get; private set; }

        public void RegisterUIEvent()
        {
            this.RegisterCloseEvent<DlgForge>(this.View.CloseButton);
            this.View.ProductionList.Configure("res://Assets/UI/Items/Item_Production.tscn", minWidth: 620, minHeight: 90);
            this.View.ProductionList.AddItemRefreshListener(this.OnProductionRefreshHandler);
            this.Queue1 = this.AddChild<ForgeQueueWidget, Control>(this.View.Queue1Control);
            this.Queue2 = this.AddChild<ForgeQueueWidget, Control>(this.View.Queue2Control);
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.Refresh().NoContext();
        }

        public async ETTask Refresh()
        {
            await this.RefreshMakeQueue();
            if (this.IsDisposed)
            {
                return;
            }
            this.RefreshProduction();
            this.RefreshMaterialCount();
        }

        public async ETTask RefreshMakeQueue()
        {
            ForgeComponent forge = this.Root().GetComponent<ForgeComponent>();
            await this.Queue1.Refresh(forge.GetProductionByIndex(0));
            await this.Queue2.Refresh(forge.GetProductionByIndex(1));
            this.Root().GetComponent<TimerComponent>().Remove(ref this.MakeQueueTimer);
            int count = forge.GetMakingProductionQueueCount();
            if (count > 0)
            {
                this.MakeQueueTimer = this.Root().GetComponent<TimerComponent>().NewOnceTimer(TimeInfo.Instance.ServerNow() + 1000, TimerInvokeType.MakeQueueUI, this);
            }
        }

        public void RefreshProduction()
        {
            NumericComponent numeric = UnitHelper.GetMyUnitNumericComponent(CurrentScenesComponent.CurrentScene(this.Root()));
            if (numeric == null)
            {
                return;
            }
            int unitLevel = numeric.GetAsInt(NumericType.Level);
            int count = ForgeProductionConfigCategory.Instance.GetProductionConfigCount(unitLevel);
            this.View.ProductionList.SetVisible(true, count);
        }

        public void RefreshMaterialCount()
        {
            NumericComponent numeric = UnitHelper.GetMyUnitNumericComponent(CurrentScenesComponent.CurrentScene(this.Root()));
            if (numeric == null)
            {
                return;
            }
            this.View.Mat1Text.SetText(numeric.GetAsInt(NumericType.Iron).ToString());
            this.View.Mat2Text.SetText(numeric.GetAsInt(NumericType.Fur).ToString());
        }

        public void OnProductionRefreshHandler(Control item, int index)
        {
            NumericComponent numeric = UnitHelper.GetMyUnitNumericComponent(CurrentScenesComponent.CurrentScene(this.Root()));
            if (numeric == null)
            {
                return;
            }
            int unitLevel = numeric.GetAsInt(NumericType.Level);
            ForgeProductionConfig config = ForgeProductionConfigCategory.Instance.GetProductionByLevelIndex(unitLevel, index);
            if (config == null)
            {
                return;
            }
            ItemConfig itemConfig = ItemConfigCategory.Instance.Get(config.ItemConfigId);
            item.Find<TextureRect>("E_Icon")?.SetIcon(itemConfig != null ? itemConfig.Icon : null);
            item.Find<Label>("E_Name")?.SetText(itemConfig != null ? itemConfig.Name : "");
            item.Find<Label>("E_Mat1")?.SetText("");
            item.Find<Label>("E_Mat2")?.SetText(config.ConsumeCount.ToString());

            int materialCount = numeric.GetAsInt(config.ConsumId);
            BaseButton makeButton = item.Find<BaseButton>("E_Make");
            if (makeButton != null)
            {
                makeButton.Disabled = materialCount < config.ConsumeCount;
                makeButton.AddListenerAsync(() => this.OnStartproductionhandler(config.Id));
            }
        }

        public async ETTask OnStartproductionhandler(int productionConfigId)
        {
            try
            {
                int errorCode = await ForgeHelper.StartProduction(this.Root(), productionConfigId);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                await this.Refresh();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }

    [AUIEvent(WindowID.WindowID_Forge)]
    public class DlgForgeEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgForgeViewComponent>(); uiBaseWindow.AddComponent<DlgForge>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgForge>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgForge>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }

    public partial class DlgTaskViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseButton => this.root.Find<BaseButton>("E_close");
        public UIList TaskList => this.root.Find<UIList>("E_Tasks");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }

    public partial class DlgTask : Entity, IUILogic
    {
        public DlgTaskViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgTaskViewComponent>();

        public void RegisterUIEvent()
        {
            this.RegisterCloseEvent<DlgTask>(this.View.CloseButton);
            this.View.TaskList.Configure("res://Assets/UI/Items/Item_Task.tscn", minWidth: 560, minHeight: 110);
            this.View.TaskList.AddItemRefreshListener(this.OnTaskItemLoopHandler);
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.Refresh();
        }

        public void Refresh()
        {
            int count = this.Root().GetComponent<TaskComponent>().GetTaskInfoCount();
            this.View.TaskList.SetVisible(true, count);
        }

        public void OnTaskItemLoopHandler(Control item, int index)
        {
            TaskInfo taskInfo = this.Root().GetComponent<TaskComponent>().GetTaskInfoByIndex(index);
            if (taskInfo == null)
            {
                return;
            }
            TaskConfig taskConfig = TaskConfigCategory.Instance.Get(taskInfo.ConfigId);
            if (taskConfig == null)
            {
                return;
            }
            item.Find<Label>("E_TaskName")?.SetText(taskConfig.Name);
            item.Find<Label>("E_Des")?.SetText(taskConfig.Desc);
            item.Find<Label>("E_Progress")?.SetText($"{taskInfo.TaskProgress}/{taskConfig.TaskTargetCount}");
            item.Find<Label>("E_Reward")?.SetText($"奖励:{taskConfig.RewardGoldCount}");
            BaseButton recive = item.Find<BaseButton>("E_Recive");
            if (recive != null)
            {
                bool isComplete = taskInfo.TaskState == (int)TaskState.Complete;
                recive.SetText(isComplete ? "领取奖励" : "未完成");
                recive.Disabled = !isComplete;
                recive.AddListenerAsync(() => this.OnReciveRewardHandler(taskInfo.ConfigId));
            }
        }

        public async ETTask OnReciveRewardHandler(int id)
        {
            try
            {
                int errorCode = await TaskHelper.GetTaskReward(this.Root(), id);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                this.Refresh();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }

    [AUIEvent(WindowID.WindowID_Task)]
    public class DlgTaskEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgTaskViewComponent>(); uiBaseWindow.AddComponent<DlgTask>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgTask>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgTask>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }

    [Invoke(TimerInvokeType.RankUI)]
    public class DlgRankTimer : ATimer<DlgRank>
    {
        protected override void Run(DlgRank t)
        {
            t?.RefreshRankInfo().NoContext();
        }
    }

    public partial class DlgRankViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseButton => this.root.Find<BaseButton>("E_close");
        public UIList RankList => this.root.Find<UIList>("E_Rank");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }

    public partial class DlgRank : Entity, IUILogic
    {
        public DlgRankViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgRankViewComponent>();
        public long Timer;

        public void RegisterUIEvent()
        {
            this.RegisterCloseEvent<DlgRank>(this.View.CloseButton);
            this.View.RankList.Configure("res://Assets/UI/Items/Item_rank.tscn", minWidth: 480, minHeight: 44);
            this.View.RankList.AddItemRefreshListener(this.OnrankItemLoopHandler);
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.RefreshRankInfo().NoContext();
            this.Root().GetComponent<TimerComponent>().Remove(ref this.Timer);
            this.Timer = this.Root().GetComponent<TimerComponent>().NewRepeatedTimer(5000, TimerInvokeType.RankUI, this);
        }

        public void OnHideWindow()
        {
            this.Root().GetComponent<TimerComponent>().Remove(ref this.Timer);
        }

        public void OnrankItemLoopHandler(Control item, int index)
        {
            RankInfo rankInfo = this.Root().GetComponent<RankComponent>().GetRankInfoByIndex(index);
            if (rankInfo == null)
            {
                return;
            }
            item.Find<Label>("E_RankOrder")?.SetText((index + 1).ToString());
            item.Find<Label>("E_Name")?.SetText(rankInfo.Name);
            item.Find<Label>("E_Level")?.SetText("LV." + rankInfo.Count);
        }

        public async ETTask RefreshRankInfo()
        {
            try
            {
                Scene clientScene = this.Root();
                int errorCode = await RankHelper.GetRankInfo(clientScene);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                if (!clientScene.GetComponent<UIComponent>().IsWindowVisible(WindowID.WindowID_Rank))
                {
                    return;
                }
                int count = clientScene.GetComponent<RankComponent>().GetRankCount();
                this.View.RankList.SetVisible(true, count);
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }

    [AUIEvent(WindowID.WindowID_Rank)]
    public class DlgRankEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgRankViewComponent>(); uiBaseWindow.AddComponent<DlgRank>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgRank>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgRank>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgRank>().OnHideWindow(); }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgRank>().OnHideWindow(); }
    }

    public partial class DlgChatViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseButton => this.root.Find<BaseButton>("E_close");
        public Button SendButton => this.root.Find<Button>("E_Send");
        public LineEdit MsgInput => this.root.Find<LineEdit>("E_Msg");
        public UIList ChatList => this.root.Find<UIList>("E_Chat");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }

    public partial class DlgChat : Entity, IUILogic
    {
        public DlgChatViewComponent View => ((UIBaseWindow)this.Parent).GetComponent<DlgChatViewComponent>();

        public void RegisterUIEvent()
        {
            this.RegisterCloseEvent<DlgChat>(this.View.CloseButton);
            this.View.SendButton.AddListenerAsync(this.OnSendMessageClickHandler);
            this.View.ChatList.Configure("res://Assets/UI/Items/Item_chat.tscn", minWidth: 560, minHeight: 44);
            this.View.ChatList.AddItemRefreshListener(this.OnChatItemLoopHandler);
        }

        public void ShowWindow(Entity contextData = null)
        {
            this.Refresh();
        }

        public void Refresh()
        {
            int count = this.Root().GetComponent<ChatComponent>().GetChatMessageCount();
            this.View.ChatList.SetVisible(true, count);
        }

        public void OnChatItemLoopHandler(Control item, int index)
        {
            ChatInfo chatInfo = this.Root().GetComponent<ChatComponent>().GetChatMessageByIndex(index);
            if (chatInfo == null)
            {
                return;
            }
            item.Find<Label>("E_Name")?.SetText(chatInfo.Name + ":");
            item.Find<Label>("E_Content")?.SetText(chatInfo.Message);
        }

        public async ETTask OnSendMessageClickHandler()
        {
            try
            {
                string message = this.View.MsgInput?.Text ?? "";
                int errorCode = await ChatHelper.SendMessage(this.Root(), message);
                if (errorCode != ErrorCode.ERR_Success)
                {
                    Log.Error(errorCode.ToString());
                    return;
                }
                if (this.View.MsgInput != null)
                {
                    this.View.MsgInput.Text = "";
                }
                this.Refresh();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }

    [AUIEvent(WindowID.WindowID_Chat)]
    public class DlgChatEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgChatViewComponent>(); uiBaseWindow.AddComponent<DlgChat>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgChat>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgChat>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }

    public partial class DlgAdventureViewComponent : Entity, IAwake, IDestroy
    {
        private Control root;
        public BaseButton CloseButton => this.root.Find<BaseButton>("E_close");
        public UIList LevelList => this.root.Find<UIList>("E_Level");

        public void Awake() { this.root = this.GetParent<UIBaseWindow>().Root; }
        public void Destroy() { this.root = null; }
    }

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

    [AUIEvent(WindowID.WindowID_Adventure)]
    public class DlgAdventureEventHandler : IAUIEventHandler
    {
        public void OnInitWindowCoreData(UIBaseWindow uiBaseWindow) { uiBaseWindow.WindowData.windowType = UIWindowType.PopUp; }
        public void OnInitComponent(UIBaseWindow uiBaseWindow) { uiBaseWindow.AddComponent<DlgAdventureViewComponent>(); uiBaseWindow.AddComponent<DlgAdventure>(); }
        public void OnRegisterUIEvent(UIBaseWindow uiBaseWindow) { uiBaseWindow.GetComponent<DlgAdventure>().RegisterUIEvent(); }
        public void OnShowWindow(UIBaseWindow uiBaseWindow, Entity contextData = null) { uiBaseWindow.GetComponent<DlgAdventure>().ShowWindow(contextData); }
        public void OnHideWindow(UIBaseWindow uiBaseWindow) { }
        public void BeforeUnload(UIBaseWindow uiBaseWindow) { }
    }
}
