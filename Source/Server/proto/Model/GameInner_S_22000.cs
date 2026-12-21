using MemoryPack;
using System.Collections.Generic;

namespace ET
{
    [MemoryPackable]
    [Message(GameInner.A2L_LoginAccountRequest)]
    [ResponseType(nameof(L2A_LoginAccountResponse))]
    public partial class A2L_LoginAccountRequest : MessageObject, IRequest
    {
        public static A2L_LoginAccountRequest Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<A2L_LoginAccountRequest>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long AccountId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.AccountId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.L2A_LoginAccountResponse)]
    public partial class L2A_LoginAccountResponse : MessageObject, IResponse
    {
        public static L2A_LoginAccountResponse Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<L2A_LoginAccountResponse>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.L2G_DisconnectGateUnit)]
    [ResponseType(nameof(G2L_DisconnectGateUnit))]
    public partial class L2G_DisconnectGateUnit : MessageObject, IRequest
    {
        public static L2G_DisconnectGateUnit Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<L2G_DisconnectGateUnit>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long AccountId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.AccountId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.G2L_DisconnectGateUnit)]
    public partial class G2L_DisconnectGateUnit : MessageObject, IResponse
    {
        public static G2L_DisconnectGateUnit Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<G2L_DisconnectGateUnit>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.A2R_GetRealmKey)]
    [ResponseType(nameof(R2A_GetRealmKey))]
    public partial class A2R_GetRealmKey : MessageObject, IRequest
    {
        public static A2R_GetRealmKey Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<A2R_GetRealmKey>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long AccountId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.AccountId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.R2A_GetRealmKey)]
    public partial class R2A_GetRealmKey : MessageObject, IResponse
    {
        public static R2A_GetRealmKey Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<R2A_GetRealmKey>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public string RealmKey { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.RealmKey = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.R2G_GetLoginGateKey)]
    [ResponseType(nameof(G2R_GetLoginGateKey))]
    public partial class R2G_GetLoginGateKey : MessageObject, IRequest
    {
        public static R2G_GetLoginGateKey Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<R2G_GetLoginGateKey>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long AccountId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.AccountId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.G2R_GetLoginGateKey)]
    public partial class G2R_GetLoginGateKey : MessageObject, IResponse
    {
        public static G2R_GetLoginGateKey Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<G2R_GetLoginGateKey>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public string GateSessionKey { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.GateSessionKey = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.G2L_AddLoginRecord)]
    [ResponseType(nameof(L2G_AddLoginRecord))]
    public partial class G2L_AddLoginRecord : MessageObject, IRequest
    {
        public static G2L_AddLoginRecord Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<G2L_AddLoginRecord>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long AccountId { get; set; }

        [MemoryPackOrder(2)]
        public int ServerId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.AccountId = default;
            this.ServerId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.L2G_AddLoginRecord)]
    public partial class L2G_AddLoginRecord : MessageObject, IResponse
    {
        public static L2G_AddLoginRecord Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<L2G_AddLoginRecord>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.G2L_RemoveLoginRecord)]
    [ResponseType(nameof(L2G_RemoveLoginRecord))]
    public partial class G2L_RemoveLoginRecord : MessageObject, IRequest
    {
        public static G2L_RemoveLoginRecord Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<G2L_RemoveLoginRecord>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long AccountId { get; set; }

        [MemoryPackOrder(2)]
        public int ServerId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.AccountId = default;
            this.ServerId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.L2G_RemoveLoginRecord)]
    public partial class L2G_RemoveLoginRecord : MessageObject, IResponse
    {
        public static L2G_RemoveLoginRecord Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<L2G_RemoveLoginRecord>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.G2M_RequestEnterGameState)]
    [ResponseType(nameof(M2G_RequestEnterGameState))]
    public partial class G2M_RequestEnterGameState : MessageObject, ILocationRequest
    {
        public static G2M_RequestEnterGameState Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<G2M_RequestEnterGameState>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.M2G_RequestEnterGameState)]
    public partial class M2G_RequestEnterGameState : MessageObject, ILocationResponse
    {
        public static M2G_RequestEnterGameState Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2G_RequestEnterGameState>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.G2M_RequestExitGame)]
    [ResponseType(nameof(M2G_RequestExitGame))]
    public partial class G2M_RequestExitGame : MessageObject, ILocationRequest
    {
        public static G2M_RequestExitGame Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<G2M_RequestExitGame>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.M2G_RequestExitGame)]
    public partial class M2G_RequestExitGame : MessageObject, ILocationResponse
    {
        public static M2G_RequestExitGame Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2G_RequestExitGame>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.Other2UnitCache_AddOrUpdateUnit)]
    [ResponseType(nameof(UnitCache2Other_AddOrUpdateUnit))]
    public partial class Other2UnitCache_AddOrUpdateUnit : MessageObject, IRequest
    {
        public static Other2UnitCache_AddOrUpdateUnit Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<Other2UnitCache_AddOrUpdateUnit>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long UnitId { get; set; }

        [MemoryPackOrder(2)]
        public List<string> EntityTypes { get; set; } = new();

        [MemoryPackOrder(3)]
        public List<byte[]> EntityBytes { get; set; } = new();

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.UnitId = default;
            this.EntityTypes.Clear();
            this.EntityBytes.Clear();

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.UnitCache2Other_AddOrUpdateUnit)]
    public partial class UnitCache2Other_AddOrUpdateUnit : MessageObject, IResponse
    {
        public static UnitCache2Other_AddOrUpdateUnit Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<UnitCache2Other_AddOrUpdateUnit>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.Other2UnitCache_GetUnit)]
    [ResponseType(nameof(UnitCache2Other_GetUnit))]
    public partial class Other2UnitCache_GetUnit : MessageObject, IRequest
    {
        public static Other2UnitCache_GetUnit Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<Other2UnitCache_GetUnit>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long UnitId { get; set; }

        [MemoryPackOrder(2)]
        public List<string> ComponnetNameList { get; set; } = new();

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.UnitId = default;
            this.ComponnetNameList.Clear();

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.UnitCache2Other_GetUnit)]
    public partial class UnitCache2Other_GetUnit : MessageObject, IResponse
    {
        public static UnitCache2Other_GetUnit Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<UnitCache2Other_GetUnit>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public List<byte[]> EntityList { get; set; } = new();

        [MemoryPackOrder(4)]
        public List<string> ComponentNameList { get; set; } = new();

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.EntityList.Clear();
            this.ComponentNameList.Clear();

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.Other2UnitCache_DeleteUnit)]
    [ResponseType(nameof(UnitCache2Other_DeleteUnit))]
    public partial class Other2UnitCache_DeleteUnit : MessageObject, IRequest
    {
        public static Other2UnitCache_DeleteUnit Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<Other2UnitCache_DeleteUnit>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long UnitId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.UnitId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.UnitCache2Other_DeleteUnit)]
    public partial class UnitCache2Other_DeleteUnit : MessageObject, IResponse
    {
        public static UnitCache2Other_DeleteUnit Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<UnitCache2Other_DeleteUnit>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.G2Chat_EnterChat)]
    [ResponseType(nameof(Chat2G_EnterChat))]
    public partial class G2Chat_EnterChat : MessageObject, IRequest
    {
        public static G2Chat_EnterChat Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<G2Chat_EnterChat>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long UnitId { get; set; }

        [MemoryPackOrder(2)]
        public string Name { get; set; }

        [MemoryPackOrder(3)]
        public long GateSessionActorId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.UnitId = default;
            this.Name = default;
            this.GateSessionActorId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.Chat2G_EnterChat)]
    public partial class Chat2G_EnterChat : MessageObject, IResponse
    {
        public static Chat2G_EnterChat Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<Chat2G_EnterChat>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public long ChatInfoUnitInstanceId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.ChatInfoUnitInstanceId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.G2Chat_ExitChat)]
    [ResponseType(nameof(Chat2G_ExitChat))]
    public partial class G2Chat_ExitChat : MessageObject, ILocationRequest
    {
        public static G2Chat_ExitChat Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<G2Chat_ExitChat>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameInner.Chat2G_ExitChat)]
    public partial class Chat2G_ExitChat : MessageObject, ILocationResponse
    {
        public static Chat2G_ExitChat Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<Chat2G_ExitChat>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;

            ObjectPool.Recycle(this);
        }
    }

    public static class GameInner
    {
        public const ushort A2L_LoginAccountRequest = 22001;
        public const ushort L2A_LoginAccountResponse = 22002;
        public const ushort L2G_DisconnectGateUnit = 22003;
        public const ushort G2L_DisconnectGateUnit = 22004;
        public const ushort A2R_GetRealmKey = 22005;
        public const ushort R2A_GetRealmKey = 22006;
        public const ushort R2G_GetLoginGateKey = 22007;
        public const ushort G2R_GetLoginGateKey = 22008;
        public const ushort G2L_AddLoginRecord = 22009;
        public const ushort L2G_AddLoginRecord = 22010;
        public const ushort G2L_RemoveLoginRecord = 22011;
        public const ushort L2G_RemoveLoginRecord = 22012;
        public const ushort G2M_RequestEnterGameState = 22013;
        public const ushort M2G_RequestEnterGameState = 22014;
        public const ushort G2M_RequestExitGame = 22015;
        public const ushort M2G_RequestExitGame = 22016;
        public const ushort Other2UnitCache_AddOrUpdateUnit = 22017;
        public const ushort UnitCache2Other_AddOrUpdateUnit = 22018;
        public const ushort Other2UnitCache_GetUnit = 22019;
        public const ushort UnitCache2Other_GetUnit = 22020;
        public const ushort Other2UnitCache_DeleteUnit = 22021;
        public const ushort UnitCache2Other_DeleteUnit = 22022;
        public const ushort G2Chat_EnterChat = 22023;
        public const ushort Chat2G_EnterChat = 22024;
        public const ushort G2Chat_ExitChat = 22025;
        public const ushort Chat2G_ExitChat = 22026;
    }
}