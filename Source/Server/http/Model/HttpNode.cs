using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Net;
using System;

namespace Lemon.Server
{
    /// <summary>
    /// http请求分发器
    /// </summary>
    public partial class HttpNode: Entity, IAwake<string>, IDestroy
    {
        public HttpListener Listener;

        public void Awake(string address)
        {
            try
            {
                this.Listener = new HttpListener();

                foreach (string s in address.Split(';'))
                {
                    if (s.Trim() == "")
                    {
                        continue;
                    }
                    this.Listener.Prefixes.Add(s);
                }

                this.Listener.Start();

                this.Accept().Forget();
            }
            catch (HttpListenerException e)
            {
                throw new Exception($"请先在cmd中运行: netsh http add urlacl url={address} user=Everyone", e);
            }
        }

        public void Destroy()
        {
            this.Listener.Stop();
            this.Listener.Close();
        }

        private async UniTask Accept()
        {
            long instanceId = this.InstanceId;
            while (this.InstanceId == instanceId)
            {
                try
                {
                    HttpListenerContext context = await this.Listener.GetContextAsync();
                    this.Handle(context).Forget();
                }
                catch (ObjectDisposedException)
                {
                }
                catch (Exception e)
                {
                    Log.Error(e);
                }
            }
        }

        private async UniTask Handle(HttpListenerContext context)
        {
            try
            {
                IHttpHandler handler = HttpDispatcher.Instance.Get(this.IScene.SceneType, context.Request.Url.AbsolutePath);
                await handler.Handle(this.Scene(), context);
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
            finally
            {
                context.Response.Close();
            }

        }


    }
}