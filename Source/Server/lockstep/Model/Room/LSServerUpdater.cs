namespace Lemon.Server
{
    /// <summary>
    /// 服务端帧驱动器：每 UpdateInterval 推一帧，把这一帧的输入广播给客户端并推进 LSWorld。
    /// </summary>
    public partial class LSServerUpdater: Entity, IAwake, IUpdate
    {
        public void Awake()
        {
        }

        public void Update()
        {
            Room room = this.GetParent<Room>();
            long timeNow = TimeInfo.Instance.ServerNow();

            int frame = room.AuthorityFrame + 1;
            if (timeNow < room.FixedTimeCounter.FrameTime(frame))
            {
                return;
            }

            OneFrameInputs oneFrameInputs = this.GetOneFrameMessage(frame);
            ++room.AuthorityFrame;

            OneFrameInputs sendInput = OneFrameInputs.Create();
            oneFrameInputs.CopyTo(sendInput);

            RoomMessageHelper.BroadCast(room, sendInput);

            room.Update(oneFrameInputs);
        }

        private OneFrameInputs GetOneFrameMessage(int frame)
        {
            Room room = this.GetParent<Room>();
            FrameBuffer frameBuffer = room.FrameBuffer;
            OneFrameInputs oneFrameInputs = frameBuffer.FrameInputs(frame);
            frameBuffer.MoveForward(frame);

            if (oneFrameInputs.Inputs.Count == LSConstValue.MatchCount)
            {
                return oneFrameInputs;
            }

            OneFrameInputs preFrameInputs = null;
            if (frameBuffer.CheckFrame(frame - 1))
            {
                preFrameInputs = frameBuffer.FrameInputs(frame - 1);
            }

            // 有人输入的消息没过来，给他使用上一帧的操作
            foreach (long playerId in room.PlayerIds)
            {
                if (oneFrameInputs.Inputs.ContainsKey(playerId))
                {
                    continue;
                }

                if (preFrameInputs != null && preFrameInputs.Inputs.TryGetValue(playerId, out LSInput input))
                {
                    // 使用上一帧的输入
                    oneFrameInputs.Inputs[playerId] = input;
                }
                else
                {
                    oneFrameInputs.Inputs[playerId] = new LSInput();
                }
            }

            return oneFrameInputs;
        }
    }
}
