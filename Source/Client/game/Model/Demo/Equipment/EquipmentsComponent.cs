using System.Collections.Generic;

using MongoDB.Bson.Serialization.Attributes;


namespace ET.Client
{
    //[ChildType(typeof (Item))]
    [ComponentOf(typeof(Scene))]
    public class EquipmentsComponent: Entity, IAwake, IDestroy
    {
        public Dictionary<int, EntityRef<Item>> EquipItems = new Dictionary<int, EntityRef<Item>>();

    }
}
