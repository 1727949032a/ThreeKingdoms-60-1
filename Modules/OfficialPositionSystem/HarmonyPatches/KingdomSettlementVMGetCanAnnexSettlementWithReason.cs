using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000168 RID: 360
	public class KingdomSettlementVMGetCanAnnexSettlementWithReason
	{
		// Token: 0x06000B75 RID: 2933 RVA: 0x00069B4C File Offset: 0x00067D4C
		public static bool Prefix(KingdomSettlementVM __instance, int annexCost, out TextObject disabledReason, ref bool __result)
		{
			TextObject textObject;
			bool flag = !CampaignUIHelper.GetMapScreenActionIsEnabledWithReason(ref textObject);
			bool result;
			if (flag)
			{
				disabledReason = textObject;
				__result = false;
				result = false;
			}
			else
			{
				bool flag2 = Hero.MainHero.Clan.Influence < (float)annexCost;
				if (flag2)
				{
					disabledReason = GameTexts.FindText("str_warning_you_dont_have_enough_influence", null);
					__result = false;
					result = false;
				}
				else
				{
					bool flag3 = __instance.CurrentSelectedSettlement.Settlement.OwnerClan == (Hero.MainHero.MapFaction as Kingdom).RulingClan;
					if (flag3)
					{
						disabledReason = GameTexts.FindText("str_cannot_annex_ruling_clan_settlement", null);
						__result = false;
						result = false;
					}
					else
					{
						bool isUnderMercenaryService = Clan.PlayerClan.IsUnderMercenaryService;
						if (isUnderMercenaryService)
						{
							disabledReason = GameTexts.FindText("str_cannot_annex_while_mercenary", null);
							__result = false;
							result = false;
						}
						else
						{
							OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
							bool flag4 = heroActiveMilitaryOP == null || !heroActiveMilitaryOP.IsHighLevelMilitaryOP();
							if (flag4)
							{
								__result = false;
								disabledReason = GameTexts.FindText("str_officialposition_authority_InfluenceNotQualified", null);
								result = false;
							}
							else
							{
								disabledReason = TextObject.Empty;
								__result = true;
								result = false;
							}
						}
					}
				}
			}
			return result;
		}
	}
}
