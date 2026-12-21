using MemoryPack;
using System.Collections.Generic;

namespace ET
{
    [MemoryPackable]
    [Message(GameOuter.Main2NetClient_LoginAccount)]
    [ResponseType(nameof(NetClient2Main_LoginAccount))]
    public partial class Main2NetClient_LoginAccount : MessageObject, IRequest
    {
        public static Main2NetClient_LoginAccount Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<Main2NetClient_LoginAccount>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int OwnerFiberId { get; set; }

        [MemoryPackOrder(2)]
        public string Address { get; set; }

        [MemoryPackOrder(3)]
        public string AccountName { get; set; }

        [MemoryPackOrder(4)]
        public string Password { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.OwnerFiberId = default;
            this.Address = default;
            this.AccountName = default;
            this.Password = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.NetClient2Main_LoginAccount)]
    public partial class NetClient2Main_LoginAccount : MessageObject, IResponse
    {
        public static NetClient2Main_LoginAccount Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<NetClient2Main_LoginAccount>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public long AccountId { get; set; }

        [MemoryPackOrder(4)]
        public string Token { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.AccountId = default;
            this.Token = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.Main2NetClient_EnterGame)]
    [ResponseType(nameof(NetClient2Main_EnterGame))]
    public partial class Main2NetClient_EnterGame : MessageObject, IRequest
    {
        public static Main2NetClient_EnterGame Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<Main2NetClient_EnterGame>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int OwnerFiberId { get; set; }

        [MemoryPackOrder(2)]
        public string RealmAddress { get; set; }

        [MemoryPackOrder(3)]
        public long AccountId { get; set; }

        [MemoryPackOrder(4)]
        public string RealmKey { get; set; }

