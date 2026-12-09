using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx;
using HarmonyLib;

namespace SkipLoadTimers
{
    [BepInPlugin("com.palmblom.skiploadtimers", "SkipLoadTimers", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        void Awake()
        {
            Harmony harmony = new Harmony("com.palmblom.skiploadtimers");
            // We could remove the 1 s IK cooldown too. I'm 99% sure it does nothing, but I can't tell what its purpose is, so we keep it just in case.
            Patch(harmony, "Isto.Core.Game.GameState, Isto.Core", "<StartGameRoutine>");
        }

        static void Patch(Harmony harmony, string type, string routine)
        {
            foreach (Type nested in Type.GetType(type).GetNestedTypes(BindingFlags.NonPublic))
                if (nested.Name.StartsWith(routine))
                    harmony.Patch(AccessTools.Method(nested, "MoveNext"), transpiler: new HarmonyMethod(typeof(Plugin), "StartTimersAtZero"));
        }

        static IEnumerable<CodeInstruction> StartTimersAtZero(IEnumerable<CodeInstruction> code)
        {
            List<CodeInstruction> list = new List<CodeInstruction>(code);
            for (int i = 0; i < list.Count - 1; i++)
                if (list[i].opcode == OpCodes.Ldc_R4 && list[i + 1].opcode == OpCodes.Stfld
                    && ((FieldInfo)list[i + 1].operand).Name.Contains("timer"))
                    list[i].operand = 0f;
            return list;
        }
    }
}
