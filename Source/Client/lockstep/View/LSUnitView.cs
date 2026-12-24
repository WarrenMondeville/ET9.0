using TrueSync;
using UnityEngine;

namespace ET.Client
{
    /// <summary>
    /// 逻辑单位的视图：把 LSUnit 的位置/朝向插值到 GameObject 上。
    /// </summary>
    public partial class LSUnitView: Entity, IAwake<GameObject>, IUpdate, ILSRollback
    {
        public GameObject GameObject { get; set; }

        public Transform Transform { get; set; }

        public EntityRef<LSUnit> Unit;

        public Vector3 Position;

        public Quaternion Rotation;

        public float totalTime;

        public float t;

        public void Awake(GameObject go)
        {
            this.GameObject = go;
            this.Transform = go.transform;
        }

        public void LSRollback()
        {
            // 回滚后强制下一帧重新取逻辑位置
            LSUnit unit = this.GetUnit();
            if (unit == null)
            {
                return;
            }

            this.Position = unit.Position.ToVector();
            this.Rotation = unit.Rotation.ToQuaternion();
            this.t = 0;
            this.totalTime = 0;
        }

        public void Update()
        {
            LSUnit unit = this.GetUnit();
            if (unit == null)
            {
                return;
            }

            Vector3 unitPos = unit.Position.ToVector();
            const float speed = 6f;
            float speed2 = speed; // * this.Room().SpeedMultiply;

            if (unitPos != this.Position)
            {
                float distance = (unitPos - this.Position).magnitude;
                this.totalTime = distance / speed2;
                this.t = 0;
                this.Position = unit.Position.ToVector();
                this.Rotation = unit.Rotation.ToQuaternion();
            }

            LSInputComponent inputComponent = unit.GetComponent<LSInputComponent>();
            LSInput input = inputComponent == null? default : inputComponent.LSInput;
            LSAnimatorComponent animatorComponent = this.GetComponent<LSAnimatorComponent>();
            if (animatorComponent != null)
            {
                animatorComponent.SetFloatValue("Speed", input.V != TSVector2.zero? speed2 : 0);
            }

            this.t += Time.deltaTime;
            this.Transform.rotation = Quaternion.Lerp(this.Transform.rotation, this.Rotation, this.t / 1f);
            if (this.totalTime > 0)
            {
                this.Transform.position = Vector3.Lerp(this.Transform.position, this.Position, this.t / this.totalTime);
            }
            else
            {
                this.Transform.position = this.Position;
            }
        }

        private LSUnit GetUnit()
        {
            LSUnit unit = this.Unit;
            if (unit != null)
            {
                return unit;
            }

            LSWorld lsWorld = (this.IScene as Room)?.LSWorld;
            LSUnitComponent lsUnitComponent = lsWorld?.GetComponent<LSUnitComponent>();
            if (lsUnitComponent == null)
            {
                return null;
            }

            this.Unit = lsUnitComponent.GetChild<LSUnit>(this.Id);
            return this.Unit;
        }
    }
}
