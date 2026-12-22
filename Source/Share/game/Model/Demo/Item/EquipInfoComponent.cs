using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;

namespace ET
{
#if SERVER
using MongoDB.Bson.Serialization.Attributes;
#endif
    //[ChildType(typeof(AttributeEntry))]
    [EnableMethod]
    [ComponentOf(typeof(Item))]
    public partial class EquipInfoComponent:Entity,IAwake,IDestroy

#if SERVER
        ,ISerializeToEntity,IDeserialize
#endif
    {

        public bool IsInited = false;

        //装备评分
        public int Score = 0;
        
#if SERVER
        [BsonIgnore]
#endif
        public List<EntityRef<AttributeEntry>> EntryList = new List<EntityRef<AttributeEntry>>();

        private void Awake()
        {
        }

        private void Destroy()
        {
            this.IsInited = false;
            this.Score = 0;
            foreach (EntityRef<AttributeEntry> entryRef in this.EntryList)
            {
                entryRef.Entity?.Dispose();
            }

            this.EntryList.Clear();
        }

        public void FromMessage(EuipInfoProto equipInfoProto)
        {
            this.Score = equipInfoProto.Score;
            for (int i = 0; i < this.EntryList.Count; i++)
            {
                this.EntryList[i].Entity?.Dispose();
            }

            this.EntryList.Clear();

            foreach (AttributeEntryproto entryproto in equipInfoProto.AttributeEntryProtoList)
            {
                AttributeEntry attributeEntry = this.AddChild<AttributeEntry>();
                attributeEntry.FromMessage(entryproto);

                this.EntryList.Add(attributeEntry);
            }

            this.IsInited = true;
        }



        public class EquipInfoComponent_AwakeSystem: AwakeSystem<EquipInfoComponent>
        {
            protected override void Awake(EquipInfoComponent self)
            {
                self.Awake();
            }
        }

        public class EquipInfoComponent_DestroySystem: DestroySystem<EquipInfoComponent>
        {
            protected override void Destroy(EquipInfoComponent self)
            {
                self.Destroy();
            }
        }

    }
}
