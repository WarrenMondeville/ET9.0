using System;
using System.Collections.Generic;
using UnityEngine;

namespace ET.Client
{
    public enum LSMotionType
    {
        None,
        Idle,
        Run,
    }

    /// <summary>
    /// 帧同步单位视图的动画驱动。与 statesync 的 AnimatorComponent 逻辑相同，
    /// 但父实体是 LSUnitView（不是 Unit），故单独保留一份，枚举改名为 LSMotionType 避免重名。
    /// </summary>
    public partial class LSAnimatorComponent: Entity, IAwake, IUpdate, IDestroy
    {
        public Dictionary<string, AnimationClip> animationClips = new();
        public HashSet<string> Parameter = new();

        public LSMotionType MotionType;
        public float MontionSpeed;
        public bool isStop;
        public float stopSpeed;
        public Animator Animator;

        public void Awake()
        {
            Animator animator = this.GetParent<LSUnitView>().GameObject.GetComponent<Animator>();

            if (animator == null)
            {
                return;
            }

            if (animator.runtimeAnimatorController == null)
            {
                return;
            }

            if (animator.runtimeAnimatorController.animationClips == null)
            {
                return;
            }

            this.Animator = animator;
            foreach (AnimationClip animationClip in animator.runtimeAnimatorController.animationClips)
            {
                this.animationClips[animationClip.name] = animationClip;
            }

            foreach (AnimatorControllerParameter animatorControllerParameter in animator.parameters)
            {
                this.Parameter.Add(animatorControllerParameter.name);
            }
        }

        public void Update()
        {
            if (this.isStop)
            {
                return;
            }

            if (this.MotionType == LSMotionType.None)
            {
                return;
            }

            if (this.Animator == null)
            {
                return;
            }

            try
            {
                this.Animator.SetFloat("MotionSpeed", this.MontionSpeed);

                this.Animator.SetTrigger(this.MotionType.ToString());

                this.MontionSpeed = 1;
                this.MotionType = LSMotionType.None;
            }
            catch (Exception ex)
            {
                throw new Exception($"动作播放失败: {this.MotionType}", ex);
            }
        }

        public void Destroy()
        {
            this.animationClips = null;
            this.Parameter = null;
            this.Animator = null;
        }

        public bool HasParameter(string parameter)
        {
            return this.Parameter.Contains(parameter);
        }

        public void PlayInTime(LSMotionType motionType, float time)
        {
            if (!this.animationClips.TryGetValue(motionType.ToString(), out AnimationClip animationClip))
            {
                throw new Exception($"找不到该动作: {motionType}");
            }

            float motionSpeed = animationClip.length / time;
            if (motionSpeed < 0.01f || motionSpeed > 1000f)
            {
                Log.Error($"motionSpeed数值异常, {motionSpeed}, 此动作跳过");
                return;
            }

            this.MotionType = motionType;
            this.MontionSpeed = motionSpeed;
        }

        public void Play(LSMotionType motionType, float motionSpeed = 1f)
        {
            if (!this.HasParameter(motionType.ToString()))
            {
                return;
            }

            this.MotionType = motionType;
            this.MontionSpeed = motionSpeed;
        }

        public float AnimationTime(LSMotionType motionType)
        {
            if (!this.animationClips.TryGetValue(motionType.ToString(), out AnimationClip animationClip))
            {
                throw new Exception($"找不到该动作: {motionType}");
            }

            return animationClip.length;
        }

        public void PauseAnimator()
        {
            if (this.isStop)
            {
                return;
            }

            this.isStop = true;

            if (this.Animator == null)
            {
                return;
            }

            this.stopSpeed = this.Animator.speed;
            this.Animator.speed = 0;
        }

        public void RunAnimator()
        {
            if (!this.isStop)
            {
                return;
            }

            this.isStop = false;

            if (this.Animator == null)
            {
                return;
            }

            this.Animator.speed = this.stopSpeed;
        }

        public void SetBoolValue(string name, bool state)
        {
            if (!this.HasParameter(name))
            {
                return;
            }

            this.Animator.SetBool(name, state);
        }

        public void SetFloatValue(string name, float state)
        {
            if (!this.HasParameter(name))
            {
                return;
            }

            this.Animator.SetFloat(name, state);
        }

        public void SetIntValue(string name, int value)
        {
            if (!this.HasParameter(name))
            {
                return;
            }

            this.Animator.SetInteger(name, value);
        }

        public void SetTrigger(string name)
        {
            if (!this.HasParameter(name))
            {
                return;
            }

            this.Animator.SetTrigger(name);
        }

        public void SetAnimatorSpeed(float speed)
        {
            if (this.Animator == null)
            {
                return;
            }

            this.stopSpeed = this.Animator.speed;
            this.Animator.speed = speed;
        }

        public void ResetAnimatorSpeed()
        {
            if (this.Animator == null)
            {
                return;
            }

            this.Animator.speed = this.stopSpeed;
        }
    }
}
