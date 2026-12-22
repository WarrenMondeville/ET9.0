using UnityEngine;
using System;

namespace ET.Client
{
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

        public void Destroy()
        {
            UnityEngine.Object.Destroy(this.GameObject);
        }

        public void Awake()
        {

        }


    }
}