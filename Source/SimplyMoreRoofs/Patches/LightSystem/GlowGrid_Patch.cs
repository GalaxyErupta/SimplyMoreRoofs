using HarmonyLib;
using Nebulae.RimWorld.Diagnostics;
using SimplyMoreRoofs.Utilities;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using Verse;

namespace SimplyMoreRoofs.Patches.LightSystem
{
    [HarmonyPatch(typeof(GlowGrid), nameof(GlowGrid.GroundGlowAt))]
    [HarmonyAfter("ReBuildDoorsAndCornersMod")]
    public static class GlowGrid_Patch
    {
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> GroundGlowAtTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            bool patched = false;
            var roofed = AccessTools.Method(typeof(RoofGrid), nameof(RoofGrid.Roofed), new Type[] { typeof(IntVec3) });

            foreach (var code in instructions)
            {
                if (!patched && code.Calls(roofed))
                {
                    yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(CustomRoofUtility), nameof(CustomRoofUtility.IsLighttight), new Type[] { typeof(RoofGrid), typeof(IntVec3) }));
                    patched = true;
                }
                else
                {
                    yield return code;
                }
            }

            SMR.DebugLabel.Transpiler(patched, typeof(GlowGrid), nameof(GlowGrid.GroundGlowAt));
        }
    }
}
