using System.Diagnostics;
using MongoDB.Bson.Serialization.Attributes;
using XEngine.Vector;

namespace ET
{
    [ChildOf(typeof(UnitComponent))]
    [DebuggerDisplay("ViewName,nq")]
    public partial class Unit: Entity, IAwake<int>
    {
        public int ConfigId { get; set; } //配置表id
        
        public UnitType UnitType { get; set; }

        [BsonElement]
        private Float3 position; //坐标

        [BsonIgnore]
        public Float3 Position
        {
            get => this.position;
            set
            {
                Float3 oldPos = this.position;
                this.position = value;
                EventSystem.Instance.Publish(this.Scene(), new ChangePosition() { Unit = this, OldPos = oldPos });
            }
        }

        [BsonIgnore]
        public Float3 Forward
        {
            get => Maths.Mul(this.Rotation, Maths.Forward());
            set => this.Rotation = Quaternion.LookRotation(value, Maths.Up());
        }
        
        [BsonElement]
        private Quaternion rotation;
        
        [BsonIgnore]
        public Quaternion Rotation
        {
            get => this.rotation;
            set
            {
                this.rotation = value;
                EventSystem.Instance.Publish(this.Scene(), new ChangeRotation() { Unit = this });
            }
        }

        protected override string ViewName
        {
            get
            {
                return $"{this.GetType().FullName} ({this.Id})";
            }
        }
    }
}