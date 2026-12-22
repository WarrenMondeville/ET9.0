using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;


namespace ET.Server
{
    //[ChildType(typeof (Item))]
    public class EquipmentsComponent: Entity, ITransfer,IUnitCache

    {

        [BsonIgnore]

        public Dictionary<int, Item> EquipItems { get; set; } = new Dictionary<int, Item>();

        [BsonIgnore]
        public M2C_ItemUpdateOpInfo message = M2C_ItemUpdateOpInfo.Create();
    }
}