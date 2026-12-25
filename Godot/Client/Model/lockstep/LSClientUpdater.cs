using TrueSync;

namespace ET.Client
{
    /// <summary>
    /// 客户端帧同步驱动器：按 FixedTimeCounter 逐帧预测、发输入、算 hash。
    /// 原 package 是 LSClientUpdaterSystem 静态扩展，这里按本仓库约定实现到实体自身。
    /// </summary>
    public partial class LSClientUpdater: Entity, IAwake, IUpdate
    {
        public LSInput Input = new();

        public long MyId { get; set; }

        public void Awake()
        {
            Room room = this.GetParent<Room>();
            this.MyId = room.Root().GetComponent<PlayerComponent>().MyId;
        }

        public void Update()
        {
            Room room = this.GetParent<Room>();
            long timeNow = TimeInfo.Instance.ServerNow();
            Scene root = room.Root();

            int i = 0;
            while (true)
            {
                if (timeNow < room.FixedTimeCounter.FrameTime(room.PredictionFrame + 1))
                {
                    return;
                }

                // 最多只预测5帧
                if (room.PredictionFrame - room.AuthorityFrame > 5)
                {
                    return;
                }

                ++room.PredictionFrame;
                OneFrameInputs oneFrameInputs = this.GetOneFrameMessages(room.PredictionFrame);

                room.Update(oneFrameInputs);
                room.SendHash(room.PredictionFrame);

                room.SpeedMultiply = ++i;

                FrameMessage frameMessage = FrameMessage.Create();
                frameMessage.Frame = room.PredictionFrame;
                frameMessage.Input = this.Input;
                root.GetComponent<ClientSenderComponent>().Send(frameMessage);

                long timeNow2 = TimeInfo.Instance.ServerNow();
                if (timeNow2 - timeNow > 5)
                {
                    break;
                }
            }
        }

        private OneFrameInputs GetOneFrameMessages(int frame)
        {
            Room room = this.GetParent<Room>();
            FrameBuffer frameBuffer = room.FrameBuffer;

            if (frame <= room.AuthorityFrame)
            {
                return frameBuffer.FrameInputs(frame);
            }

            // predict
            OneFrameInputs predictionFrame = frameBuffer.FrameInputs(frame);

            frameBuffer.MoveForward(frame);
            if (frameBuffer.CheckFrame(room.AuthorityFrame))
            {
                OneFrameInputs authorityFrame = frameBuffer.FrameInputs(room.AuthorityFrame);
                authorityFrame.CopyTo(predictionFrame);
            }
            predictionFrame.Inputs[this.MyId] = this.Input;

            return predictionFrame;
        }
    }
}
