using System;
using System.Collections.Generic;
using XEngine.Vector;

namespace ET
{
    [ComponentOf(typeof(Unit))]
    public class TurnComponent: Entity, IAwake
    {
        public long StartTime;
        
        public int TurnTime;

        public bool IsTurnHorizontal;

        public Quaternion From;

        public Quaternion To;

        public long timer;
    }
}