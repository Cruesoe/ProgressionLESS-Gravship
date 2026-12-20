using HarmonyLib;
using RimWorld;

namespace ProgressionLESSGravship
{
    [HarmonyPatch(typeof(StorytellerComp_ImportantQuest), nameof(StorytellerComp_ImportantQuest.BeenGivenQuest), MethodType.Getter)]
    public static class Patch_StorytellerComp_ImportantQuest_BeenGivenQuest
    {
        public static void Postfix(StorytellerComp_ImportantQuest __instance, ref bool __result)
        {
            if (__instance.Props.questDef == QuestScriptDefOf.MechanoidSignal && Faction.OfPlayer.def.techLevel < TechLevel.Spacer)
            {
                __result = true;
            }
        }
    }
}
