using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor.Patches
{
	// Token: 0x02000102 RID: 258
	public static class DefaultSettlementAccessModelPatch
	{
		// Token: 0x0600062F RID: 1583 RVA: 0x0004B5D4 File Offset: 0x000497D4
		public static bool Prefix(DefaultSettlementAccessModel __instance, Settlement settlement, out bool disableOption, out TextObject disabledText, ref bool __result)
		{
			disabledText = TextObject.Empty;
			disableOption = false;
			bool flag = Hero.MainHero.Clan.Kingdom == null || settlement.MapFaction.IsRebelClan;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				bool flag2 = settlement.MapFaction != Hero.MainHero.MapFaction;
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
