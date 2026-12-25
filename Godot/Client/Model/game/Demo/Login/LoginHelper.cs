using System;
using System.Collections.Generic;

namespace ET.Client
{
    public static class LoginHelper
    {
        public static async ETTask<int> LoginByRouterAsync(Scene root, string address, string account, string password)
        {
            root.RemoveComponent<ClientSenderComponent>();
            ClientSenderComponent clientSenderComponent = root.AddComponent<ClientSenderComponent>();
            long playerId = await clientSenderComponent.LoginAsync(address, account, password);
            root.GetComponent<PlayerComponent>().MyId = playerId;
            await EventSystem.Instance.PublishAsync(root, new LoginFinish());
            return ErrorCode.ERR_Success;
        }

        public static async ETTask<int> Login(Scene zoneScene, string address, string account, string password)
        {
            ClientSenderComponent clientSenderComponent = zoneScene.GetComponent<ClientSenderComponent>();
            if (clientSenderComponent == null)
            {
                clientSenderComponent = zoneScene.AddComponent<ClientSenderComponent>();
            }

            NetClient2Main_LoginAccount response;
            try
            {
                response = await clientSenderComponent.LoginAccountAsync(address, account, password);
            }
            catch (Exception e)
            {
                Log.Error(e);
                return ErrorCode.ERR_NetWorkError;
            }

            if (response == null)
            {
                return ErrorCode.ERR_NetWorkError;
            }

            if (response.Error != ErrorCode.ERR_Success)
            {
                return response.Error;
            }

            AccountInfoComponent accountInfoComponent = zoneScene.GetComponent<AccountInfoComponent>();
            accountInfoComponent.Token = response.Token;
            accountInfoComponent.AccountId = response.AccountId;
            Log.Debug("login account success!");
            return ErrorCode.ERR_Success;
        }

