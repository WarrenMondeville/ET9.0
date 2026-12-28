using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
namespace Lemon.Client
{
    public partial class ClientSenderNode: Entity, IAwake, IDestroy
    {
        public int fiberId;

        public ActorId netClientActorId;

        public void Awake()
        {

        }

        public void Destroy()
        {
            this.RemoveFiberAsync().Forget();
        }

        private async UniTask RemoveFiberAsync()
        {
            if (this.fiberId == 0)
            {
                return;
            }

            int fiberId = this.fiberId;
            this.fiberId = 0;
            await FiberManager.Instance.Remove(fiberId);
        }

        public async UniTask DisposeAsync()
        {
            await this.RemoveFiberAsync();
            this.Dispose();
        }

        public async UniTask<long> LoginAsync(string address, string account, string password)
        {
            this.fiberId = await FiberManager.Instance.Create(SchedulerType.ThreadPool, 0, SceneType.NetClient, "");
            this.netClientActorId = new ActorId(this.Fiber().Process, this.fiberId);

            Main2NetClient_Login main2NetClientLogin = Main2NetClient_Login.Create();
            main2NetClientLogin.OwnerFiberId = this.Fiber().Id;
            main2NetClientLogin.Account = account;
            main2NetClientLogin.Password = password;
            main2NetClientLogin.Address = address;
            NetClient2Main_Login response = await this.Root().GetNode<ProcessInnerSender>().Call(this.netClientActorId, main2NetClientLogin) as NetClient2Main_Login;

            return response.PlayerId;
        }

        private async UniTask EnsureFiber()
        {
            if (this.fiberId != 0)
            {
                return;
            }
            this.fiberId = await FiberManager.Instance.Create(SchedulerType.ThreadPool, 0, SceneType.NetClient, "");
            this.netClientActorId = new ActorId(this.Fiber().Process, this.fiberId);
        }

        public async UniTask<NetClient2Main_LoginAccount> LoginAccountAsync(string address, string account, string password)
        {
            await this.EnsureFiber();
            Main2NetClient_LoginAccount request = Main2NetClient_LoginAccount.Create();
            request.OwnerFiberId = this.Fiber().Id;
            request.Address = address;
            request.AccountName = account;
            request.Password = password;
            return await this.Root().GetNode<ProcessInnerSender>().Call(this.netClientActorId, request) as NetClient2Main_LoginAccount;
        }

        public async UniTask<NetClient2Main_EnterGame> EnterGameAsync(string realmAddress, long accountId, string realmKey, long roleId)
        {
            await this.EnsureFiber();
            Main2NetClient_EnterGame request = Main2NetClient_EnterGame.Create();
            request.OwnerFiberId = this.Fiber().Id;
            request.RealmAddress = realmAddress;
            request.AccountId = accountId;
            request.RealmKey = realmKey;
            request.RoleId = roleId;
            return await this.Root().GetNode<ProcessInnerSender>().Call(this.netClientActorId, request) as NetClient2Main_EnterGame;
        }

        public void Send(IMessage message)
        {
            A2NetClient_Message a2NetClientMessage = A2NetClient_Message.Create();
            a2NetClientMessage.MessageObject = message;
            this.Root().GetNode<ProcessInnerSender>().Send(this.netClientActorId, a2NetClientMessage);
        }

        public async UniTask<IResponse> Call(IRequest request, bool needException = true)
        {
            A2NetClient_Request a2NetClientRequest = A2NetClient_Request.Create();
            a2NetClientRequest.MessageObject = request;
            using A2NetClient_Response a2NetClientResponse = await this.Root().GetNode<ProcessInnerSender>().Call(this.netClientActorId, a2NetClientRequest) as A2NetClient_Response;
            IResponse response = a2NetClientResponse.MessageObject;

            if (response.Error == ErrorCode.ERR_MessageTimeout)
            {
                throw new RpcException(response.Error, $"Rpc error: request, 注意Actor消息超时，请注意查看是否死锁或者没有reply: {request}, response: {response}");
            }

            if (needException && ErrorCode.IsRpcNeedThrowException(response.Error))
            {
                throw new RpcException(response.Error, $"Rpc error: {request}, response: {response}");
            }
            return response;
        }



    }
}