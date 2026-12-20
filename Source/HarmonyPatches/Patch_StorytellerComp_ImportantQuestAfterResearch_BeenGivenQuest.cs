using HarmonyLib;
using RimWorld;
using System.Reflection;
using Verse;

namespace ProgressionLESSGravship
{
    [HarmonyPatch]
    public static class Patch_StorytellerComp_ImportantQuestAfterResearch_BeenGivenQuest
    {
        private static MethodBase targetMethod;

        public static bool Prepare()
        {
            if (!ModsConfig.IsActive("vanillaexpanded.gravship"))
            {
                return false;
            }
            targetMethod = TargetMethod();
            return targetMethod != null;
        }

        public static MethodBase TargetMethod()
        {
            if (targetMethod == null)
            {
                var targetType = AccessTools.TypeByName("VanillaGravshipExpanded.StorytellerComp_ImportantQuestAfterResearch");
                if (targetType != null)
                {
                    var property = AccessTools.Property(targetType, "BeenGivenQuest");
                    if (property != null)
                    {
                        targetMethod = property.GetGetMethod(true);
                    }
                    else
                    {
                        Log.Error("[ProgressionLESS: Gravship] Could not find property 'BeenGivenQuest' in type 'VanillaGravshipExpanded.StorytellerComp_ImportantQuestAfterResearch' for patching.");
                    }
                }
                else
                {
                    Log.Error("[ProgressionLESS: Gravship] Could not find type 'VanillaGravshipExpanded.StorytellerComp_ImportantQuestAfterResearch' for patching.");
                }
            }
            return targetMethod;
        }

        public static void Postfix(ref bool __result)
        {
            if (Faction.OfPlayer.def.techLevel < TechLevel.Spacer)
            {
                __result = true;
            }
        }
    }
}