        public static async ETTask<int> GetServerInfos(Scene zoneScene)
        {
            A2C_GetServerInfos a2CGetServerInfos;
            try
            {
                a2CGetServerInfos = (A2C_GetServerInfos) await zoneScene.GetComponent<ClientSenderComponent>().Call(C2A_GetServerInfos.Create().With(__m => { __m.AccountId = zoneScene.GetComponent<AccountInfoComponent>().AccountId; __m.Token = zoneScene.GetComponent<AccountInfoComponent>().Token; }));
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            if (a2CGetServerInfos.Error != ErrorCode.ERR_Success)
            {
                return a2CGetServerInfos.Error;
            }

            ServerInfosComponent serverInfosComponent = zoneScene.GetComponent<ServerInfosComponent>();
            if (serverInfosComponent.ServerInfoList == null)
            {
                serverInfosComponent.ServerInfoList = new List<ServerInfo>();
            }
            serverInfosComponent.ServerInfoList.Clear();
            foreach (ServerInfoProto serverInfoProto in a2CGetServerInfos.ServerInfoList)
            {
                ServerInfo serverInfo = serverInfosComponent.AddChildWithId<ServerInfo>(serverInfoProto.Id);
                serverInfo.FromMessage(serverInfoProto);
                serverInfosComponent.ServerInfoList.Add(serverInfo);
            }

            await ETTask.CompletedTask;
            return ErrorCode.ERR_Success;
        }

        public static async ETTask<int> CreateRole(Scene zoneScene, string name)
        {
            A2C_CreateRole a2CCreateRole;
            try
            {
                a2CCreateRole = (A2C_CreateRole) await zoneScene.GetComponent<ClientSenderComponent>().Call(C2A_CreateRole.Create().With(__m => { __m.AccountId = zoneScene.GetComponent<AccountInfoComponent>().AccountId; __m.Token = zoneScene.GetComponent<AccountInfoComponent>().Token; __m.Name = name; __m.ServerId = zoneScene.GetComponent<ServerInfosComponent>().CurrentServerId; }));
            }
            catch (Exception e)
            {
                Log.Debug(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            if (a2CCreateRole.Error != ErrorCode.ERR_Success)
            {
                Log.Error(a2CCreateRole.Error.ToString());
                return a2CCreateRole.Error;
            }

            RoleInfo newRoleInfo = zoneScene.GetComponent<RoleInfosComponent>().AddChildWithId<RoleInfo>(a2CCreateRole.RoleInfo.Id);
            newRoleInfo.FromMessage(a2CCreateRole.RoleInfo);
            zoneScene.GetComponent<RoleInfosComponent>().RoleInfos.Add(newRoleInfo);
            return ErrorCode.ERR_Success;
        }

        public static async ETTask<int> GetRoles(Scene zoneScene)
        {
            A2C_GetRoles a2CGetRoles;
            try
            {
                a2CGetRoles = (A2C_GetRoles) await zoneScene.GetComponent<ClientSenderComponent>().Call(C2A_GetRoles.Create().With(__m => { __m.AccountId = zoneScene.GetComponent<AccountInfoComponent>().AccountId; __m.Token = zoneScene.GetComponent<AccountInfoComponent>().Token; __m.ServerId = zoneScene.GetComponent<ServerInfosComponent>().CurrentServerId; }));
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            if (a2CGetRoles.Error != ErrorCode.ERR_Success)
            {
                Log.Error(a2CGetRoles.Error.ToString());
                return a2CGetRoles.Error;
            }

            RoleInfosComponent roleInfosComponent = zoneScene.GetComponent<RoleInfosComponent>();
            roleInfosComponent.RoleInfos.Clear();
            if (a2CGetRoles.RoleInfo != null)
            {
                foreach (RoleInfoProto roleInfoProto in a2CGetRoles.RoleInfo)
                {
                    RoleInfo roleInfo = roleInfosComponent.AddChildWithId<RoleInfo>(roleInfoProto.Id);
                    roleInfo.FromMessage(roleInfoProto);
                    roleInfosComponent.RoleInfos.Add(roleInfo);
                }
            }

            return ErrorCode.ERR_Success;
        }

        public static async ETTask<int> DeleteRole(Scene zoneScene)
        {
            A2C_DeletRole a2CDeletRole;
            try
            {
                a2CDeletRole = (A2C_DeletRole) await zoneScene.GetComponent<ClientSenderComponent>().Call(C2A_DeletRole.Create().With(__m => { __m.Token = zoneScene.GetComponent<AccountInfoComponent>().Token; __m.AccountId = zoneScene.GetComponent<AccountInfoComponent>().AccountId; __m.RoleInfoId = zoneScene.GetComponent<RoleInfosComponent>().CurrentRoleId; __m.ServerId = zoneScene.GetComponent<ServerInfosComponent>().CurrentServerId; }));
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            if (a2CDeletRole.Error != ErrorCode.ERR_Success)
            {
                Log.Error(a2CDeletRole.Error.ToString());
                return a2CDeletRole.Error;
            }

            RoleInfosComponent roleInfosComponent = zoneScene.GetComponent<RoleInfosComponent>();
            int index = roleInfosComponent.RoleInfos.FindIndex((info) => info.Entity?.Id == a2CDeletRole.DeletedRoleInfoId);
            if (index >= 0)
            {
                roleInfosComponent.RoleInfos.RemoveAt(index);
            }
            await ETTask.CompletedTask;
            return ErrorCode.ERR_Success;
        }

        public static async ETTask<int> GetRealmKey(Scene zoneScene)
        {
            A2C_GetReamKey a2CGetReamKey;
            try
            {
                a2CGetReamKey = (A2C_GetReamKey) await zoneScene.GetComponent<ClientSenderComponent>().Call(C2A_GetRealmKey.Create().With(__m => { __m.Token = zoneScene.GetComponent<AccountInfoComponent>().Token; __m.AccountId = zoneScene.GetComponent<AccountInfoComponent>().AccountId; __m.ServerId = zoneScene.GetComponent<ServerInfosComponent>().CurrentServerId; }));
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            if (a2CGetReamKey.Error != ErrorCode.ERR_Success)
            {
                return a2CGetReamKey.Error;
            }

            zoneScene.GetComponent<AccountInfoComponent>().RealmKey = a2CGetReamKey.RealmKey;
            zoneScene.GetComponent<AccountInfoComponent>().RealmAddress = a2CGetReamKey.RealmAddress;
            await ETTask.CompletedTask;
            return ErrorCode.ERR_Success;
        }

        public static async ETTask<int> EnterGame(Scene zoneScene)
        {
            AccountInfoComponent accountInfoComponent = zoneScene.GetComponent<AccountInfoComponent>();
            long currentRoleId = zoneScene.GetComponent<RoleInfosComponent>().CurrentRoleId;
            zoneScene.GetComponent<PlayerComponent>().MyId = currentRoleId;
            ObjectWait objectWait = zoneScene.GetComponent<ObjectWait>();
            // 先登记等待：服务器可能在 EnterGame 响应之前就把场景切换完成的通知送到主线程。
            ETTask<Wait_SceneChangeFinish> sceneChangeFinishTask = objectWait.Wait<Wait_SceneChangeFinish>();
            NetClient2Main_EnterGame g2CEnterGame;
            try
            {
                g2CEnterGame = await zoneScene.GetComponent<ClientSenderComponent>().EnterGameAsync(
                    accountInfoComponent.RealmAddress, accountInfoComponent.AccountId, accountInfoComponent.RealmKey, currentRoleId);
            }
            catch (Exception e)
            {
                objectWait.Notify(new Wait_SceneChangeFinish() { Error = WaitTypeError.Cancel });
                Log.Error(e);
                return ErrorCode.ERR_NetWorkError;
            }

            if (g2CEnterGame == null)
            {
                objectWait.Notify(new Wait_SceneChangeFinish() { Error = WaitTypeError.Cancel });
                return ErrorCode.ERR_NetWorkError;
            }

            if (g2CEnterGame.Error != ErrorCode.ERR_Success)
            {
                objectWait.Notify(new Wait_SceneChangeFinish() { Error = WaitTypeError.Cancel });
                Log.Error(g2CEnterGame.Error.ToString());
                return g2CEnterGame.Error;
            }

            Log.Debug("enter game success!");
            zoneScene.GetComponent<PlayerComponent>().MyId = g2CEnterGame.MyId;
            await sceneChangeFinishTask;
            return ErrorCode.ERR_Success;
        }
    }
}
