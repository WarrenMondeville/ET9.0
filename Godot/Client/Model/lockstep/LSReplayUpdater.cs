namespace Lemon.Client
{
    /// <summary>
    /// 录像回放驱动器：按录像里的每帧输入推进 LSWorld。
    /// </summary>
    public partial class LSReplayUpdater: Entity, IAwake, IUpdate
    {
        public int ReplaySpeed { get; set; } = 1;

        public void Awake()
        {
        }

        public void Update()
        {
            Room room = this.GetParent<Room>();
            long timeNow = TimeInfo.Instance.ServerNow();

            int i = 0;
            while (true)
            {
                if (room.AuthorityFrame + 1 >= room.Replay.FrameInputs.Count)
                {
                    break;
                }

                if (timeNow < room.FixedTimeCounter.FrameTime(room.AuthorityFrame + 1))
                {
                    break;
                }

                ++room.AuthorityFrame;

                OneFrameInputs oneFrameInputs = room.Replay.FrameInputs[room.AuthorityFrame];

                room.Update(oneFrameInputs);
                room.SpeedMultiply = ++i;

                long timeNow2 = TimeInfo.Instance.ServerNow();
                if (timeNow2 - timeNow > 5)
                {
                    break;
                }
            }
        }

        public void ChangeReplaySpeed()
        {
            Room room = this.GetParent<Room>();
            if (this.ReplaySpeed == 8)
            {
                this.ReplaySpeed = 1;
            }
            else
            {
                this.ReplaySpeed *= 2;
            }

            int updateInterval = LSConstValue.UpdateInterval / this.ReplaySpeed;
            room.FixedTimeCounter.ChangeInterval(updateInterval, room.AuthorityFrame);
        }
    }
}
