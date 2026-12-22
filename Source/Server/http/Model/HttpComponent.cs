using System.Collections.Generic;
using System.Net;
using System;

namespace ET.Server
{
    /// <summary>
    /// http请求分发器
    /// </summary>
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class HttpComponent: Entity, IAwake<string>, IDestroy
    {
        public HttpListener Listener;

        private void Awake(string address)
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

                this.Accept().NoContext();
            }
            catch (HttpListenerException e)
            {
                throw new Exception($"请先在cmd中运行: netsh http add urlacl url={address} user=Everyone", e);
            }
        }

        private void Destroy()
        {
            this.Listener.Stop();
            this.Listener.Close();
        }

        private async ETTask Accept()
        {
            long instanceId = this.InstanceId;
            while (this.InstanceId == instanceId)
            {
                try
                {
                    HttpListenerContext context = await this.Listener.GetContextAsync();
                    this.Handle(context).NoContext();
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

        private async ETTask Handle(HttpListenerContext context)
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

        public class HttpComponent_string_AwakeSystem: AwakeSystem<HttpComponent, string>
        {
            protected override void Awake(HttpComponent self, string address)
            {
                self.Awake(address);
            }
        }

        public class HttpComponent_DestroySystem: DestroySystem<HttpComponent>
        {
            protected override void Destroy(HttpComponent self)
            {
                self.Destroy();
            }
        }
    }
}