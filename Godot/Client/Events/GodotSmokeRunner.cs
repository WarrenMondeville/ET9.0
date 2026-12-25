using System;
using ET.GodotClient;
using Godot;

namespace ET.Client
{
    public static class GodotSmokeRunner
    {
        public static async ETTask RunAsync(Scene root)
        {
            int exitCode = 1;
            try
            {
                GD.Print($"[GodotSmoke] login {GodotBootConfig.Account} -> {GodotBootConfig.LoginAddress}");
                int error = await LoginHelper.Login(root, GodotBootConfig.LoginAddress, GodotBootConfig.Account, GodotBootConfig.Password);
                GD.Print($"[GodotSmoke] Login={error}");
                if (error != ErrorCode.ERR_Success)
                {
                    return;
                }

                error = await LoginHelper.GetServerInfos(root);
                GD.Print($"[GodotSmoke] GetServerInfos={error}");
                if (error != ErrorCode.ERR_Success)
                {
                    return;
                }

                ServerInfosComponent serverInfos = root.GetComponent<ServerInfosComponent>();
                if (serverInfos.ServerInfoList.Count == 0)
                {
                    GD.PrintErr("[GodotSmoke] no server info");
                    return;
                }
                serverInfos.CurrentServerId = (int)serverInfos.ServerInfoList[0].Id;
                GD.Print($"[GodotSmoke] selected server={serverInfos.CurrentServerId}");

                error = await LoginHelper.GetRoles(root);
                GD.Print($"[GodotSmoke] GetRoles={error}");
                if (error != ErrorCode.ERR_Success)
                {
                    return;
                }

                RoleInfosComponent roleInfos = root.GetComponent<RoleInfosComponent>();
                if (roleInfos.RoleInfos.Count == 0)
                {
                    string roleName = "GodotSmokeFi";
                    error = await LoginHelper.CreateRole(root, roleName);
                    GD.Print($"[GodotSmoke] CreateRole({roleName})={error}");
                    if (error != ErrorCode.ERR_Success)
                    {
                        return;
                    }
                }

                roleInfos = root.GetComponent<RoleInfosComponent>();
                if (roleInfos.RoleInfos.Count == 0)
                {
                    GD.PrintErr("[GodotSmoke] no role after create");
                    return;
                }
                roleInfos.CurrentRoleId = roleInfos.RoleInfos[0].Entity.Id;
                GD.Print($"[GodotSmoke] selected role={roleInfos.CurrentRoleId}");

                error = await LoginHelper.GetRealmKey(root);
                GD.Print($"[GodotSmoke] GetRealmKey={error}");
                if (error != ErrorCode.ERR_Success)
                {
                    return;
                }

                error = await LoginHelper.EnterGame(root);
                GD.Print($"[GodotSmoke] EnterGame={error}");
                if (error != ErrorCode.ERR_Success)
                {
                    return;
                }

                exitCode = 0;
                GD.Print("[GodotSmoke] SMOKE_OK");
            }
            catch (Exception e)
            {
                GD.PrintErr($"[GodotSmoke] exception: {e}");
            }
            finally
            {
                if (exitCode != 0)
                {
                    GD.PrintErr("[GodotSmoke] SMOKE_FAIL");
                }
                GodotBootstrap.QuitGame(exitCode);
            }
        }
    }
}
