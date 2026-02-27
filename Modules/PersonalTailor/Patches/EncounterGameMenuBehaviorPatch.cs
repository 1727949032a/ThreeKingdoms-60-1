using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.Patches
{
	// Token: 0x02000104 RID: 260
	public static class EncounterGameMenuBehaviorPatch
	{
		// Token: 0x06000631 RID: 1585 RVA: 0x0004B6B4 File Offset: 0x000498B4
		public static bool OrderAttackConditionPrefix(EncounterGameMenuBehavior __instance, ref bool __result)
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
