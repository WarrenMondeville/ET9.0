using System;
using System.Collections.Generic;
using Unity.Mathematics;

namespace ET
{
    [EnableMethod]
    [ComponentOf(typeof(Unit))]
    public partial class MoveComponent: Entity, IAwake, IDestroy
    {
        public float3 PreTarget
        {
            get
            {
                return this.Targets[this.N - 1];
            }
        }

        public float3 NextTarget
        {
            get
            {
                return this.Targets[this.N];
            }
        }

        // 开启移动协程的时间
        public long BeginTime;

        // 每个点的开始时间
        public long StartTime { get; set; }

        // 开启移动协程的Unit的位置
        public float3 StartPos;

        public float3 RealPos
        {
            get
            {
                return this.Targets[0];
            }
        }

        private long needTime;

        public long NeedTime
        {
            get
            {
                return this.needTime;
            }
            set
            {
                this.needTime = value;
            }
        }

        public long MoveTimer;

        public float Speed; // m/s

        public ETTask<bool> tcs;

        public List<float3> Targets = new List<float3>();

        public float3 FinalTarget
        {
            get
            {
                return this.Targets[this.Targets.Count - 1];
            }
        }

        public int N;

        public int TurnTime;

        public bool IsTurnHorizontal;

        public quaternion From;

        public quaternion To;

                [Invoke(TimerInvokeType.MoveTimer)]
                public class MoveTimerHandler: ATimer<MoveComponent>
                {
                    protected override void Run(MoveComponent self)
                    {
                        try
                        {
                            self.MoveForward(true);
                        }
                        catch (Exception e)
                        {
                            Log.Error($"move timer error: {self.Id}\n{e}");
                        }
                    }
                }

        private void Destroy()
        {
            this.MoveFinish(false);
        }

        private void Awake()
        {
            this.StartTime = 0;
            this.StartPos = float3.zero;
            this.NeedTime = 0;
            this.MoveTimer = 0;
            this.tcs = null;
            this.Targets.Clear();
            this.Speed = 0;
            this.N = 0;
            this.TurnTime = 0;
        }

        public bool IsArrived()
        {
            return this.Targets.Count == 0;
        }

        public bool ChangeSpeed(float speed)
        {
            if (this.IsArrived())
            {
                return false;
            }

            if (speed < 0.0001)
            {
                return false;
            }

            Unit unit = this.GetParent<Unit>();

            using ListComponent<float3> path = ListComponent<float3>.Create();

            this.MoveForward(false);

            path.Add(unit.Position); // 第一个是Unit的pos
            for (int i = this.N; i < this.Targets.Count; ++i)
            {
                path.Add(this.Targets[i]);
            }
            this.MoveToAsync(path, speed).NoContext();
            return true;
        }

        // 该方法不需要用cancelToken的方式取消，因为即使不传入cancelToken，多次调用该方法也要取消之前的移动协程,上层可以stop取消
        public async ETTask<bool> MoveToAsync(List<float3> target, float speed, int turnTime = 100)
        {
            this.Stop(false);

            foreach (float3 v in target)
            {
                this.Targets.Add(v);
            }

            this.IsTurnHorizontal = true;
            this.TurnTime = turnTime;
            this.Speed = speed;
            this.tcs = ETTask<bool>.Create(true);

            EventSystem.Instance.Publish(this.Scene(), new MoveStart() {Unit = this.GetParent<Unit>()});

            this.StartMove();

            bool moveRet = await this.tcs;

            if (moveRet)
            {
                EventSystem.Instance.Publish(this.Scene(), new MoveStop() {Unit = this.GetParent<Unit>()});
            }
            return moveRet;
        }

