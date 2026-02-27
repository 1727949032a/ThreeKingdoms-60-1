using System;
using StoryMode.Quests.TutorialPhase;
using TaleWorlds.CampaignSystem;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.Patches
{
	// Token: 0x02000106 RID: 262
	public static class LocateAndRescueTravellerTutorialQuestPatch
	{
		// Token: 0x06000633 RID: 1587 RVA: 0x0004B704 File Offset: 0x00049904
		private static bool Prefix(LocateAndRescueTravellerTutorialQuest __instance, ref bool __result)
		{
			bool isWounded = Hero.MainHero.IsWounded;
			bool result;
			if (isWounded)
			{
				result = true;
			}
			else
			{
				__result = false;
				result = false;
			}
			return result;
		}
	}
}
