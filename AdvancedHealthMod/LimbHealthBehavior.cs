using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;

namespace AdvancedHealthMod
{
    public class LimbHealthBehavior : EntityBehavior
    {
        
        public float HeadHP { get => entity.WatchedAttributes.GetFloat("limb_head", 100f); set => entity.WatchedAttributes.SetFloat("limb_head", value); }
        public float TorsoHP { get => entity.WatchedAttributes.GetFloat("limb_torso", 100f); set => entity.WatchedAttributes.SetFloat("limb_torso", value); }
        public float LeftArmHP { get => entity.WatchedAttributes.GetFloat("limb_l_arm", 100f); set => entity.WatchedAttributes.SetFloat("limb_l_arm", value); }
        public float RightArmHP { get => entity.WatchedAttributes.GetFloat("limb_r_arm", 100f); set => entity.WatchedAttributes.SetFloat("limb_r_arm", value); }
        public float LeftLegHP { get => entity.WatchedAttributes.GetFloat("limb_l_leg", 100f); set => entity.WatchedAttributes.SetFloat("limb_l_leg", value); }
        public float RightLegHP { get => entity.WatchedAttributes.GetFloat("limb_r_leg", 100f); set => entity.WatchedAttributes.SetFloat("limb_r_leg", value); }

        public LimbHealthBehavior(Entity entity) : base(entity) { }

        public override string PropertyName() => "limbhealth";
    }
}