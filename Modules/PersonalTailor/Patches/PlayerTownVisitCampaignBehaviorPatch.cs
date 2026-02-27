using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.Patches
{
	// Token: 0x02000103 RID: 259
	public static class PlayerTownVisitCampaignBehaviorPatch
	{
		// Token: 0x06000630 RID: 1584 RVA: 0x0004B63C File Offset: 0x0004983C
		public static bool Prefix(PlayerTownVisitCampaignBehavior __instance, ref bool __result, MenuCallbackArgs args)
		{
			bool flag = Hero.MainHero.Clan.Kingdom == null || Settlement.CurrentSettlement.OwnerClan.IsRebelClan;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				bool flag2 = Settlement.CurrentSettlement.OwnerClan.Kingdom.StringId != Hero.MainHero.Clan.Kingdom.StringId;
				if (flag2)
				{
					__result = false;
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}
	}
}
