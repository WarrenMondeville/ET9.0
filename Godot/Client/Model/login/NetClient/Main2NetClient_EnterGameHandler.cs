using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Client
{
    [MessageHandler(SceneType.NetClient)]
    public class Main2NetClient_EnterGameHandler: MessageHandler<Scene, Main2NetClient_EnterGame, NetClient2Main_EnterGame>
    {
        protected override async UniTask Run(Scene root, Main2NetClient_EnterGame request, NetClient2Main_EnterGame response)
        {
            root.GetNode<FiberParentNode>().ParentFiberId = request.OwnerFiberId;
            NetNode netNode = root.GetNode<NetNode>();
            if (netNode == null)
            {
                response.Error = ErrorCode.ERR_NetWorkError;
                return;
            }

            SessionNode sessionNode = root.GetNode<SessionNode>();
            if (sessionNode != null)
            {
                sessionNode.Session?.Dispose();
                root.RemoveNode<SessionNode>();
                sessionNode = null;
            }

            Session realmSession = null;
            try
            {
                realmSession = netNode.Create(NetworkHelper.ToIPEndPoint(request.RealmAddress));
                R2C_LoginRealm r2CLoginRealm = (R2C_LoginRealm) await realmSession.Call(C2R_LoginRealm.Create().With(__m => { __m.AccountId = request.AccountId; __m.RealmTokenKey = request.RealmKey; }));
                if (r2CLoginRealm.Error != ErrorCode.ERR_Success)
                {
                    response.Error = r2CLoginRealm.Error;
                    response.Message = r2CLoginRealm.Message;
                    realmSession.Dispose();
                    return;
                }

                realmSession.Dispose();
                realmSession = null;

                Session gateSession = netNode.Create(NetworkHelper.ToIPEndPoint(r2CLoginRealm.GateAddress));
                gateSession.AddNode<PingNode>();
                if (sessionNode == null)
                {
                    sessionNode = root.AddNode<SessionNode>();
                }
                sessionNode.Session = gateSession;

                G2C_LoginGameGate g2CLoginGate = (G2C_LoginGameGate) await gateSession.Call(C2G_LoginGameGate.Create().With(__m => { __m.key = r2CLoginRealm.GateSessionKey; __m.Account = request.AccountId; __m.RoleId = request.RoleId; }));
                if (g2CLoginGate.Error != ErrorCode.ERR_Success)
                {
                    response.Error = g2CLoginGate.Error;
                    response.Message = g2CLoginGate.Message;
                    gateSession.Dispose();
                    return;
                }

                G2C_EnterGame g2CEnterGame = (G2C_EnterGame) await gateSession.Call(C2G_EnterGame.Create());
                if (g2CEnterGame.Error != ErrorCode.ERR_Success)
                {
                    response.Error = g2CEnterGame.Error;
                    response.Message = g2CEnterGame.Message;
                    return;
                }
                response.MyId = g2CEnterGame.MyId;
            }
            catch (Exception e)
            {
                Log.Error(e);
                realmSession?.Dispose();
                response.Error = ErrorCode.ERR_NetWorkError;
            }
        }
    }
}
