using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace AdvancedHealthMod
{
    public class GuiLimbHealth : GuiDialog
    {
        public override string ToggleKeyCombinationCode => null; 

        public GuiLimbHealth(ICoreClientAPI capi) : base(capi)
        {
            SetupGui();
        }

        private void SetupGui()
        {
            
            ElementBounds dialogBounds = ElementStdBounds.AutosizedMainDialog.WithAlignment(EnumDialogArea.RightMiddle).WithFixedAlignmentOffset(-50, 0);
            ElementBounds bgBounds = ElementBounds.Fill.WithFixedPadding(GuiStyle.ElementToDialogPadding);
            bgBounds.BothSizing = ElementSizing.FitToChildren;

            SingleComposer = capi.Gui.CreateCompo("limbhealthgui", dialogBounds)
                .AddShadedDialogBG(bgBounds)
                .AddDialogTitleBar("Состояние тела", () => TryClose())
                .BeginChildElements(bgBounds)
                    .AddDynamicText("Голова: 100", CairoFont.WhiteSmallText(), ElementBounds.Fixed(0, 30, 200, 20), "head")
                    .AddDynamicText("Торс: 100", CairoFont.WhiteSmallText(), ElementBounds.Fixed(0, 60, 200, 20), "torso")
                    .AddDynamicText("Руки: 100/100", CairoFont.WhiteSmallText(), ElementBounds.Fixed(0, 90, 200, 20), "arms")
                    .AddDynamicText("Ноги: 100/100", CairoFont.WhiteSmallText(), ElementBounds.Fixed(0, 120, 200, 20), "legs")
                .EndChildElements()
                .Compose();
        }

        public override void OnRenderGUI(float deltaTime)
        {
            base.OnRenderGUI(deltaTime);

            
            var attr = capi.World.Player.Entity.WatchedAttributes;

            SingleComposer.GetDynamicText("head").SetNewText($"Голова: {attr.GetFloat("limb_head", 100):0}");
            SingleComposer.GetDynamicText("torso").SetNewText($"Торс: {attr.GetFloat("limb_torso", 100):0}");
            SingleComposer.GetDynamicText("arms").SetNewText($"Руки: {attr.GetFloat("limb_l_arm", 100):0} | {attr.GetFloat("limb_r_arm", 100):0}");
            SingleComposer.GetDynamicText("legs").SetNewText($"Ноги: {attr.GetFloat("limb_l_leg", 100):0} | {attr.GetFloat("limb_r_leg", 100):0}");
        }
    }
}