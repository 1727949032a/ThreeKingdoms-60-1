using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.Patches
{
	// Token: 0x02000105 RID: 261
	public static class SiegeEventCampaignBehaviorPatch
	{
		// Token: 0x06000632 RID: 1586 RVA: 0x0004B6DC File Offset: 0x000498DC
		private static bool Prefix(SiegeEventCampaignBehavior __instance, ref bool __result)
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
