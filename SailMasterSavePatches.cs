using HarmonyLib;
using ModSaveBackups;

namespace SailMaster
{
    /// <summary>
    /// Harmony patches that integrate SailMaster with ModSaveBackups.
    /// This class is only instantiated (via <see cref="Apply"/>) when the
    /// ModSaveBackups plugin is detected at runtime, so the mod continues to
    /// function normally when that optional dependency is absent.
    /// </summary>
    internal static class SailMasterSavePatches
    {
        /// <summary>
        /// Manually patches <c>SaveLoadManager.SaveModData</c> and
        /// <c>SaveLoadManager.LoadModData</c>.  Called from
        /// <see cref="SailMasterMain"/> only when ModSaveBackups is loaded.
        /// </summary>
        internal static void Apply(Harmony harmony)
        {
            var saveTarget = AccessTools.Method(typeof(SaveLoadManager), "SaveModData");
            var loadTarget = AccessTools.Method(typeof(SaveLoadManager), "LoadModData");

            if (saveTarget == null || loadTarget == null)
            {
                SailMasterMain.Logger?.LogWarning(
                    "SailMaster: Could not find SaveLoadManager.SaveModData / LoadModData — " +
                    "sail group persistence is unavailable.");
                return;
            }

            harmony.Patch(saveTarget,
                postfix: new HarmonyMethod(typeof(SailMasterSavePatches), nameof(DoSave)));
            harmony.Patch(loadTarget,
                postfix: new HarmonyMethod(typeof(SailMasterSavePatches), nameof(DoLoad)));
        }

        // ── Patch implementations ────────────────────────────────────────────

        private static void DoSave()
        {
            var gui = SailMasterMain.Gui;
            if (gui == null) return;

            var saveData = new SailMasterSaveData
            {
                groups = gui.GetGroupSaveData()
            };

            ModSave.Save(SailMasterMain.Instance.Info, saveData);
        }

        private static void DoLoad()
        {
            var gui = SailMasterMain.Gui;
            if (gui == null) return;

            if (!ModSave.Load(SailMasterMain.Instance.Info, out SailMasterSaveData data))
                return;

            gui.ApplyGroupSaveData(data?.groups);
        }
    }
}
