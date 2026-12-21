namespace ET.Client
{
    [FriendOf(typeof(ET.AttributeEntry))]
    public class AttributeEntryDestroySystem: DestroySystem<AttributeEntry>
    {
        protected override void Destroy(AttributeEntry self)
        {
            self.Key = 0;
            self.Value = 0;
            self.Type = EntryType.Common;
        }
    }

    [FriendOf(typeof(ET.AttributeEntry))]
    public static class AttributeEntrySystem
    {
        public static void FromMessage(this AttributeEntry self, AttributeEntryproto attributeEntryproto)
        {
            //self.Id = attributeEntryproto.Id;
            self.Key = attributeEntryproto.Key;
            self.Value = attributeEntryproto.Value;
            self.Type = (EntryType)attributeEntryproto.EntryType;
        }
    }
}