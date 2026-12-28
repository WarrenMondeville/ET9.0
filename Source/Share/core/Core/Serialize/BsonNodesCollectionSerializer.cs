using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;

namespace Lemon
{
    public class BsonNodesCollectionSerializer: IBsonSerializer
    {
        public object Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
        {
            NodesCollection nodesCollection = NodesCollection.Create(true);
            IBsonSerializer<Entity> bsonSerializer = BsonSerializer.LookupSerializer<Entity>();
            IBsonReader bsonReader = context.Reader;
            bsonReader.ReadStartArray();
            while (bsonReader.ReadBsonType() != BsonType.EndOfDocument)
            {
                Entity entity = bsonSerializer.Deserialize(context);
                entity.IsSerilizeWithParent = true;
                nodesCollection.Add(entity.GetLongHashCode(), entity);
            }
            bsonReader.ReadEndArray();

            return nodesCollection;
        }

        public void Serialize(BsonSerializationContext context, BsonSerializationArgs args, object value)
        {
            IBsonWriter bsonWriter = context.Writer;
            bsonWriter.WriteStartArray();
            NodesCollection nodesCollection = (NodesCollection)value;

            IBsonSerializer<Entity> bsonSerializer = BsonSerializer.LookupSerializer<Entity>();
            foreach ((long _, Entity entity) in nodesCollection)
            {
                if (entity is ISerializeToEntity || entity.IsSerilizeWithParent)
                {
                    bsonSerializer.Serialize(context, entity);
                }
            }
            bsonWriter.WriteEndArray();
        }

        public System.Type ValueType { get; }
    }
}