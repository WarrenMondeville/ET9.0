using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
    [FriendOf(typeof (DlgMain))]
    public static class DlgMainSystem
    {
        public static void RegisterUIEvent(this DlgMain self)
        {
            //self.View.E_shopButton.AddListenerAsync(() => { return self.OnMainButtonClickHandle(); });
            self.View.E_roleButton.AddListener(() => { self.OnMainButtonClickHandle(WindowID.WindowID_RoleInfo); });
            self.View.E_adventureButton.AddListener(() => { self.OnMainButtonClickHandle(WindowID.WindowID_Adventure); });
            self.View.E_bagButton.AddListener(() => { self.OnMainButtonClickHandle(WindowID.WindowID_Bag); });
            self.View.E_forgeButton.AddListener(() => { self.OnMainButtonClickHandle(WindowID.WindowID_Forge); });
            self.View.E_taskButton.AddListener(() => { self.OnMainButtonClickHandle(WindowID.WindowID_Task); });
            self.View.E_rankButton.AddListener(() => { self.OnMainButtonClickHandle(WindowID.WindowID_Rank); });
            self.View.E_chatButton.AddListener(() => { self.OnMainButtonClickHandle(WindowID.WindowID_Chat); });
            RedDotHelper.AddRedDotNodeView(self.Root(), "Role", self.View.E_roleButton.gameObject, Vector3.one, Vector3.zero);
            RedDotHelper.AddRedDotNodeView(self.Root(), "Forge", self.View.E_forgeButton.gameObject, Vector3.one, Vector3.zero);
            RedDotHelper.AddRedDotNodeView(self.Root(), "Task", self.View.E_taskButton.gameObject, Vector3.one, Vector3.zero);
        }

        public static void OnUnLoadWindow(this DlgMain self)
        {
            RedDotMonoView redDotMonoView = self.View.E_roleButton.GetComponent<RedDotMonoView>();
            RedDotHelper.RemoveRedDotView(self.Root(), "Role", out redDotMonoView);
            redDotMonoView = self.View.E_forgeButton.GetComponent<RedDotMonoView>();
            RedDotHelper.RemoveRedDotView(self.Root(), "Forge", out redDotMonoView);
            redDotMonoView = self.View.E_taskButton.GetComponent<RedDotMonoView>();
            RedDotHelper.RemoveRedDotView(self.Root(), "Task", out redDotMonoView);
        }

        public static void ShowWindow(this DlgMain self, Entity contextData = null)
        {
            self.Refresh().NoContext();
        }

        public static async ETTask Refresh(this DlgMain self)
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(self.Root().CurrentScene());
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
            self.View.E_lvText.SetText($"LV.{numericComponent.GetAsInt(NumericType.Level)}");
            self.View.E_goldText.SetText(numericComponent.GetAsInt(NumericType.Gold).ToString());
            self.View.E_expText.SetText(numericComponent.GetAsInt(NumericType.Exp).ToString());
            await ETTask.CompletedTask;
        }

        public static void OnMainButtonClickHandle(this DlgMain self, WindowID id)
        {
            self.Root().GetComponent<UIComponent>().ShowWindow(id);
        }

        public static void OnRoleInfoButtonClickHandle(this DlgMain self)
        {
            self.Root().GetComponent<UIComponent>().ShowWindow(WindowID.WindowID_RoleInfo);
        }

        public static void OnForgeButtonClickHandle(this DlgMain self)
        {
            self.Root().GetComponent<UIComponent>().ShowWindow(WindowID.WindowID_Forge);
        }

        public static void OnBagButtonClickHandle(this DlgMain self)
        {
            self.Root().GetComponent<UIComponent>().ShowWindow(WindowID.WindowID_Bag);
        }

        public static void OnAdventureButtonClickHandle(this DlgMain self)
        {
            self.Root().GetComponent<UIComponent>().ShowWindow(WindowID.WindowID_Adventure);
        }

        public static async ETTask OnTestButtonClickHandle(this DlgMain self)
        {
            try
            {
                int error = await NumericHelper.TestUpdateNumeric(self.Root());
            }
            catch (Exception e)
            {
                Log.Error("发送更新属性消息失败" + e.ToString());
            }

            Log.Error("发送更新属性消息成功");
        }
    }
}
