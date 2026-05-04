using HarmonyLib;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.Client.NoObf;

namespace AdvancedHealthMod
{
    public class AdvancedHealthCore : ModSystem
    {
        private static ICoreClientAPI capi;
        private static GuiLimbHealth limbGui;
        private Harmony harmony;

        public override void Start(ICoreAPI api)
        {
            base.Start(api);
            api.RegisterEntityBehaviorClass("limbhealth", typeof(LimbHealthBehavior));
        }

        public override void StartClientSide(ICoreClientAPI api)
        {
            capi = api;
            if (harmony == null)
            {
                harmony = new Harmony("advancedhealth");

                
                harmony.Patch(
                    AccessTools.Method(typeof(GuiDialogCharacter), "TryOpen"),
                    postfix: new HarmonyMethod(typeof(AdvancedHealthCore).GetMethod(nameof(OnCharMenuOpen)))
                );
                harmony.Patch(
                    AccessTools.Method(typeof(GuiDialogCharacter), "TryClose"),
                    postfix: new HarmonyMethod(typeof(AdvancedHealthCore).GetMethod(nameof(OnCharMenuClose)))
                );

                
                try
                {
                    var vanillaHealthType = AccessTools.TypeByName("Vintagestory.Client.NoObf.GuiDialogHealth");
                    if (vanillaHealthType != null)
                    {
                        harmony.Patch(
                            AccessTools.Method(vanillaHealthType, "TryOpen"),
                            prefix: new HarmonyMethod(typeof(AdvancedHealthCore).GetMethod(nameof(BlockVanillaHealth)))
                        );
                    }
                }
                catch { }
            }
        }

        
        public static bool BlockVanillaHealth() => false;
        public static void OnCharMenuOpen() => ToggleLimbGui(true);
        public static void OnCharMenuClose() => ToggleLimbGui(false);

        public static void ToggleLimbGui(bool opened)
        {
            if (capi?.World?.Player == null) return;
            if (opened)
            {
                if (limbGui == null) limbGui = new GuiLimbHealth(capi);
                if (!limbGui.IsOpened()) limbGui.TryOpen();
            }
            else
            {
                if (limbGui != null && limbGui.IsOpened()) limbGui.TryClose();
            }
        }

        public override void Dispose()
        {
            harmony?.UnpatchAll("advancedhealth");
            base.Dispose();
        }
    }
}