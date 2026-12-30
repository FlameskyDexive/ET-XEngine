using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime.Resources;

namespace ET.Client
{
    public enum MotionType
    {
        None,
        Idle,
        Run,
    }

    [ComponentOf]
    public class LSAnimatorComponent : Entity, IAwake, IUpdate, IDestroy
    {
        public Dictionary<string, AnimationClip> animationClips = new();
        public HashSet<string> Parameter = new();

        public MotionType MotionType;
        public float MontionSpeed;
        public bool isStop;
        public float stopSpeed;
        public Animator Animator;
    }
}