        [MemoryPackOrder(5)]
        public long RoleId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.OwnerFiberId = default;
            this.RealmAddress = default;
            this.AccountId = default;
            this.RealmKey = default;
            this.RoleId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.NetClient2Main_EnterGame)]
    public partial class NetClient2Main_EnterGame : MessageObject, IResponse
    {
        public static NetClient2Main_EnterGame Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<NetClient2Main_EnterGame>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public long MyId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.MyId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2A_LoginAccount)]
    [ResponseType(nameof(A2C_LoginAccount))]
    public partial class C2A_LoginAccount : MessageObject, ISessionRequest
    {
        public static C2A_LoginAccount Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2A_LoginAccount>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public string AccountName { get; set; }

        [MemoryPackOrder(2)]
        public string Password { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.AccountName = default;
            this.Password = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.A2C_LoginAccount)]
    public partial class A2C_LoginAccount : MessageObject, ISessionResponse
    {
        public static A2C_LoginAccount Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<A2C_LoginAccount>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public string Token { get; set; }

        [MemoryPackOrder(4)]
        public long AccountId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.Token = default;
            this.AccountId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.A2C_Disconnect)]
    public partial class A2C_Disconnect : MessageObject, ISessionMessage
    {
        public static A2C_Disconnect Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<A2C_Disconnect>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int Error { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.Error = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.ServerInfoProto)]
    public partial class ServerInfoProto : MessageObject
    {
        public static ServerInfoProto Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<ServerInfoProto>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int Id { get; set; }

        [MemoryPackOrder(1)]
        public int Status { get; set; }

        [MemoryPackOrder(2)]
        public string ServerName { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.Id = default;
            this.Status = default;
            this.ServerName = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2A_GetServerInfos)]
    [ResponseType(nameof(A2C_GetServerInfos))]
    public partial class C2A_GetServerInfos : MessageObject, ISessionRequest
    {
        public static C2A_GetServerInfos Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2A_GetServerInfos>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public string Token { get; set; }

        [MemoryPackOrder(2)]
        public long AccountId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Token = default;
            this.AccountId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.A2C_GetServerInfos)]
    public partial class A2C_GetServerInfos : MessageObject, ISessionResponse
    {
        public static A2C_GetServerInfos Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<A2C_GetServerInfos>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public List<ServerInfoProto> ServerInfoList { get; set; } = new();

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.ServerInfoList.Clear();

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.RoleInfoProto)]
    public partial class RoleInfoProto : MessageObject
    {
        public static RoleInfoProto Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<RoleInfoProto>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public long Id { get; set; }

        [MemoryPackOrder(1)]
        public string Name { get; set; }

        [MemoryPackOrder(2)]
        public int State { get; set; }

        [MemoryPackOrder(3)]
        public long AccountId { get; set; }

        [MemoryPackOrder(4)]
        public long LastLoginTime { get; set; }

        [MemoryPackOrder(5)]
        public long CreateTime { get; set; }

        [MemoryPackOrder(6)]
        public int ServerId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.Id = default;
            this.Name = default;
            this.State = default;
            this.AccountId = default;
            this.LastLoginTime = default;
            this.CreateTime = default;
            this.ServerId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2A_CreateRole)]
    [ResponseType(nameof(A2C_CreateRole))]
    public partial class C2A_CreateRole : MessageObject, ISessionRequest
    {
        public static C2A_CreateRole Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2A_CreateRole>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public string Token { get; set; }

        [MemoryPackOrder(2)]
        public long AccountId { get; set; }

        [MemoryPackOrder(3)]
        public string Name { get; set; }

        [MemoryPackOrder(4)]
        public int ServerId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Token = default;
            this.AccountId = default;
            this.Name = default;
            this.ServerId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.A2C_CreateRole)]
    public partial class A2C_CreateRole : MessageObject, ISessionResponse
    {
        public static A2C_CreateRole Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<A2C_CreateRole>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public RoleInfoProto RoleInfo { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.RoleInfo = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2A_GetRoles)]
    [ResponseType(nameof(A2C_GetRoles))]
    public partial class C2A_GetRoles : MessageObject, ISessionRequest
    {
        public static C2A_GetRoles Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2A_GetRoles>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public string Token { get; set; }

        [MemoryPackOrder(2)]
        public long AccountId { get; set; }

        [MemoryPackOrder(3)]
        public int ServerId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Token = default;
            this.AccountId = default;
            this.ServerId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.A2C_GetRoles)]
    public partial class A2C_GetRoles : MessageObject, ISessionResponse
    {
        public static A2C_GetRoles Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<A2C_GetRoles>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public List<RoleInfoProto> RoleInfo { get; set; } = new();

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.RoleInfo.Clear();

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2A_DeletRole)]
    [ResponseType(nameof(A2C_DeletRole))]
    public partial class C2A_DeletRole : MessageObject, ISessionRequest
    {
        public static C2A_DeletRole Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2A_DeletRole>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public string Token { get; set; }

        [MemoryPackOrder(2)]
        public long AccountId { get; set; }

        [MemoryPackOrder(3)]
        public long RoleInfoId { get; set; }

        [MemoryPackOrder(4)]
        public int ServerId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Token = default;
            this.AccountId = default;
            this.RoleInfoId = default;
            this.ServerId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.A2C_DeletRole)]
    public partial class A2C_DeletRole : MessageObject, ISessionResponse
    {
        public static A2C_DeletRole Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<A2C_DeletRole>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public long DeletedRoleInfoId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.DeletedRoleInfoId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2A_GetRealmKey)]
    [ResponseType(nameof(A2C_GetReamKey))]
    public partial class C2A_GetRealmKey : MessageObject, ISessionRequest
    {
        public static C2A_GetRealmKey Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2A_GetRealmKey>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public string Token { get; set; }

        [MemoryPackOrder(2)]
        public long AccountId { get; set; }

        [MemoryPackOrder(3)]
        public int ServerId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Token = default;
            this.AccountId = default;
            this.ServerId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.A2C_GetReamKey)]
    public partial class A2C_GetReamKey : MessageObject, ISessionResponse
    {
        public static A2C_GetReamKey Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<A2C_GetReamKey>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public string RealmKey { get; set; }

        [MemoryPackOrder(4)]
        public string RealmAddress { get; set; }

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
            this.RealmAddress = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2R_LoginRealm)]
    [ResponseType(nameof(R2C_LoginRealm))]
    public partial class C2R_LoginRealm : MessageObject, ISessionRequest
    {
        public static C2R_LoginRealm Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2R_LoginRealm>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long AccountId { get; set; }

        [MemoryPackOrder(2)]
        public string RealmTokenKey { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.AccountId = default;
            this.RealmTokenKey = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.R2C_LoginRealm)]
    public partial class R2C_LoginRealm : MessageObject, ISessionResponse
    {
        public static R2C_LoginRealm Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<R2C_LoginRealm>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public string GateSessionKey { get; set; }

        [MemoryPackOrder(4)]
        public string GateAddress { get; set; }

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
            this.GateAddress = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2G_LoginGameGate)]
    [ResponseType(nameof(G2C_LoginGameGate))]
    public partial class C2G_LoginGameGate : MessageObject, ISessionRequest
    {
        public static C2G_LoginGameGate Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2G_LoginGameGate>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public string key { get; set; }

        [MemoryPackOrder(2)]
        public long RoleId { get; set; }

        [MemoryPackOrder(3)]
        public long Account { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.key = default;
            this.RoleId = default;
            this.Account = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.G2C_LoginGameGate)]
    public partial class G2C_LoginGameGate : MessageObject, ISessionResponse
    {
        public static G2C_LoginGameGate Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<G2C_LoginGameGate>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public string PlayerId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.PlayerId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2G_EnterGame)]
    [ResponseType(nameof(G2C_EnterGame))]
    public partial class C2G_EnterGame : MessageObject, ISessionRequest
    {
        public static C2G_EnterGame Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2G_EnterGame>(isFromPool);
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
    [Message(GameOuter.G2C_EnterGame)]
    public partial class G2C_EnterGame : MessageObject, ISessionResponse
    {
        public static G2C_EnterGame Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<G2C_EnterGame>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public long MyId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.MyId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2M_TestUnitNumeric)]
    [ResponseType(nameof(M2C_TestUnitNumeric))]
    public partial class C2M_TestUnitNumeric : MessageObject, ILocationRequest
    {
        public static C2M_TestUnitNumeric Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2M_TestUnitNumeric>(isFromPool);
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
    [Message(GameOuter.M2C_TestUnitNumeric)]
    public partial class M2C_TestUnitNumeric : MessageObject, ILocationResponse
    {
        public static M2C_TestUnitNumeric Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_TestUnitNumeric>(isFromPool);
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
    [Message(GameOuter.M2C_NoticeUnitNumeric)]
    public partial class M2C_NoticeUnitNumeric : MessageObject, IMessage
    {
        public static M2C_NoticeUnitNumeric Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_NoticeUnitNumeric>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public long UnitId { get; set; }

        [MemoryPackOrder(1)]
        public int NumericType { get; set; }

        [MemoryPackOrder(2)]
        public long NewValue { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.UnitId = default;
            this.NumericType = default;
            this.NewValue = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2M_AddAttributePoint)]
    [ResponseType(nameof(M2C_AddAttributePoint))]
    public partial class C2M_AddAttributePoint : MessageObject, ILocationRequest
    {
        public static C2M_AddAttributePoint Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2M_AddAttributePoint>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int NumericType { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.NumericType = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.M2C_AddAttributePoint)]
    public partial class M2C_AddAttributePoint : MessageObject, ILocationResponse
    {
        public static M2C_AddAttributePoint Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_AddAttributePoint>(isFromPool);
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
    [Message(GameOuter.C2M_StartGameLevel)]
    [ResponseType(nameof(M2C_StartGameLevel))]
    public partial class C2M_StartGameLevel : MessageObject, ILocationRequest
    {
        public static C2M_StartGameLevel Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2M_StartGameLevel>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int LevelId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.LevelId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.M2C_StartGameLevel)]
    public partial class M2C_StartGameLevel : MessageObject, ILocationResponse
    {
        public static M2C_StartGameLevel Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_StartGameLevel>(isFromPool);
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
    [Message(GameOuter.C2M_EndGameLevel)]
    [ResponseType(nameof(M2C_EndGameLevel))]
    public partial class C2M_EndGameLevel : MessageObject, ILocationRequest
    {
        public static C2M_EndGameLevel Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2M_EndGameLevel>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Round { get; set; }

        [MemoryPackOrder(2)]
        public int BattleResult { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Round = default;
            this.BattleResult = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.M2C_EndGameLevel)]
    public partial class M2C_EndGameLevel : MessageObject, ILocationResponse
    {
        public static M2C_EndGameLevel Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_EndGameLevel>(isFromPool);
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
    [Message(GameOuter.C2M_UpRoleLevel)]
    [ResponseType(nameof(M2C_UpRoleLevel))]
    public partial class C2M_UpRoleLevel : MessageObject, ILocationRequest
    {
        public static C2M_UpRoleLevel Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2M_UpRoleLevel>(isFromPool);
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
    [Message(GameOuter.M2C_UpRoleLevel)]
    public partial class M2C_UpRoleLevel : MessageObject, ILocationResponse
    {
        public static M2C_UpRoleLevel Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_UpRoleLevel>(isFromPool);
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
    [Message(GameOuter.AttributeEntryproto)]
    public partial class AttributeEntryproto : MessageObject
    {
        public static AttributeEntryproto Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<AttributeEntryproto>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public long Id { get; set; }

        [MemoryPackOrder(1)]
        public int Key { get; set; }

        [MemoryPackOrder(2)]
        public long Value { get; set; }

        [MemoryPackOrder(3)]
        public int EntryType { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.Id = default;
            this.Key = default;
            this.Value = default;
            this.EntryType = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.EuipInfoProto)]
    public partial class EuipInfoProto : MessageObject
    {
        public static EuipInfoProto Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<EuipInfoProto>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public long Id { get; set; }

        [MemoryPackOrder(1)]
        public int Score { get; set; }

        [MemoryPackOrder(2)]
        public List<AttributeEntryproto> AttributeEntryProtoList { get; set; } = new();

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.Id = default;
            this.Score = default;
            this.AttributeEntryProtoList.Clear();

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.ItemInfo)]
    public partial class ItemInfo : MessageObject
    {
        public static ItemInfo Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<ItemInfo>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public long ItemUid { get; set; }

        [MemoryPackOrder(1)]
        public int ItemConfigId { get; set; }

        [MemoryPackOrder(2)]
        public int ItemQulity { get; set; }

        [MemoryPackOrder(3)]
        public EuipInfoProto EquipInfo { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.ItemUid = default;
            this.ItemConfigId = default;
            this.ItemQulity = default;
            this.EquipInfo = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.M2C_AllItemList)]
    public partial class M2C_AllItemList : MessageObject, IMessage
    {
        public static M2C_AllItemList Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_AllItemList>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public List<ItemInfo> ItemInfoList { get; set; } = new();

        [MemoryPackOrder(1)]
        public int ContainerType { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.ItemInfoList.Clear();
            this.ContainerType = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.M2C_ItemUpdateOpInfo)]
    public partial class M2C_ItemUpdateOpInfo : MessageObject, IMessage
    {
        public static M2C_ItemUpdateOpInfo Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_ItemUpdateOpInfo>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public ItemInfo ItemInfo { get; set; }

        [MemoryPackOrder(1)]
        public int Op { get; set; }

        [MemoryPackOrder(2)]
        public int ContainerType { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.ItemInfo = default;
            this.Op = default;
            this.ContainerType = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2M_SellItem)]
    [ResponseType(nameof(M2C_SellItem))]
    public partial class C2M_SellItem : MessageObject, ILocationRequest
    {
        public static C2M_SellItem Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2M_SellItem>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long ItemUid { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.ItemUid = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.M2C_SellItem)]
    public partial class M2C_SellItem : MessageObject, ILocationResponse
    {
        public static M2C_SellItem Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_SellItem>(isFromPool);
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
    [Message(GameOuter.C2M_UnEquipItem)]
    [ResponseType(nameof(M2C_UnEquipItem))]
    public partial class C2M_UnEquipItem : MessageObject, ILocationRequest
    {
        public static C2M_UnEquipItem Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2M_UnEquipItem>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long EquipPos { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.EquipPos = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.M2C_UnEquipItem)]
    public partial class M2C_UnEquipItem : MessageObject, ILocationResponse
    {
        public static M2C_UnEquipItem Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_UnEquipItem>(isFromPool);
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
    [Message(GameOuter.C2M_EquipItem)]
    [ResponseType(nameof(M2C_EquipItem))]
    public partial class C2M_EquipItem : MessageObject, ILocationRequest
    {
        public static C2M_EquipItem Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2M_EquipItem>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long ItemUid { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.ItemUid = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.M2C_EquipItem)]
    public partial class M2C_EquipItem : MessageObject, ILocationResponse
    {
        public static M2C_EquipItem Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_EquipItem>(isFromPool);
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
    [Message(GameOuter.ProductionProto)]
    public partial class ProductionProto : MessageObject
    {
        public static ProductionProto Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<ProductionProto>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public long Id { get; set; }

        [MemoryPackOrder(1)]
        public int ConfigId { get; set; }

        [MemoryPackOrder(2)]
        public long TargetTime { get; set; }

        [MemoryPackOrder(3)]
        public long StartTime { get; set; }

        [MemoryPackOrder(4)]
        public int ProductionState { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.Id = default;
            this.ConfigId = default;
            this.TargetTime = default;
            this.StartTime = default;
            this.ProductionState = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2M_StartProduction)]
    [ResponseType(nameof(M2C_StartProduction))]
    public partial class C2M_StartProduction : MessageObject, ILocationRequest
    {
        public static C2M_StartProduction Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2M_StartProduction>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int ConfigId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.ConfigId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.M2C_StartProduction)]
    public partial class M2C_StartProduction : MessageObject, ILocationResponse
    {
        public static M2C_StartProduction Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_StartProduction>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public ProductionProto ProductionProto { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.ProductionProto = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2M_ReceiveProduction)]
    [ResponseType(nameof(M2C_ReceiveProduction))]
    public partial class C2M_ReceiveProduction : MessageObject, ILocationRequest
    {
        public static C2M_ReceiveProduction Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2M_ReceiveProduction>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public long ProductionId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.ProductionId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.M2C_ReceiveProduction)]
    public partial class M2C_ReceiveProduction : MessageObject, ILocationResponse
    {
        public static M2C_ReceiveProduction Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_ReceiveProduction>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public ProductionProto ProductionProto { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.ProductionProto = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.M2C_AllproductionList)]
    public partial class M2C_AllproductionList : MessageObject, IMessage
    {
        public static M2C_AllproductionList Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_AllproductionList>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public List<ProductionProto> ProductionProtoList { get; set; } = new();

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.ProductionProtoList.Clear();

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.TaskInfoProto)]
    public partial class TaskInfoProto : MessageObject
    {
        public static TaskInfoProto Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<TaskInfoProto>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int ConfigId { get; set; }

        [MemoryPackOrder(1)]
        public int TaskState { get; set; }

        [MemoryPackOrder(2)]
        public int TaskProgress { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.ConfigId = default;
            this.TaskState = default;
            this.TaskProgress = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.M2C_UpdateTaskInfo)]
    public partial class M2C_UpdateTaskInfo : MessageObject, IMessage
    {
        public static M2C_UpdateTaskInfo Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_UpdateTaskInfo>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public TaskInfoProto TaskInfoProto { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.TaskInfoProto = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.M2C_AllTaskInfoList)]
    public partial class M2C_AllTaskInfoList : MessageObject, IMessage
    {
        public static M2C_AllTaskInfoList Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_AllTaskInfoList>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public List<TaskInfoProto> TaskInfoProtoLis { get; set; } = new();

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.TaskInfoProtoLis.Clear();

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2M_RecieveTaskreward)]
    [ResponseType(nameof(M2C_RecieveTaskreward))]
    public partial class C2M_RecieveTaskreward : MessageObject, ILocationRequest
    {
        public static C2M_RecieveTaskreward Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2M_RecieveTaskreward>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int TaskConfigId { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.TaskConfigId = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.M2C_RecieveTaskreward)]
    public partial class M2C_RecieveTaskreward : MessageObject, ILocationResponse
    {
        public static M2C_RecieveTaskreward Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<M2C_RecieveTaskreward>(isFromPool);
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
    [Message(GameOuter.RankInfoProto)]
    public partial class RankInfoProto : MessageObject
    {
        public static RankInfoProto Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<RankInfoProto>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public long Id { get; set; }

        [MemoryPackOrder(1)]
        public long UnitId { get; set; }

        [MemoryPackOrder(2)]
        public string Name { get; set; }

        [MemoryPackOrder(3)]
        public int Count { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.Id = default;
            this.UnitId = default;
            this.Name = default;
            this.Count = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2Rank_GetRansInfo)]
    [ResponseType(nameof(Rank2C_GetRansInfo))]
    public partial class C2Rank_GetRansInfo : MessageObject, ILocationRequest
    {
        public static C2Rank_GetRansInfo Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2Rank_GetRansInfo>(isFromPool);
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
    [Message(GameOuter.Rank2C_GetRansInfo)]
    public partial class Rank2C_GetRansInfo : MessageObject, ILocationResponse
    {
        public static Rank2C_GetRansInfo Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<Rank2C_GetRansInfo>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public List<RankInfoProto> RankInfoProtoList { get; set; } = new();

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.RankInfoProtoList.Clear();

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.C2Chat_SendChatInfo)]
    [ResponseType(nameof(Chat2C_SendChatInfo))]
    public partial class C2Chat_SendChatInfo : MessageObject, ILocationRequest
    {
        public static C2Chat_SendChatInfo Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<C2Chat_SendChatInfo>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public string ChatMessage { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.ChatMessage = default;

            ObjectPool.Recycle(this);
        }
    }

    [MemoryPackable]
    [Message(GameOuter.Chat2C_SendChatInfo)]
    public partial class Chat2C_SendChatInfo : MessageObject, ILocationResponse
    {
        public static Chat2C_SendChatInfo Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<Chat2C_SendChatInfo>(isFromPool);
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
    [Message(GameOuter.Chat2C_NoticeChatInfo)]
    public partial class Chat2C_NoticeChatInfo : MessageObject, IMessage
    {
        public static Chat2C_NoticeChatInfo Create(bool isFromPool = false)
        {
            return ObjectPool.Fetch<Chat2C_NoticeChatInfo>(isFromPool);
        }

        [MemoryPackOrder(0)]
        public int RpcId { get; set; }

        [MemoryPackOrder(1)]
        public int Error { get; set; }

        [MemoryPackOrder(2)]
        public string Message { get; set; }

        [MemoryPackOrder(3)]
        public string Name { get; set; }

        [MemoryPackOrder(4)]
        public string ChatMessage { get; set; }

        public override void Dispose()
        {
            if (!this.IsFromPool)
            {
                return;
            }

            this.RpcId = default;
            this.Error = default;
            this.Message = default;
            this.Name = default;
            this.ChatMessage = default;

            ObjectPool.Recycle(this);
        }
    }

    public static class GameOuter
    {
        public const ushort Main2NetClient_LoginAccount = 12001;
        public const ushort NetClient2Main_LoginAccount = 12002;
        public const ushort Main2NetClient_EnterGame = 12003;
        public const ushort NetClient2Main_EnterGame = 12004;
        public const ushort C2A_LoginAccount = 12005;
        public const ushort A2C_LoginAccount = 12006;
        public const ushort A2C_Disconnect = 12007;
        public const ushort ServerInfoProto = 12008;
        public const ushort C2A_GetServerInfos = 12009;
        public const ushort A2C_GetServerInfos = 12010;
        public const ushort RoleInfoProto = 12011;
        public const ushort C2A_CreateRole = 12012;
        public const ushort A2C_CreateRole = 12013;
        public const ushort C2A_GetRoles = 12014;
        public const ushort A2C_GetRoles = 12015;
        public const ushort C2A_DeletRole = 12016;
        public const ushort A2C_DeletRole = 12017;
        public const ushort C2A_GetRealmKey = 12018;
        public const ushort A2C_GetReamKey = 12019;
        public const ushort C2R_LoginRealm = 12020;
        public const ushort R2C_LoginRealm = 12021;
        public const ushort C2G_LoginGameGate = 12022;
        public const ushort G2C_LoginGameGate = 12023;
        public const ushort C2G_EnterGame = 12024;
        public const ushort G2C_EnterGame = 12025;
        public const ushort C2M_TestUnitNumeric = 12026;
        public const ushort M2C_TestUnitNumeric = 12027;
        public const ushort M2C_NoticeUnitNumeric = 12028;
        public const ushort C2M_AddAttributePoint = 12029;
        public const ushort M2C_AddAttributePoint = 12030;
        public const ushort C2M_StartGameLevel = 12031;
        public const ushort M2C_StartGameLevel = 12032;
        public const ushort C2M_EndGameLevel = 12033;
        public const ushort M2C_EndGameLevel = 12034;
        public const ushort C2M_UpRoleLevel = 12035;
        public const ushort M2C_UpRoleLevel = 12036;
        public const ushort AttributeEntryproto = 12037;
        public const ushort EuipInfoProto = 12038;
        public const ushort ItemInfo = 12039;
        public const ushort M2C_AllItemList = 12040;
        public const ushort M2C_ItemUpdateOpInfo = 12041;
        public const ushort C2M_SellItem = 12042;
        public const ushort M2C_SellItem = 12043;
        public const ushort C2M_UnEquipItem = 12044;
        public const ushort M2C_UnEquipItem = 12045;
        public const ushort C2M_EquipItem = 12046;
        public const ushort M2C_EquipItem = 12047;
        public const ushort ProductionProto = 12048;
        public const ushort C2M_StartProduction = 12049;
        public const ushort M2C_StartProduction = 12050;
        public const ushort C2M_ReceiveProduction = 12051;
        public const ushort M2C_ReceiveProduction = 12052;
        public const ushort M2C_AllproductionList = 12053;
        public const ushort TaskInfoProto = 12054;
        public const ushort M2C_UpdateTaskInfo = 12055;
        public const ushort M2C_AllTaskInfoList = 12056;
        public const ushort C2M_RecieveTaskreward = 12057;
        public const ushort M2C_RecieveTaskreward = 12058;
        public const ushort RankInfoProto = 12059;
        public const ushort C2Rank_GetRansInfo = 12060;
        public const ushort Rank2C_GetRansInfo = 12061;
        public const ushort C2Chat_SendChatInfo = 12062;
        public const ushort Chat2C_SendChatInfo = 12063;
        public const ushort Chat2C_NoticeChatInfo = 12064;
    }
}