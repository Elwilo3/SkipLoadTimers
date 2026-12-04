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
            Patch(harmony, "Isto.Core.Game.GameState, Isto.Core", "<StartGameRoutine>");
            Patch(harmony, "Isto.GTW.GTWGameState, Assembly-CSharp", "<FinalizeLoading>");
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
