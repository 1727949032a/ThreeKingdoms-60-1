using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Policies;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x02000169 RID: 361
	public class KingdomPoliciesVMGetCanProposeOrDisavowPolicyWithReason
	{
		// Token: 0x06000B77 RID: 2935 RVA: 0x00069C64 File Offset: 0x00067E64
		public static bool Prefix(KingdomPoliciesVM __instance, bool hasUnresolvedDecision, out TextObject disabledReason, ref bool __result)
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
				bool isUnderMercenaryService = Clan.PlayerClan.IsUnderMercenaryService;
				if (isUnderMercenaryService)
				{
					disabledReason = GameTexts.FindText("str_mercenaries_cannot_propose_policies", null);
					__result = false;
					result = false;
				}
				else
				{
					bool flag2 = !hasUnresolvedDecision && Clan.PlayerClan.Influence < (float)__instance.ProposalAndDisavowalCost;
					if (flag2)
					{
						disabledReason = GameTexts.FindText("str_warning_you_dont_have_enough_influence", null);
						__result = false;
						result = false;
					}
					else
					{
						OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(Hero.MainHero);
						bool flag3 = heroActiveMilitaryOP == null || !heroActiveMilitaryOP.IsHighLevelMilitaryOP();
						if (flag3)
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
