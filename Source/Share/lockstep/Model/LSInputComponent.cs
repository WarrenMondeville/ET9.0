using MongoDB.Bson.Serialization.Attributes;
using TrueSync;

namespace ET
{
    /// <summary>
    /// 单位的每帧输入。
    ///
    /// 注意 LSInput 里是 TrueSync 的定点结构体，Bson 无法反序列化「没有 creator 的结构体 class map」，
    /// 所以快照（RoomSystem.SaveLSWorld 走 Bson）里把输入拆成 long/int 存，属性 LSInput 只做转换。
    /// </summary>
    public partial class LSInputComponent: LSEntity, ILSUpdate, ISerializeToEntity
    {
        [BsonIgnore]
        public LSInput LSInput
        {
            get
            {
                LSInput input = new();
                input.V = new TSVector2(FP.FromRaw(this.inputVX), FP.FromRaw(this.inputVY));
                input.Button = this.inputButton;
                return input;
            }
            set
            {
                this.inputVX = value.V.x.RawValue;
                this.inputVY = value.V.y.RawValue;
                this.inputButton = value.Button;
            }
        }

        [BsonElement]
        private long inputVX;

        [BsonElement]
        private long inputVY;

        [BsonElement]
        private int inputButton;

        public void LSUpdate()
        {
            LSUnit unit = this.GetParent<LSUnit>();

            TSVector2 v2 = this.LSInput.V * 6 * 50 / 1000;
            if (v2.LengthSquared() < 0.0001f)
            {
                return;
            }

            TSVector oldPos = unit.Position;
            unit.Position += new TSVector(v2.x, 0, v2.y);
            unit.Forward = unit.Position - oldPos;
        }
    }
}
