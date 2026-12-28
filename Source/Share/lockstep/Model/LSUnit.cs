using MongoDB.Bson.Serialization.Attributes;
using TrueSync;

namespace Lemon
{
    public partial class LSUnit: LSEntity, ISerializeToEntity
    {
        public TSVector Position
        {
            get;
            set;
        }

        [BsonIgnore]
        public TSVector Forward
        {
            get => this.Rotation * TSVector.forward;
            set => this.Rotation = TSQuaternion.LookRotation(value, TSVector.up);
        }

        public TSQuaternion Rotation
        {
            get;
            set;
        }
    }
}
