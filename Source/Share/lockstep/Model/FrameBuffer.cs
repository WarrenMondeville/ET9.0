using System;
using System.Collections.Generic;
using System.IO;

namespace Lemon
{
    /// <summary>
    /// 帧输入与快照的环形缓冲。每帧保存一份 LSWorld 的 Bson 快照 + hash，
    /// 客户端回滚时从快照反序列化，服务端用 hash 校验确定性。
    /// </summary>
    public class FrameBuffer: Object
    {
        public int MaxFrame { get; private set; }
        private readonly List<OneFrameInputs> frameInputs;
        private readonly List<byte[]> snapshots;
        private readonly List<long> hashs;

        public FrameBuffer(int frame = 0, int capacity = LSConstValue.FrameCountPerSecond * 60)
        {
            this.MaxFrame = frame + LSConstValue.FrameCountPerSecond * 30;
            this.frameInputs = new List<OneFrameInputs>(capacity);
            this.snapshots = new List<byte[]>(capacity);
            this.hashs = new List<long>(capacity);

            for (int i = 0; i < capacity; ++i)
            {
                this.hashs.Add(0);
                this.frameInputs.Add(OneFrameInputs.Create());
                this.snapshots.Add(Array.Empty<byte>());
            }
        }

        public void SetHash(int frame, long hash)
        {
            EnsureFrame(frame);
            this.hashs[frame % this.frameInputs.Capacity] = hash;
        }

        public long GetHash(int frame)
        {
            EnsureFrame(frame);
            return this.hashs[frame % this.frameInputs.Capacity];
        }

        public bool CheckFrame(int frame)
        {
            if (frame < 0)
            {
                return false;
            }

            if (frame > this.MaxFrame)
            {
                return false;
            }

            return true;
        }

        private void EnsureFrame(int frame)
        {
            if (!CheckFrame(frame))
            {
                throw new Exception($"frame out: {frame}, maxframe: {this.MaxFrame}");
            }
        }

        public OneFrameInputs FrameInputs(int frame)
        {
            EnsureFrame(frame);
            OneFrameInputs oneFrameInputs = this.frameInputs[frame % this.frameInputs.Capacity];
            return oneFrameInputs;
        }

        public void MoveForward(int frame)
        {
            if (this.MaxFrame - frame > LSConstValue.FrameCountPerSecond) // 至少留出1秒的空间
            {
                return;
            }

            ++this.MaxFrame;

            OneFrameInputs oneFrameInputs = this.FrameInputs(this.MaxFrame);
            oneFrameInputs.Inputs.Clear();
        }

        public void SetSnapshot(int frame, byte[] bytes)
        {
            EnsureFrame(frame);
            this.snapshots[frame % this.snapshots.Capacity] = bytes;
        }

        public byte[] Snapshot(int frame)
        {
            EnsureFrame(frame);
            return this.snapshots[frame % this.snapshots.Capacity];
        }
    }
}
