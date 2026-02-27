using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Diplomacy;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x0200016A RID: 362
	public class KingdomDiplomacyVMGetActionStatusForDiplomacyItemWithReason
	{
		// Token: 0x06000B79 RID: 2937 RVA: 0x00069D44 File Offset: 0x00067F44
		public static bool Prefix(KingdomDiplomacyVM __instance, KingdomDiplomacyItemVM item, bool isResolve, out TextObject disabledReason, ref bool __result)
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
				bool flag2 = !isResolve && Clan.PlayerClan.Influence < (float)__instance.ActionInfluenceCost;
				if (flag2)
				{
					disabledReason = GameTexts.FindText("str_warning_you_dont_have_enough_influence", null);
					__result = false;
					result = false;
				}
				else
				{
					bool isUnderMercenaryService = Clan.PlayerClan.IsUnderMercenaryService;
					if (isUnderMercenaryService)
					{
						disabledReason = GameTexts.FindText("str_cannot_propose_war_truce_while_mercenary", null);
						__result = false;
						result = false;
					}
					else
					{
						KingdomTruceItemVM kingdomTruceItemVM;
						bool flag3 = (kingdomTruceItemVM = (item as KingdomTruceItemVM)) != null;
						if (flag3)
						{
							TextObject textObject2;
							bool flag4 = !Campaign.Current.Models.KingdomDecisionPermissionModel.IsWarDecisionAllowedBetweenKingdoms(kingdomTruceItemVM.Faction1 as Kingdom, kingdomTruceItemVM.Faction2 as Kingdom, ref textObject2);
							if (flag4)
							{
								disabledReason = textObject2;
								__result = false;
								return false;
							}
						}
						else
						{
							TextObject textObject3;
							bool flag5 = item is KingdomWarItemVM && !Campaign.Current.Models.KingdomDecisionPermissionModel.IsPeaceDecisionAllowedBetweenKingdoms(item.Faction1 as Kingdom, item.Faction2 as Kingdom, ref textObject3);
							if (flag5)
							{
								disabledReason = textObject3;
								__result = false;
								return false;
							}
						}
						OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
						bool flag6 = heroActiveMilitaryOP == null || !heroActiveMilitaryOP.IsHighLevelMilitaryOP();
						if (flag6)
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
			return result;
		}
	}
}
