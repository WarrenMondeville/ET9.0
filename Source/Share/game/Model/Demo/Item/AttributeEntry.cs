namespace ET
{
    public enum EntryType
    {
        Common = 1, //普通词条
        Special = 2, //特殊词条
    }
    [ChildOf(typeof(EquipInfoComponent))]
    [EnableMethod]
    public partial class AttributeEntry: Entity, IAwake, IDestroy
#if SERVER
    ,ISerializeToEntity
#endif
    {
        /// <summary>
        /// 词条属性类型
        /// </summary>
        public int Key;

        /// <summary>
        /// 词条属性值
        /// </summary>
        public long Value;

        /// <summary>
        /// 词条类型
        /// </summary>
        public EntryType Type;

        private void Destroy()
        {
            this.Key = 0;
            this.Value = 0;
            this.Type = EntryType.Common;
        }

        public void FromMessage(AttributeEntryproto attributeEntryproto)
        {
            //this.Id = attributeEntryproto.Id;
            this.Key = attributeEntryproto.Key;
            this.Value = attributeEntryproto.Value;
            this.Type = (EntryType)attributeEntryproto.EntryType;
        }


        public class AttributeEntry_DestroySystem: DestroySystem<AttributeEntry>
        {
            protected override void Destroy(AttributeEntry self)
            {
                self.Destroy();
            }
        }

    }
}