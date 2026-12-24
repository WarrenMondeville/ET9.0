using System;

using UnityEngine;
using UnityEngine.InputSystem;

namespace ET.Client
{
	public partial class OperaComponent: Entity, IAwake, IUpdate
    {
        public Vector3 ClickPoint;

	    public int mapMask;

        public void Awake()
        {
            this.mapMask = LayerMask.GetMask("Map");
        }

        public void Update()
        {
            if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            {
                Vector2 screenPosition = Mouse.current.position.ReadValue();
                Ray ray = Camera.main.ScreenPointToRay(new Vector3(screenPosition.x, screenPosition.y, 0));
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 1000, this.mapMask))
                {
                    C2M_PathfindingResult c2MPathfindingResult = C2M_PathfindingResult.Create();
                    c2MPathfindingResult.Position = hit.point;
                    this.Root().GetComponent<ClientSenderComponent>().Send(c2MPathfindingResult);
                }
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.rKey.wasPressedThisFrame)
            {
                CodeLoader.Instance.Reload();
            }

            if (keyboard.qKey.wasPressedThisFrame)
            {
                this.Test1().NoContext();
            }

            if (keyboard.wKey.wasPressedThisFrame)
            {
                this.Test2().NoContext();
            }

            if (keyboard.aKey.wasPressedThisFrame)
            {
                this.TestCancelAfter().WithContext(new ETCancellationToken());
            }

            if (keyboard.tKey.wasPressedThisFrame)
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


    }
}
