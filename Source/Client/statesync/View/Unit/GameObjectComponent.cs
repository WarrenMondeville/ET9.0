using UnityEngine;
using System;

namespace ET.Client
{
    [EnableMethod]
    [ComponentOf(typeof(Unit))]
    public partial class GameObjectComponent: Entity, IAwake, IDestroy
    {
        private GameObject gameObject;

        public GameObject GameObject
        {
            get
            {
                return this.gameObject;
            }
            set
            {
                this.gameObject = value;
                this.Transform = value.transform;
            }
        }

        public Transform Transform { get; private set; }

        private void Destroy()
        {
            UnityEngine.Object.Destroy(this.GameObject);
        }

        private void Awake()
        {

        }

        public class GameObjectComponent_DestroySystem: DestroySystem<GameObjectComponent>
        {
            protected override void Destroy(GameObjectComponent self)
            {
                self.Destroy();
            }
        }

        public class GameObjectComponent_AwakeSystem: AwakeSystem<GameObjectComponent>
        {
            protected override void Awake(GameObjectComponent self)
            {
                self.Awake();
            }
        }
    }
}