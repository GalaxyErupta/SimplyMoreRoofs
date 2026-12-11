using HarmonyLib;
using Nebulae.RimWorld.Diagnostics;
using RimWorld;
using SimplyMoreRoofs.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Verse;

namespace SimplyMoreRoofs.Patches.VacRoofs
{
    [HarmonyPatch(typeof(GravshipUtility), nameof(GravshipUtility.PreLaunchConfirmation))]
    public static class GravshipUtility_Patch
    {
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> PreLaunchConfirmationTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            bool patched = false;
            var isThickRoof = AccessTools.Field(typeof(RoofDef), nameof(RoofDef.isThickRoof));

            var codes = instructions.ToArray();

            for (int i = 0; i < codes.Length; i++)
            {
                var code = codes[i];

                if (!patched && code.opcode == OpCodes.Ldfld && (FieldInfo)code.operand == isThickRoof)
                {
                    yield return code;

                    var ldloc = codes[i - 1];
                    code = codes[++i];
                    var label = code.operand;

                    yield return code;
                    yield return ldloc;
                    yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(CustomRoofUtility), nameof(CustomRoofUtility.IsCustomRoof), new Type[] { typeof(RoofDef) }));
                    yield return new CodeInstruction(OpCodes.Brtrue, label);

                    patched = true;
                }
                else
                {
                    yield return code;
                }
            }

            SMR.DebugLabel.Transpiler(patched, typeof(GravshipUtility), nameof(GravshipUtility.PreLaunchConfirmation));
        }
    }
}
