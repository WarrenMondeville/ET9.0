using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace Lemon.Client
{
    public static class LoginHelper
    {
        public static async UniTask<int> LoginByRouterAsync(Scene root, string address, string account, string password)
        {
            root.RemoveNode<ClientSenderNode>();
            ClientSenderNode clientSenderNode = root.AddNode<ClientSenderNode>();
            long playerId = await clientSenderNode.LoginAsync(address, account, password);
            root.GetNode<PlayerNode>().MyId = playerId;
            await EventSystem.Instance.PublishAsync(root, new LoginFinish());
            return ErrorCode.ERR_Success;
        }

        public static async UniTask<int> Login(Scene zoneScene, string address, string account, string password)
        {
            ClientSenderNode clientSenderNode = zoneScene.GetNode<ClientSenderNode>();
            if (clientSenderNode == null)
            {
                clientSenderNode = zoneScene.AddNode<ClientSenderNode>();
            }

            NetClient2Main_LoginAccount response;
            try
            {
                response = await clientSenderNode.LoginAccountAsync(address, account, password);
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

            AccountInfoNode accountInfoNode = zoneScene.GetNode<AccountInfoNode>();
            accountInfoNode.Token = response.Token;
            accountInfoNode.AccountId = response.AccountId;
            Log.Debug("login account success!");
            return ErrorCode.ERR_Success;
        }

        public static async UniTask<int> GetServerInfos(Scene zoneScene)
        {
            A2C_GetServerInfos a2CGetServerInfos;
            try
            {
                a2CGetServerInfos = (A2C_GetServerInfos) await zoneScene.GetNode<ClientSenderNode>().Call(C2A_GetServerInfos.Create().With(__m => { __m.AccountId = zoneScene.GetNode<AccountInfoNode>().AccountId; __m.Token = zoneScene.GetNode<AccountInfoNode>().Token; }));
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

            ServerInfosNode serverInfosNode = zoneScene.GetNode<ServerInfosNode>();
            if (serverInfosNode.ServerInfoList == null)
            {
                serverInfosNode.ServerInfoList = new List<ServerInfo>();
            }
            serverInfosNode.ServerInfoList.Clear();
            foreach (ServerInfoProto serverInfoProto in a2CGetServerInfos.ServerInfoList)
            {
                ServerInfo serverInfo = serverInfosNode.AddChildWithId<ServerInfo>(serverInfoProto.Id);
                serverInfo.FromMessage(serverInfoProto);
                serverInfosNode.ServerInfoList.Add(serverInfo);
            }

            await UniTask.CompletedTask;
            return ErrorCode.ERR_Success;
        }

        public static async UniTask<int> CreateRole(Scene zoneScene, string name)
        {
            A2C_CreateRole a2CCreateRole;
            try
            {
                a2CCreateRole = (A2C_CreateRole) await zoneScene.GetNode<ClientSenderNode>().Call(C2A_CreateRole.Create().With(__m => { __m.AccountId = zoneScene.GetNode<AccountInfoNode>().AccountId; __m.Token = zoneScene.GetNode<AccountInfoNode>().Token; __m.Name = name; __m.ServerId = zoneScene.GetNode<ServerInfosNode>().CurrentServerId; }));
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

            RoleInfo newRoleInfo = zoneScene.GetNode<RoleInfosNode>().AddChildWithId<RoleInfo>(a2CCreateRole.RoleInfo.Id);
            newRoleInfo.FromMessage(a2CCreateRole.RoleInfo);
            zoneScene.GetNode<RoleInfosNode>().RoleInfos.Add(newRoleInfo);
            return ErrorCode.ERR_Success;
        }

        public static async UniTask<int> GetRoles(Scene zoneScene)
        {
            A2C_GetRoles a2CGetRoles;
            try
            {
                a2CGetRoles = (A2C_GetRoles) await zoneScene.GetNode<ClientSenderNode>().Call(C2A_GetRoles.Create().With(__m => { __m.AccountId = zoneScene.GetNode<AccountInfoNode>().AccountId; __m.Token = zoneScene.GetNode<AccountInfoNode>().Token; __m.ServerId = zoneScene.GetNode<ServerInfosNode>().CurrentServerId; }));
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

            RoleInfosNode roleInfosNode = zoneScene.GetNode<RoleInfosNode>();
            roleInfosNode.RoleInfos.Clear();
            if (a2CGetRoles.RoleInfo != null)
            {
                foreach (RoleInfoProto roleInfoProto in a2CGetRoles.RoleInfo)
                {
                    RoleInfo roleInfo = roleInfosNode.AddChildWithId<RoleInfo>(roleInfoProto.Id);
                    roleInfo.FromMessage(roleInfoProto);
                    roleInfosNode.RoleInfos.Add(roleInfo);
                }
            }

            return ErrorCode.ERR_Success;
        }

        public static async UniTask<int> DeleteRole(Scene zoneScene)
        {
            A2C_DeletRole a2CDeletRole;
            try
            {
                a2CDeletRole = (A2C_DeletRole) await zoneScene.GetNode<ClientSenderNode>().Call(C2A_DeletRole.Create().With(__m => { __m.Token = zoneScene.GetNode<AccountInfoNode>().Token; __m.AccountId = zoneScene.GetNode<AccountInfoNode>().AccountId; __m.RoleInfoId = zoneScene.GetNode<RoleInfosNode>().CurrentRoleId; __m.ServerId = zoneScene.GetNode<ServerInfosNode>().CurrentServerId; }));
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

            RoleInfosNode roleInfosNode = zoneScene.GetNode<RoleInfosNode>();
            int index = roleInfosNode.RoleInfos.FindIndex((info) => info.Entity?.Id == a2CDeletRole.DeletedRoleInfoId);
            if (index >= 0)
            {
                roleInfosNode.RoleInfos.RemoveAt(index);
            }
            await UniTask.CompletedTask;
            return ErrorCode.ERR_Success;
        }

        public static async UniTask<int> GetRealmKey(Scene zoneScene)
        {
            A2C_GetReamKey a2CGetReamKey;
            try
            {
                a2CGetReamKey = (A2C_GetReamKey) await zoneScene.GetNode<ClientSenderNode>().Call(C2A_GetRealmKey.Create().With(__m => { __m.Token = zoneScene.GetNode<AccountInfoNode>().Token; __m.AccountId = zoneScene.GetNode<AccountInfoNode>().AccountId; __m.ServerId = zoneScene.GetNode<ServerInfosNode>().CurrentServerId; }));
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

            zoneScene.GetNode<AccountInfoNode>().RealmKey = a2CGetReamKey.RealmKey;
            zoneScene.GetNode<AccountInfoNode>().RealmAddress = a2CGetReamKey.RealmAddress;
            await UniTask.CompletedTask;
            return ErrorCode.ERR_Success;
        }

        public static async UniTask<int> EnterGame(Scene zoneScene)
        {
            AccountInfoNode accountInfoNode = zoneScene.GetNode<AccountInfoNode>();
            long currentRoleId = zoneScene.GetNode<RoleInfosNode>().CurrentRoleId;
            zoneScene.GetNode<PlayerNode>().MyId = currentRoleId;
            ObjectWait objectWait = zoneScene.GetNode<ObjectWait>();
            // 先登记等待：服务器可能在 EnterGame 响应之前就把场景切换完成的通知送到主线程。
            UniTask<Wait_SceneChangeFinish> sceneChangeFinishTask = objectWait.Wait<Wait_SceneChangeFinish>();
            NetClient2Main_EnterGame g2CEnterGame;
            try
            {
                g2CEnterGame = await zoneScene.GetNode<ClientSenderNode>().EnterGameAsync(
                    accountInfoNode.RealmAddress, accountInfoNode.AccountId, accountInfoNode.RealmKey, currentRoleId);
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
            zoneScene.GetNode<PlayerNode>().MyId = g2CEnterGame.MyId;
            await sceneChangeFinishTask;
            return ErrorCode.ERR_Success;
        }
    }
}
