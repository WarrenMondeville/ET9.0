using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;

namespace ET
{
#if SERVER
using MongoDB.Bson.Serialization.Attributes;
#endif
    //[ChildType(typeof(AttributeEntry))]
    public partial class EquipInfoComponent:Entity,IAwake,IDestroy

#if SERVER
        ,ISerializeToEntity
#endif
    {

        public bool IsInited = false;

        //装备评分
        public int Score = 0;
        
#if SERVER
        [BsonIgnore]
#endif
        public List<EntityRef<AttributeEntry>> EntryList = new List<EntityRef<AttributeEntry>>();

        public void Awake()
        {
        }

        public void Destroy()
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





    }
}
