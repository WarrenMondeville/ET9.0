

namespace ET.Client
{
    [FriendOf(typeof(ET.EquipInfoComponent))]
    public class EquipInfoComponentAwakeSystem: AwakeSystem<EquipInfoComponent>
    {
        protected override void Awake(EquipInfoComponent self)
        {
        }
    }

    [FriendOf(typeof(ET.EquipInfoComponent))]
    public class EquipInfoComponentDestroySystem: DestroySystem<EquipInfoComponent>
    {
        protected override void Destroy(EquipInfoComponent self)
        {
            self.IsInited = false;
            self.Score = 0;
            foreach (EntityRef<AttributeEntry> entryRef in self.EntryList)
            {
                entryRef.Entity?.Dispose();
            }

            self.EntryList.Clear();
        }
    }

    [FriendOf(typeof (ET.EquipInfoComponent))]
    public static class EquipInfoComponentSystem
    {
        public static void FromMessage(this EquipInfoComponent self, EuipInfoProto equipInfoProto)
        {
            self.Score = equipInfoProto.Score;
            for (int i = 0; i < self.EntryList.Count; i++)
            {
                self.EntryList[i].Entity?.Dispose();
            }

            self.EntryList.Clear();

            foreach (AttributeEntryproto entryproto in equipInfoProto.AttributeEntryProtoList)
            {
                AttributeEntry attributeEntry = self.AddChild<AttributeEntry>();
                attributeEntry.FromMessage(entryproto);

                self.EntryList.Add(attributeEntry);
            }

            self.IsInited = true;
        }
    }
}
