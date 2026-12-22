using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine;
namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(UIBaseWindow))]
	public  partial class DlgMain :Entity,IAwake,IUILogic
	{

		public DlgMainViewComponent View { get => ((UIBaseWindow)this.Parent).GetComponent<DlgMainViewComponent>();} 

		 

		public void RegisterUIEvent()
		{
		    //self.View.E_shopButton.AddListenerAsync(() => { return self.OnMainButtonClickHandle(); });
		    this.View.E_roleButton.AddListenerAsync(() => { return this.OnMainButtonClickHandle(WindowID.WindowID_RoleInfo); });
		    this.View.E_adventureButton.AddListenerAsync(() => { return this.OnMainButtonClickHandle(WindowID.WindowID_Adventure); });
		    this.View.E_bagButton.AddListenerAsync(() => { return this.OnMainButtonClickHandle(WindowID.WindowID_Bag); });
		    this.View.E_forgeButton.AddListenerAsync(() => { return this.OnMainButtonClickHandle(WindowID.WindowID_Forge); });
		    this.View.E_taskButton.AddListenerAsync(() => { return this.OnMainButtonClickHandle(WindowID.WindowID_Task); });
		    this.View.E_rankButton.AddListenerAsync(() => { return this.OnMainButtonClickHandle(WindowID.WindowID_Rank); });
		    this.View.E_chatButton.AddListenerAsync(() => { return this.OnMainButtonClickHandle(WindowID.WindowID_Chat); });
		    RedDotHelper.AddRedDotNodeView(this.Root(), "Role", this.View.E_roleButton.gameObject, Vector3.one, Vector3.zero);
		    RedDotHelper.AddRedDotNodeView(this.Root(), "Forge", this.View.E_forgeButton.gameObject, Vector3.one, Vector3.zero);
		    RedDotHelper.AddRedDotNodeView(this.Root(), "Task", this.View.E_taskButton.gameObject, Vector3.one, Vector3.zero);
		}

		public void OnUnLoadWindow()
		{
		    RedDotMonoView redDotMonoView = this.View.E_roleButton.GetComponent<RedDotMonoView>();
		    RedDotHelper.RemoveRedDotView(this.Root(), "Role", out redDotMonoView);
		    redDotMonoView = this.View.E_forgeButton.GetComponent<RedDotMonoView>();
		    RedDotHelper.RemoveRedDotView(this.Root(), "Forge", out redDotMonoView);
		    redDotMonoView = this.View.E_taskButton.GetComponent<RedDotMonoView>();
		    RedDotHelper.RemoveRedDotView(this.Root(), "Task", out redDotMonoView);
		}

		public void ShowWindow(Entity contextData = null)
		{
		    this.Refresh().NoContext();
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
		    this.View.E_lvText.SetText($"LV.{numericComponent.GetAsInt(NumericType.Level)}");
		    this.View.E_goldText.SetText(numericComponent.GetAsInt(NumericType.Gold).ToString());
		    this.View.E_expText.SetText(numericComponent.GetAsInt(NumericType.Exp).ToString());
		    await ETTask.CompletedTask;
		}

		public async ETTask OnMainButtonClickHandle(WindowID id)
		{
		    await this.Root().GetComponent<UIComponent>().ShowWindowAsync(id);
		}

		public async ETTask OnRoleInfoButtonClickHandle()
		{
		    await this.Root().GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_RoleInfo);
		}

		public async ETTask OnForgeButtonClickHandle()
		{
		    await this.Root().GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_Forge);
		}

		public async ETTask OnBagButtonClickHandle()
		{
		    await this.Root().GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_Bag);
		}

		public async ETTask OnAdventureButtonClickHandle()
		{
		    await this.Root().GetComponent<UIComponent>().ShowWindowAsync(WindowID.WindowID_Adventure);
		}

		public async ETTask OnTestButtonClickHandle()
		{
		    try
		    {
		        int error = await NumericHelper.TestUpdateNumeric(this.Root());
		    }
		    catch (Exception e)
		    {
		        Log.Error("发送更新属性消息失败" + e.ToString());
		    }

		    Log.Error("发送更新属性消息成功");
		}
	}
}
