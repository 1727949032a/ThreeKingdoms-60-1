using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.ButterLib.ObjectSystem.Extensions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountryManager;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountrySystem;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.data;

namespace YiGu.ThreeKingdoms.Modules.Models
{
	// Token: 0x02000053 RID: 83
	public class TKClanPoliticsModel : DefaultClanPoliticsModel
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x000154E8 File Offset: 0x000136E8
		public override ExplainedNumber CalculateInfluenceChange(Clan clan, bool includeDescriptions = false)
		{
			ExplainedNumber result;
			result..ctor(0f, includeDescriptions, null);
			this.CalculateInfluenceChangeInternal(clan, ref result);
			return result;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00015514 File Offset: 0x00013714
		private void CalculateInfluenceChangeInternal(Clan clan, ref ExplainedNumber influenceChange)
		{
			bool perkValue = clan.Leader.GetPerkValue(DefaultPerks.Charm.ImmortalCharm);
			if (perkValue)
			{
				influenceChange.Add(DefaultPerks.Charm.ImmortalCharm.PrimaryBonus, DefaultPerks.Charm.ImmortalCharm.Name, null);
			}
			bool isUnderMercenaryService = clan.IsUnderMercenaryService;
			if (isUnderMercenaryService)
			{
				int num = MathF.Ceiling(clan.Influence * (1f / Campaign.Current.Models.ClanFinanceModel.RevenueSmoothenFraction()));
				influenceChange.Add(-(float)num, TKClanPoliticsModel._mercenaryStr, null);
			}
			float num2 = 0f;
			foreach (WarPartyComponent warPartyComponent in clan.WarPartyComponents)
			{
				MobileParty mobileParty = warPartyComponent.MobileParty;
				bool flag13 = mobileParty.Army != null && mobileParty.Army.LeaderParty != mobileParty && mobileParty.LeaderHero != null;
				if (flag13)
				{
					num2 += Campaign.Current.Models.ArmyManagementCalculationModel.DailyBeingAtArmyInfluenceAward(mobileParty);
				}
			}
			influenceChange.Add(num2, TKClanPoliticsModel._armyMemberStr, null);
			bool flag2 = clan.MapFaction.Leader == clan.Leader && clan.MapFaction.IsKingdomFaction;
			if (flag2)
			{
				influenceChange.Add(3f, TKClanPoliticsModel._kingBonusStr, null);
			}
			float num3 = 0f;
			foreach (Settlement settlement in clan.Settlements)
			{
				bool isTown = settlement.IsTown;
				if (isTown)
				{
					foreach (Building building in settlement.Town.Buildings)
					{
						num3 += building.GetBuildingEffectAmount(5);
					}
				}
			}
			bool flag3 = num3 > 0f;
			if (flag3)
			{
				influenceChange.Add(num3, TKClanPoliticsModel._townProjectStr, null);
			}
			bool flag4 = clan == Clan.PlayerClan && clan.MapFaction.MainHeroCrimeRating > 0f;
			if (flag4)
			{
				int num4 = (int)(clan.MapFaction.MainHeroCrimeRating * -0.5f);
				influenceChange.Add((float)num4, TKClanPoliticsModel._crimeStr, null);
			}
			float num5 = 0f;
			foreach (Hero hero in clan.SupporterNotables)
			{
				bool flag5 = hero.CurrentSettlement != null;
				if (flag5)
				{
					float influenceBonusToClan = Campaign.Current.Models.NotablePowerModel.GetInfluenceBonusToClan(hero);
					num5 += influenceBonusToClan;
				}
			}
			bool flag6 = num5 > 0f;
			if (flag6)
			{
				influenceChange.Add(num5, TKClanPoliticsModel._supporterStr, null);
			}
			bool flag7 = clan.Kingdom != null && !clan.IsUnderMercenaryService;
			if (flag7)
			{
				this.CalculateInfluenceChangeDueToPolicies(clan, ref influenceChange);
			}
			this.CalculateInfluenceChangeDueToIssues(clan, ref influenceChange);
			MBReadOnlyList<Settlement> settlements = clan.Settlements;
			foreach (Settlement settlement2 in settlements)
			{
				bool isVillage = settlement2.IsVillage;
				if (!isVillage)
				{
					bool flag8 = settlement2.Town.Governor != null && MBObjectBaseExtensions.HasFlag(settlement2.SettlementComponent, "is_influence_countrysystem_bonus");
					if (flag8)
					{
						string countyTagForSettlement = CountyManager.GetCountyTagForSettlement(settlement2);
						float settlementInfulenceValue = CountyManager.GetSettlementInfulenceValue(countyTagForSettlement);
						string text = CountyManager.GetCountyBonus(countyTagForSettlement).BonusName.ToString();
						influenceChange.Add(settlementInfulenceValue, new TextObject(text, null), null);
					}
				}
			}
			bool flag9 = CountrySystemData.HasHistoryCountyflags != null;
			if (flag9)
			{
				using (HashSet<string>.Enumerator enumerator6 = CountrySystemData.HasHistoryCountyflags.GetEnumerator())
				{
					while (enumerator6.MoveNext())
					{
						string flag = enumerator6.Current;
						bool flag10 = (from t in settlements
						where MBObjectBaseExtensions.HasFlag(t.SettlementComponent, flag)
						select t).Count<Settlement>() > 0;
						if (flag10)
						{
							using (Dictionary<string, HistoricalRegionCombination>.ValueCollection.Enumerator enumerator7 = CountyManager._historicalCombinations.Values.GetEnumerator())
							{
								if (enumerator7.MoveNext())
								{
									HistoricalRegionCombination historicalRegionCombination = enumerator7.Current;
									bool flag11 = flag == "is_influence_countrysystem_bonus" + historicalRegionCombination.CombinationId;
									if (flag11)
									{
										string text2 = historicalRegionCombination.CombinationName.ToString();
										float historySettlementInfluenceValue = CountyManager.GetHistorySettlementInfluenceValue(historicalRegionCombination);
										influenceChange.Add(historySettlementInfluenceValue, new TextObject(text2, null), null);
									}
								}
							}
						}
					}
				}
			}
			bool flag12 = clan.Leader.Culture.HasFeat(YiguCulturalFeats.SiliInfluenceGetFeat);
			if (flag12)
			{
				influenceChange.AddFactor(0.2f, null);
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00015A48 File Offset: 0x00013C48
		private void CalculateInfluenceChangeDueToPolicies(Clan clan, ref ExplainedNumber influenceChange)
		{
			bool flag = clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.FeudalInheritance);
			if (flag)
			{
				influenceChange.Add(0.1f * (float)clan.Settlements.Count, DefaultPolicies.FeudalInheritance.Name, null);
			}
			bool flag2 = clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.Serfdom);
			if (flag2)
			{
				influenceChange.Add(0.2f * (float)clan.Settlements.Count((Settlement t) => t.IsVillage), DefaultPolicies.Serfdom.Name, null);
			}
			bool flag3 = clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.LordsPrivyCouncil) && clan.Tier >= 5;
			if (flag3)
			{
				influenceChange.Add(0.5f, DefaultPolicies.LordsPrivyCouncil.Name, null);
			}
			bool flag4 = clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.Senate) && clan.Tier >= 3;
			if (flag4)
			{
				influenceChange.Add(0.5f, DefaultPolicies.Senate.Name, null);
			}
			bool flag5 = clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.NobleRetinues) && clan.Tier >= 5;
			if (flag5)
			{
				influenceChange.Add(-1f, DefaultPolicies.NobleRetinues.Name, null);
			}
			bool flag6 = clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.Bailiffs);
			if (flag6)
			{
				int num = clan.Settlements.Count((Settlement settlement) => settlement.IsTown && settlement.Town.Security > 60f);
				influenceChange.Add((float)num, DefaultPolicies.Bailiffs.Name, null);
			}
			bool flag7 = clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.CouncilOfTheCommons);
			if (flag7)
			{
				float num2 = 0f;
				foreach (Settlement settlement2 in clan.Settlements)
				{
					num2 += (float)settlement2.Notables.Count * 0.1f;
				}
				influenceChange.Add(num2, DefaultPolicies.CouncilOfTheCommons.Name, null);
			}
			bool flag8 = clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.TrialByJury);
			if (flag8)
			{
				influenceChange.Add(-1f, DefaultPolicies.TrialByJury.Name, null);
			}
			bool flag9 = clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.Lawspeakers);
			if (flag9)
			{
				float num3 = (clan.Leader.GetSkillValue(DefaultSkills.Charm) > 100) ? 0.5f : -0.5f;
				influenceChange.Add(num3, DefaultPolicies.Lawspeakers.Name, null);
			}
			bool flag10 = clan == clan.Kingdom.RulingClan;
			if (flag10)
			{
				bool flag11 = clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.SacredMajesty);
				if (flag11)
				{
					influenceChange.Add(3f, DefaultPolicies.SacredMajesty.Name, null);
				}
				bool flag12 = clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.Marshals);
				if (flag12)
				{
					influenceChange.Add(-1f, DefaultPolicies.Marshals.Name, null);
				}
			}
			else
			{
				bool flag13 = clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.SacredMajesty);
				if (flag13)
				{
					influenceChange.Add(-0.5f, DefaultPolicies.SacredMajesty.Name, null);
				}
				bool flag14 = clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.RoyalGuard);
				if (flag14)
				{
					influenceChange.Add(-0.2f, DefaultPolicies.RoyalGuard.Name, null);
				}
			}
			bool flag15 = clan == clan.Kingdom.RulingClan && clan.Culture.HasFeat(YiguCulturalFeats.JingzhouGovernInfluenceFeat);
			if (flag15)
			{
				influenceChange.AddFactor(YiguCulturalFeats.JingzhouGovernInfluenceFeat.EffectBonus, GameTexts.FindText("str_culture", null));
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00015E58 File Offset: 0x00014058
		private void CalculateInfluenceChangeDueToIssues(Clan clan, ref ExplainedNumber influenceChange)
		{
			Campaign.Current.Models.IssueModel.GetIssueEffectOfClan(DefaultIssueEffects.ClanInfluence, clan, ref influenceChange);
		}

		// Token: 0x040000E4 RID: 228
		private static readonly TextObject _supporterStr = new TextObject("{=RzFyGnWJ}Supporters", null);

		// Token: 0x040000E5 RID: 229
		private static readonly TextObject _crimeStr = new TextObject("{=MvxW9rmf}Criminal", null);

		// Token: 0x040000E6 RID: 230
		private static readonly TextObject _armyMemberStr = new TextObject("{=XAdBVsXV}Clan members in an army", null);

		// Token: 0x040000E7 RID: 231
		private static readonly TextObject _townProjectStr = new TextObject("{=8Yb3IVvb}Settlement Buildings", null);

		// Token: 0x040000E8 RID: 232
		private static readonly TextObject _mercenaryStr = new TextObject("{=qcaaJLhx}Mercenary Contract", null);

		// Token: 0x040000E9 RID: 233
		private static readonly TextObject _kingBonusStr = new TextObject("{=JNS46jsG}King bonus", null);
	}
}
