using System;
using ET.GodotClient;
using Godot;

namespace ET.Client
{
    public static class GodotUiSmokeRunner
    {
        private static void Info(string message)
        {
            GD.Print($"[GodotUiSmoke] {message}");
        }

        private static async ETTask<bool> WaitUntilAsync(Scene root, Func<bool> condition, int timeoutMs, string what)
        {
            TimerComponent timer = root.GetComponent<TimerComponent>();
            int waited = 0;
            while (waited < timeoutMs)
            {
                if (condition())
                {
                    return true;
                }
                await timer.WaitAsync(100);
                waited += 100;
            }
            GD.PrintErr($"[GodotUiSmoke] timeout waiting for {what} ({timeoutMs}ms)");
            return false;
        }

        private static async ETTask WaitIdleAsync(Scene root)
        {
            await WaitUntilAsync(root, () => UIEventComponent.Instance == null || !UIEventComponent.Instance.IsClicked, 8000, "ui click idle");
            await root.GetComponent<TimerComponent>().WaitAsync(150);
        }

        private static void Click(BaseButton button, string what)
        {
            if (button == null)
            {
                throw new Exception($"button is null: {what}");
            }
            button.EmitSignal(BaseButton.SignalName.Pressed);
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception(message);
            }
        }

        private static async ETTask OpenAndClose(Scene root, WindowID windowId, string buttonPath, string closeButtonName)
        {
            UIComponent ui = root.GetComponent<UIComponent>();
            BaseButton mainButton = ui.GetWindow(WindowID.WindowID_Main)?.Root.Find<BaseButton>(buttonPath);
            Click(mainButton, $"{buttonPath}");
            bool opened = await WaitUntilAsync(root, () => ui.IsWindowVisible(windowId), 8000, $"open {windowId}");
            Assert(opened, $"open failed: {windowId}");
            await WaitIdleAsync(root);
            BaseButton closeButton = ui.GetWindow(windowId)?.Root?.Find<BaseButton>(closeButtonName);
            Assert(closeButton != null, $"close button missing: {windowId}/{closeButtonName}");
            Click(closeButton, $"close {windowId}");
            bool closed = await WaitUntilAsync(root, () => !ui.IsWindowVisible(windowId), 3000, $"close {windowId}");
            Assert(closed, $"close failed: {windowId}");
            await WaitIdleAsync(root);
        }