        // ret: 停止的时候，移动协程的返回值
        private void MoveForward(bool ret)
        {
            Unit unit = this.GetParent<Unit>();

            long timeNow = TimeInfo.Instance.ClientNow();
            long moveTime = timeNow - this.StartTime;

            while (true)
            {
                if (moveTime <= 0)
                {
                    return;
                }

                // 计算位置插值
                if (moveTime >= this.NeedTime)
                {
                    unit.Position = this.NextTarget;
                    if (this.TurnTime > 0)
                    {
                        unit.Rotation = this.To;
                    }
                }
                else
                {
                    // 计算位置插值
                    float amount = moveTime * 1f / this.NeedTime;
                    if (amount > 0)
                    {
                        float3 newPos = math.lerp(this.StartPos, this.NextTarget, amount);
                        unit.Position = newPos;
                    }

                    // 计算方向插值
                    if (this.TurnTime > 0)
                    {
                        amount = moveTime * 1f / this.TurnTime;
                        if (amount > 1)
                        {
                            amount = 1f;
                        }
                        quaternion q = math.slerp(this.From, this.To, amount);
                        unit.Rotation = q;
                    }
                }

                moveTime -= this.NeedTime;

                // 表示这个点还没走完，等下一帧再来
                if (moveTime < 0)
                {
                    return;
                }

                // 到这里说明这个点已经走完

                // 如果是最后一个点
                if (this.N >= this.Targets.Count - 1)
                {
                    unit.Position = this.NextTarget;
                    unit.Rotation = this.To;

                    this.MoveFinish(ret);
                    return;
                }

                this.SetNextTarget();
            }
        }

        private void StartMove()
        {
            this.BeginTime = TimeInfo.Instance.ClientNow();
            this.StartTime = this.BeginTime;
            this.SetNextTarget();

            this.MoveTimer = this.Root().GetComponent<TimerComponent>().NewFrameTimer(TimerInvokeType.MoveTimer, this);
        }

        private void SetNextTarget()
        {

            Unit unit = this.GetParent<Unit>();

            ++this.N;

            // 时间计算用服务端的位置, 但是移动要用客户端的位置来插值
            float3 v = this.GetFaceV();
            float distance = math.length(v);

            // 插值的起始点要以unit的真实位置来算
            this.StartPos = unit.Position;

            this.StartTime += this.NeedTime;

            this.NeedTime = (long) (distance / this.Speed * 1000);

            if (this.TurnTime > 0)
            {
                // 要用unit的位置
                float3 faceV = this.GetFaceV();
                if (math.lengthsq(faceV) < 0.0001f)
                {
                    return;
                }
                this.From = unit.Rotation;

                if (this.IsTurnHorizontal)
                {
                    faceV.y = 0;
                }

                if (Math.Abs(faceV.x) > 0.01 || Math.Abs(faceV.z) > 0.01)
                {
                    this.To = quaternion.LookRotation(faceV, math.up());
                }

                return;
            }

            if (this.TurnTime == 0) // turn time == 0 立即转向
            {
                float3 faceV = this.GetFaceV();
                if (this.IsTurnHorizontal)
                {
                    faceV.y = 0;
                }

                if (Math.Abs(faceV.x) > 0.01 || Math.Abs(faceV.z) > 0.01)
                {
                    this.To = quaternion.LookRotation(faceV, math.up());
                    unit.Rotation = this.To;
                }
            }
        }

        private float3 GetFaceV()
        {
            return this.NextTarget - this.PreTarget;
        }

        public bool FlashTo(float3 target)
        {
            Unit unit = this.GetParent<Unit>();
            unit.Position = target;
            return true;
        }

        // ret: 停止的时候，移动协程的返回值
        public void Stop(bool ret)
        {
            if (this.Targets.Count > 0)
            {
                this.MoveForward(ret);
            }

            this.MoveFinish(ret);
        }

        private void MoveFinish(bool ret)
        {
            if (this.StartTime == 0)
            {
                return;
            }

            this.StartTime = 0;
            this.StartPos = float3.zero;
            this.BeginTime = 0;
            this.NeedTime = 0;
            this.Targets.Clear();
            this.Speed = 0;
            this.N = 0;
            this.TurnTime = 0;
            this.IsTurnHorizontal = false;
            this.Root().GetComponent<TimerComponent>()?.Remove(ref this.MoveTimer);

            if (this.tcs != null)
            {
                var tcs = this.tcs;
                this.tcs = null;
                tcs.SetResult(ret);
            }
        }

        public class MoveComponent_DestroySystem: DestroySystem<MoveComponent>
        {
            protected override void Destroy(MoveComponent self)
            {
                self.Destroy();
            }
        }

        public class MoveComponent_AwakeSystem: AwakeSystem<MoveComponent>
        {
            protected override void Awake(MoveComponent self)
            {
                self.Awake();
            }
        }

    }
}