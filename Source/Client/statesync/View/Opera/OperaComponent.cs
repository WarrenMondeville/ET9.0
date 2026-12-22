using System;

using UnityEngine;

namespace ET.Client
{
	[EnableMethod]
	[ComponentOf(typeof(Scene))]
	public partial class OperaComponent: Entity, IAwake, IUpdate
    {
        public Vector3 ClickPoint;

	    public int mapMask;

        private void Awake()
        {
            this.mapMask = LayerMask.GetMask("Map");
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(1))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 1000, this.mapMask))
                {
                    C2M_PathfindingResult c2MPathfindingResult = C2M_PathfindingResult.Create();
                    c2MPathfindingResult.Position = hit.point;
                    this.Root().GetComponent<ClientSenderComponent>().Send(c2MPathfindingResult);
                }
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                CodeLoader.Instance.Reload();
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                this.Test1().NoContext();
            }

            if (Input.GetKeyDown(KeyCode.W))
            {
                this.Test2().NoContext();
            }

            if (Input.GetKeyDown(KeyCode.A))
            {
                this.TestCancelAfter().WithContext(new ETCancellationToken());
            }

            if (Input.GetKeyDown(KeyCode.T))
            {
                C2M_TransferMap c2MTransferMap = C2M_TransferMap.Create();
                this.Root().GetComponent<ClientSenderComponent>().Call(c2MTransferMap).NoContext();
            }
        }

        private async ETTask Test1()
        {
            Log.Debug($"Croutine 1 start1 ");
            using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(1, 20000, 3000))
            {
                await this.Root().GetComponent<TimerComponent>().WaitAsync(6000);
            }

            Log.Debug($"Croutine 1 end1");
        }

        private async ETTask Test2()
        {
            ETCancellationToken oldCancellationToken = await ETTaskHelper.GetContextAsync<ETCancellationToken>();
            Log.Debug($"Croutine 2 start2");
            using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(1, 20000, 3000))
            {
                await this.Root().GetComponent<TimerComponent>().WaitAsync(1000);
            }
            Log.Debug($"Croutine 2 end2");
        }

        private async ETTask TestCancelAfter()
        {
            ETCancellationToken oldCancellationToken = await ETTaskHelper.GetContextAsync<ETCancellationToken>();

            Log.Debug($"TestCancelAfter start");
            ETCancellationToken newCancellationToken = new();
            await this.Root().GetComponent<TimerComponent>().WaitAsync(3000).TimeoutAsync(newCancellationToken, 1000);
            if (newCancellationToken.IsCancel())
            {
                Log.Debug($"TestCancelAfter newCancellationToken is cancel!");
            }

            if (oldCancellationToken != null && !oldCancellationToken.IsCancel())
            {
                Log.Debug($"TestCancelAfter oldCancellationToken is not cancel!");
            }
            Log.Debug($"TestCancelAfter end");
        }

        public class OperaComponent_AwakeSystem: AwakeSystem<OperaComponent>
        {
            protected override void Awake(OperaComponent self)
            {
                self.Awake();
            }
        }

        public class OperaComponent_UpdateSystem: UpdateSystem<OperaComponent>
        {
            protected override void Update(OperaComponent self)
            {
                self.Update();
            }
        }
    }
}