        public static async ETTask RunAsync(Scene root)
        {
            int exitCode = 1;
            try
            {
                UIComponent ui = root.GetComponent<UIComponent>();
                TimerComponent timer = root.GetComponent<TimerComponent>();

                await WaitUntilAsync(root, () => ui.IsWindowVisible(WindowID.WindowID_Login), 10000, "Login window");
                await WaitIdleAsync(root);
                Info("Login window ready");
                DlgLogin login = ui.GetDlgLogic<DlgLogin>(true);
                Assert(login != null, "DlgLogin logic missing");
                Assert(login.View.AccountInput != null && login.View.PasswordInput != null, "login inputs missing");
                login.View.AccountInput.Text = GodotBootConfig.Account;
                login.View.PasswordInput.Text = GodotBootConfig.Password;
                Click(login.View.LoginButton, "E_Login");

                bool ok = await WaitUntilAsync(root, () => ui.IsWindowVisible(WindowID.WindowID_Server), 12000, "Server window");
                Assert(ok, "login did not reach server window");
                Assert(!ui.IsWindowVisible(WindowID.WindowID_Login), "login window still visible");
                await WaitIdleAsync(root);
                Info("Server window ready");

                DlgServer server = ui.GetDlgLogic<DlgServer>(true);
                Assert(server != null, "DlgServer logic missing");
                Assert(root.GetComponent<ServerInfosComponent>().CurrentServerId != 0, "no server selected");
                Click(server.View.EnterGameButton, "E_EnterGame");

                ok = await WaitUntilAsync(root, () => ui.IsWindowVisible(WindowID.WindowID_Roles), 12000, "Roles window");
                Assert(ok, "server confirm did not reach roles window");
                await WaitIdleAsync(root);
                Info("Roles window ready");

                DlgRoles roles = ui.GetDlgLogic<DlgRoles>(true);
                Assert(roles != null, "DlgRoles logic missing");
                if (root.GetComponent<RoleInfosComponent>().RoleInfos.Count == 0)
                {
                    Info("No role for account, creating role through UI");
                    long suffix = (long)(Time.GetTicksMsec() % 100000000UL);
                    roles.View.InputRoleName.Text = $"GodotUi{suffix}";
                    Click(roles.View.CreateRoleButton, "E_CreateRole");
                    ok = await WaitUntilAsync(root, () => root.GetComponent<RoleInfosComponent>().RoleInfos.Count > 0
                        && root.GetComponent<RoleInfosComponent>().CurrentRoleId != 0, 8000, "role creation");
                    Assert(ok, "role creation failed");
                    await WaitIdleAsync(root);
                    Info("Role created through UI");
                }
                roles = ui.GetDlgLogic<DlgRoles>(true);
                Assert(roles != null, "DlgRoles logic missing after refresh");
                Assert(root.GetComponent<RoleInfosComponent>().CurrentRoleId != 0, "no role selected");
                Click(roles.View.StartGameButton, "E_StartGame");

                ok = await WaitUntilAsync(root, () => ui.IsWindowVisible(WindowID.WindowID_Main), 15000, "Main window");
                Assert(ok, "start game did not reach main window");
                await WaitIdleAsync(root);
                Info("Main window ready");

                DlgMain main = ui.GetDlgLogic<DlgMain>(true);
                Assert(main != null, "DlgMain logic missing");
                await timer.WaitAsync(500);
                Assert(main.View.LvText != null && main.View.LvText.Text.StartsWith("LV."), "main level label not refreshed");
                Info($"Main labels: lv={main.View.LvText.Text} gold={main.View.GoldText.Text} exp={main.View.ExpText.Text}");

                Unit myUnit = UnitHelper.GetMyUnitFromCurrentScene(CurrentScenesComponent.CurrentScene(root));
                Assert(myUnit != null, "my unit missing");
                bool unitViewReady = await WaitUntilAsync(root, () =>
                {
                    GodotUnitComponent view = myUnit.GetComponent<GodotUnitComponent>();
                    return view != null && view.Node != null && GodotObject.IsInstanceValid(view.Node);
                }, 5000, "unit view");
                Assert(unitViewReady, "unit view not created");
                Node3D unitNode = myUnit.GetComponent<GodotUnitComponent>().Node;
                Assert(GodotUnitAnimation.HasAnimation(unitNode, "Idle"), "skeleton Idle animation missing");
                Assert(GodotUnitAnimation.HasAnimation(unitNode, "Run"), "skeleton Run animation missing");
                if (!string.IsNullOrEmpty(GodotBootConfig.ScreenshotPath))
                {
                    GodotBootstrap bootstrap = GodotBootstrap.Instance;
                    await timer.WaitAsync(500);
                    Image image = bootstrap.GetViewport().GetTexture().GetImage();
                    Error saveError = image.SavePng(GodotBootConfig.ScreenshotPath);
                    Info($"screenshot saved: {GodotBootConfig.ScreenshotPath} error={saveError} size={image.GetSize()}");

                    GlobalComponent global = root.GetComponent<GlobalComponent>();
                    Camera3D camera = global.SceneRoot.GetViewport().GetCamera3D();
                    if (camera != null)
                    {
                        global.UILayer.Visible = false;
                        camera.LookAtFromPosition(unitNode.Position + new Vector3(0f, 2.8f, 9f), unitNode.Position + new Vector3(0f, 1.6f, 0f), Vector3.Up);
                        await timer.WaitAsync(500);
                        Image unitImage = bootstrap.GetViewport().GetTexture().GetImage();
                        string unitPath = GodotBootConfig.ScreenshotPath.Insert(GodotBootConfig.ScreenshotPath.Length - 4, "_unit");
                        Error unitError = unitImage.SavePng(unitPath);
                        Info($"unit screenshot saved: {unitPath} error={unitError}");
                        global.UILayer.Visible = true;
                        camera.Position = new Vector3(2.157995f, 35.460117f, 32.150215f);
                        camera.LookAt(unitNode.Position + new Vector3(0f, 8f, 0f), Vector3.Up);
                    }
                }
                Vector3 before = unitNode.Position;
                Unity.Mathematics.float3 newPosition = new Unity.Mathematics.float3(-9f, 0f, -9f);
                myUnit.Position = newPosition;
                Vector3 expected = GodotMath.ToGodot(newPosition);
                bool moved = await WaitUntilAsync(root, () => unitNode.Position.DistanceTo(expected) < 0.01f, 3000, "unit view position sync");
                Assert(moved, "unit view did not sync ChangePosition event");
                Info($"Unit view synced: {before} -> {unitNode.Position}");
                await timer.WaitAsync(300);

                await OpenAndClose(root, WindowID.WindowID_Bag, "E_bag", "E_close");
                Info("Bag window ok");
                await OpenAndClose(root, WindowID.WindowID_RoleInfo, "E_role", "E_close");
                Info("RoleInfo window ok");
                await OpenAndClose(root, WindowID.WindowID_Forge, "E_forge", "E_close");
                Info("Forge window ok");
                await OpenAndClose(root, WindowID.WindowID_Task, "E_task", "E_close");
                Info("Task window ok");
                await OpenAndClose(root, WindowID.WindowID_Rank, "E_rank", "E_close");
                Info("Rank window ok");
                await OpenAndClose(root, WindowID.WindowID_Chat, "E_chat", "E_close");
                Info("Chat window ok");
                await OpenAndClose(root, WindowID.WindowID_Adventure, "E_adventure", "E_close");
                Info("Adventure window ok");

                exitCode = 0;
                GD.Print("[GodotUiSmoke] UI_SMOKE_OK");
            }
            catch (Exception e)
            {
                GD.PrintErr($"[GodotUiSmoke] exception: {e}");
            }
            finally
            {
                if (exitCode != 0)
                {
                    GD.PrintErr("[GodotUiSmoke] UI_SMOKE_FAIL");
                }
                GodotBootstrap.QuitGame(exitCode);
            }
        }
    }
}
