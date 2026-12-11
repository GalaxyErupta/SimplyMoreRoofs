using HarmonyLib;
using SimplyMoreRoofs.Utilities;
using System;
using Verse;

namespace SimplyMoreRoofs.Spaceports.Patches
{
    [StaticConstructorOnStartup]
    public static class Building_ShuttlePad_Patch
    {
        static Building_ShuttlePad_Patch()
        {
            var target = AccessTools.Method("Spaceports.Buildings.Building_ShuttlePad:IsUnroofed", Type.EmptyTypes);
            if (target is null || target.ReturnType != typeof(bool) || target.IsStatic)
            {
                Log.Warning("[Simply More Roofs] Could not patch Spaceports shuttle pads because IsUnroofed was not found with the expected signature.");
                return;
            }

            new Harmony("Nebulae.SimplyMoreRoofs.Spaceports").Patch(target,
                postfix: new HarmonyMethod(typeof(Building_ShuttlePad_Patch), nameof(IsUnroofedPostfix)));
        }


        public static void IsUnroofedPostfix(Building __instance, ref bool __result)
        {
            if (__result)
            {
                return;
            }

            var map = __instance.Map;

            foreach (var cell in __instance.OccupiedRect().Cells)
            {
                if (!map.roofGrid.AllowFlyThrough(cell))
                {
                    return;
                }
            }

            __result = true;
        }
    }
}
