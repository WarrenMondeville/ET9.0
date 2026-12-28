using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Client
{
    public static partial class EnterMapHelper
    {
        /// <summary>
        /// 请求匹配。匹配成功后服务端会下发 Match2G_NotifyMatchSuccess，
        /// 由 Match2G_NotifyMatchSuccessHandler 切到帧同步房间。
        /// </summary>
        public static async UniTask Match(Fiber fiber)
        {
            try
            {
                await fiber.Root.GetNode<ClientSenderNode>().Call(C2G_Match.Create());
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }
}
