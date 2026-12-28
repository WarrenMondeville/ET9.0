using Cysharp.Threading.Tasks;
using System;
using System.Threading.Tasks;

namespace Lemon.Client
{
    public static class NumericHelper
    {
        public static async UniTask<int> TestUpdateNumeric(Scene zoneScene)
        {
            M2C_TestUnitNumeric m2CTestUnitNumeric = null;
            try
            {
                m2CTestUnitNumeric = await zoneScene.GetNode<ClientSenderNode>().Call(C2M_TestUnitNumeric.Create()) as M2C_TestUnitNumeric;
            }
            catch (Exception e)
            {
               Log.Error(e.ToString());
               return ErrorCode.ERR_NetWorkError;
            }

            if (m2CTestUnitNumeric.Error!= ErrorCode.ERR_Success)
            {
                Log.Error(m2CTestUnitNumeric.Error.ToString());
                return m2CTestUnitNumeric.Error;
            }

            return ErrorCode.ERR_Success;
        }

        public static async UniTask<int> RequestAddAttributePoint(Scene zoneScene, int numbericType)
        {
            M2C_AddAttributePoint m2CAddAttributePoint = null;
            try
            {
                m2CAddAttributePoint =
                        await zoneScene.GetNode<ClientSenderNode>().Call(C2M_AddAttributePoint.Create().With(__m => { __m.NumericType = numbericType; })) as M2C_AddAttributePoint;
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                return ErrorCode.ERR_NetWorkError;
            }

            if (m2CAddAttributePoint.Error!= ErrorCode.ERR_Success)
            {
                Log.Error(m2CAddAttributePoint.Error.ToString());
                return m2CAddAttributePoint.Error;
            }

            return ErrorCode.ERR_Success;
        }

        public static async UniTask<int> RequestUpRoleLevel(Scene zoneScene)
        {
            M2C_UpRoleLevel m2CUpRoleLevel = null;
            try
            {
                m2CUpRoleLevel = await zoneScene.GetNode<ClientSenderNode>().Call(C2M_UpRoleLevel.Create()) as M2C_UpRoleLevel;
            }
            catch (Exception e)
            {
               Log.Error(e.ToString());
               return ErrorCode.ERR_NetWorkError;
            }

            if (m2CUpRoleLevel.Error!= ErrorCode.ERR_Success)
            {
                Log.Error(m2CUpRoleLevel.Error.ToString());
                return m2CUpRoleLevel.Error;
            }
            return ErrorCode.ERR_Success;
        }
    }
}