using System;
using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime.Resources;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSAnimatorComponent))]
    [FriendOf(typeof(LSAnimatorComponent))]
    public static partial class LSAnimatorComponentSystem
    {
        [EntitySystem]
        private static void Destroy(this LSAnimatorComponent self)
        {
            self.animationClips = null;
            self.Parameter = null;
            self.Animator = null;
        }

        [EntitySystem]
        private static void Awake(this LSAnimatorComponent self)
        {
            GameObject go = self.GetParent<LSUnitView>()?.GameObject;
            Animator animator = go != null && go.IsValid() ? go.GetComponent<Animator>() : null;
            if (animator == null || !animator.IsValid())
            {
                return;
            }

            self.Animator = animator;

            AnimationClip clip = animator.CurrentClip;
            if (clip == null || !clip.IsValid())
            {
                clip = animator.Clip.Res;
            }

            if (clip != null && clip.IsValid() && !string.IsNullOrEmpty(clip.Name))
            {
                self.animationClips[clip.Name] = clip;
            }

            var controller = animator.Controller.Res;
            if (controller != null)
            {
                if (controller.Parameters != null)
                {
                    foreach (var p in controller.Parameters)
                    {
                        if (!string.IsNullOrEmpty(p.Name))
                        {
                            self.Parameter.Add(p.Name);
                        }
                    }
                }

                void CollectStates(List<XEngine.Animation.AnimatorController.State> states)
                {
                    if (states == null) return;
                    foreach (var st in states)
                    {
                        if (st == null) continue;
                        var m = st.Motion.Res;
                        if (m != null && !string.IsNullOrEmpty(m.Name))
                        {
                            self.animationClips[m.Name] = m;
                        }
                        if (st.Motions != null)
                        {
                            foreach (var mr in st.Motions)
                            {
                                var mc = mr.Res;
                                if (mc != null && !string.IsNullOrEmpty(mc.Name))
                                {
                                    self.animationClips[mc.Name] = mc;
                                }
                            }
                        }
                    }
                }

                CollectStates(controller.States);
                if (controller.Layers != null)
                {
                    foreach (var layer in controller.Layers)
                    {
                        CollectStates(layer?.States);
                    }
                }
            }
        }

        [EntitySystem]
        private static void Update(this LSAnimatorComponent self)
        {
            if (self.isStop || self.Animator == null)
            {
                return;
            }

            if (self.MotionType == MotionType.None)
            {
                return;
            }

            try
            {
                self.Animator.SetFloat("MotionSpeed", self.MontionSpeed);
                self.Animator.SetTrigger(self.MotionType.ToString());
                self.MontionSpeed = 1;
                self.MotionType = MotionType.None;
            }
            catch (Exception ex)
            {
                throw new Exception($"动作播放失败: {self.MotionType}", ex);
            }
        }

        public static bool HasParameter(this LSAnimatorComponent self, string parameter)
        {
            return self.Parameter != null && self.Parameter.Contains(parameter);
        }

        public static void PlayInTime(this LSAnimatorComponent self, MotionType motionType, float time)
        {
            if (!self.animationClips.TryGetValue(motionType.ToString(), out AnimationClip animationClip))
            {
                throw new Exception($"找不到该动作: {motionType}");
            }

            float motionSpeed = animationClip.Duration / time;
            if (motionSpeed < 0.01f || motionSpeed > 1000f)
            {
                Log.Error($"motionSpeed数值异常, {motionSpeed}, 此动作跳过");
                return;
            }

            self.MotionType = motionType;
            self.MontionSpeed = motionSpeed;
        }

        public static void Play(this LSAnimatorComponent self, MotionType motionType, float motionSpeed = 1f)
        {
            if (!self.HasParameter(motionType.ToString()))
            {
                return;
            }

            self.MotionType = motionType;
            self.MontionSpeed = motionSpeed;
        }

        public static float AnimationTime(this LSAnimatorComponent self, MotionType motionType)
        {
            if (!self.animationClips.TryGetValue(motionType.ToString(), out AnimationClip animationClip))
            {
                throw new Exception($"找不到该动作: {motionType}");
            }

            return animationClip.Duration;
        }

        public static void PauseAnimator(this LSAnimatorComponent self)
        {
            if (self.isStop) return;
            self.isStop = true;
            if (self.Animator == null) return;
            self.stopSpeed = self.Animator.Speed;
            self.Animator.Speed = 0f;
        }

        public static void RunAnimator(this LSAnimatorComponent self)
        {
            if (!self.isStop) return;
            self.isStop = false;
            if (self.Animator == null) return;
            self.Animator.Speed = self.stopSpeed;
        }

        public static void SetBoolValue(this LSAnimatorComponent self, string name, bool state)
        {
            if (!self.HasParameter(name) || self.Animator == null) return;
            self.Animator.SetBool(name, state);
        }

        public static void SetFloatValue(this LSAnimatorComponent self, string name, float state)
        {
            if (!self.HasParameter(name) || self.Animator == null) return;
            self.Animator.SetFloat(name, state);
        }

        public static void SetIntValue(this LSAnimatorComponent self, string name, int value)
        {
            if (!self.HasParameter(name) || self.Animator == null) return;
            self.Animator.SetInteger(name, value);
        }

        public static void SetTrigger(this LSAnimatorComponent self, string name)
        {
            if (!self.HasParameter(name) || self.Animator == null) return;
            self.Animator.SetTrigger(name);
        }

        public static void SetAnimatorSpeed(this LSAnimatorComponent self, float speed)
        {
            if (self.Animator == null) return;
            self.stopSpeed = self.Animator.Speed;
            self.Animator.Speed = speed;
        }

        public static void ResetAnimatorSpeed(this LSAnimatorComponent self)
        {
            if (self.Animator == null) return;
            self.Animator.Speed = self.stopSpeed;
        }
    }
}
