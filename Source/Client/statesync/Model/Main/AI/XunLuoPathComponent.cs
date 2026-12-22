using Unity.Mathematics;

namespace ET.Client
{
    [EnableMethod]
    [ComponentOf(typeof(Unit))]
    public partial class XunLuoPathComponent: Entity, IAwake
    {
        public float3[] path = new float3[] { new float3(0, 0, 0), new float3(20, 0, 0), new float3(20, 0, 20), new float3(0, 0, 20), };
        public int Index;

        public float3 GetCurrent()
        {
            return this.path[this.Index];
        }

        public void MoveNext()
        {
            this.Index = ++this.Index % this.path.Length;
        }
    }
}