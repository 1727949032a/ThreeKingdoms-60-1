using System;
using Bannerlord.ButterLib.ObjectSystem.Extensions;
using Helpers;
using MCM.Abstractions.Base.PerSave;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.Config;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountryManager;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountrySystem;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.data;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000072 RID: 114
	public class TKSettlementProsperityModel : DefaultSettlementProsperityModel
	{
		// Token: 0x06000289 RID: 649 RVA: 0x000253B4 File Offset: 0x000235B4
		public override ExplainedNumber CalculateHearthChange(Village village, bool includeDescriptions = false)
		{
			ExplainedNumber result;
			try
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(0f, includeDescriptions, null);
				this.CalculateHearthChangeInternal(village, ref explainedNumber, includeDescriptions);
				this.ApplySpecialityForHearthChangeInternal(village, ref explainedNumber);
				result = explainedNumber;
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
				result = base.CalculateHearthChange(village, includeDescriptions);
			}
			return result;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0002541C File Offset: 0x0002361C
		private void ApplySpecialityForHearthChangeInternal(Village village, ref ExplainedNumber hearthChange)
		{
			bool flag = village.Bound != null && village.Bound.IsTown && village.Bound.Town.Governor != null;
			if (flag)
			{
				float num = 0f;
				SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.Benavolent, village.Bound.Town.Governor, ref num, 3);
				bool flag2 = num > 0f;
				if (flag2)
				{
					HeroSpeciality heroSpecialityReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(village.Bound.Town.Governor, SpecialityCollection.Benavolent);
					hearthChange.Add(num, new TextObject(string.Format("太守特性：{0}", heroSpecialityReadOnly.Speciality.Name), null), null);
				}
			}
		}

		// Token: 0x0600028B RID: 651 RVA: 0x000254D8 File Offset: 0x000236D8
		private void CalculateHearthChangeInternal(Village village, ref ExplainedNumber result, bool includeDescriptions)
		{
			bool flag = village.VillageState == 0;
			if (flag)
			{
				result = new ExplainedNumber((village.Hearth < 300f) ? 1f : ((village.Hearth < 600f) ? 0.5f : 0.1f), includeDescriptions, null);
			}
			bool flag2 = village.VillageState == 4;
			if (flag2)
			{
				result.Add(-1f, TKSettlementProsperityModel.RaidedText, null);
			}
			bool flag3 = village.Settlement.OwnerClan != null && village.Settlement.OwnerClan.Kingdom != null && village.Settlement.OwnerClan.Kingdom.ActivePolicies.Contains(DefaultPolicies.GrazingRights);
			if (flag3)
			{
				result.Add(-0.25f, DefaultPolicies.GrazingRights.Name, null);
			}
			bool flag4 = village.Bound != null && village.VillageState == 0;
			if (flag4)
			{
				bool flag5 = village.Bound.Town.CurrentDefaultBuilding != null && Extensions.IsEmpty<Building>(village.Bound.Town.BuildingsInProgress);
				if (flag5)
				{
					BuildingHelper.AddDefaultDailyBonus(village.Bound.Town, 14, ref result);
				}
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Medicine.BushDoctor, village.Bound.Town, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Athletics.Energetic, village.Bound.Town, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Steward.AidCorps, village.Bound.Town, ref result);
			}
			bool flag6 = village.Settlement.OwnerClan.Culture.HasFeat(YiguCulturalFeats.YouzhouVillageGrowthPenaltyFeat) && result.ResultNumber >= 0f;
			if (flag6)
			{
				result.AddFactor(YiguCulturalFeats.YouzhouVillageGrowthPenaltyFeat.EffectBonus, GameTexts.FindText("str_culture", null));
			}
			bool flag7 = village.Settlement.OwnerClan.Culture.HasFeat(YiguCulturalFeats.JizhouVillageGrowthFeat) && result.ResultNumber >= 0f;
			if (flag7)
			{
				result.AddFactor(YiguCulturalFeats.JizhouVillageGrowthFeat.EffectBonus, GameTexts.FindText("str_culture", null));
			}
			bool flag8 = village.Settlement.OwnerClan.Culture.HasFeat(YiguCulturalFeats.JiaozhouVillageGrowthFeat) && result.ResultNumber >= 0f;
			if (flag8)
			{
				result.AddFactor(YiguCulturalFeats.JiaozhouVillageGrowthFeat.EffectBonus, GameTexts.FindText("str_culture", null));
			}
			Campaign.Current.Models.IssueModel.GetIssueEffectsOfSettlement(DefaultIssueEffects.VillageHearth, village.Settlement, ref result);
			bool flag9 = village.Bound != null && village.Bound.Town.Governor != null;
			if (flag9)
			{
				float theGovernorGovernanceValue = CountyManager.GetTheGovernorGovernanceValue(village.Bound.Town.Governor);
				float settlementGovernanceDifficultyValue = CountyManager.GetSettlementGovernanceDifficultyValue(village.Bound.Town);
				float num = theGovernorGovernanceValue - settlementGovernanceDifficultyValue;
				bool flag10 = num < 0f;
				if (flag10)
				{
					num = -0.35f;
					result.Add(num, new TextObject("太守治理现状：民不聊生", null), null);
				}
				else
				{
					bool flag11 = num < 2000f;
					if (flag11)
					{
						num = -0.25f;
						result.Add(num, new TextObject("太守治理现状：苟安一时", null), null);
					}
					else
					{
						bool flag12 = num < 4000f;
						if (flag12)
						{
							num = 0.25f;
							result.Add(num, new TextObject("太守治理现状：政清人和", null), null);
						}
						else
						{
							bool flag13 = num < 7500f;
							if (flag13)
							{
								num = 0.5f;
								result.Add(num, new TextObject("太守治理现状：百废俱兴", null), null);
							}
							else
							{
								num = 0.75f;
								result.Add(num, new TextObject("太守治理现状：政通人和", null), null);
							}
						}
					}
				}
			}
			else
			{
				bool flag14 = village.Bound != null;
				if (flag14)
				{
					float num2 = 12f;
					num2 -= (float)village.Bound.Town.OwnerClan.Tier;
					bool flag15 = village.Bound.Town.OwnerClan != Clan.PlayerClan;
					if (flag15)
					{
						num2 = 0.5f;
					}
					result.Add(-num2, new TextObject("太守治理现状：无人治理", null), null);
				}
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00025918 File Offset: 0x00023B18
		public override ExplainedNumber CalculateProsperityChange(Town fortification, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.CalculateProsperityChange(fortification, includeDescriptions);
			bool flag = fortification.IsTown && fortification.Governor != null;
			if (flag)
			{
				float num = 0f;
				SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.CommercialTalent, fortification.Governor, ref num, 1);
				bool flag2 = num > 0f;
				if (flag2)
				{
					HeroSpeciality heroSpecialityReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(fortification.Governor, SpecialityCollection.CommercialTalent);
					result.Add(num, new TextObject(string.Format("太守特性：{0}", heroSpecialityReadOnly.Speciality.Name), null), null);
				}
			}
			bool flag3 = MBObjectBaseExtensions.HasFlag(fortification.Settlement.SettlementComponent, "is_prosperity_countrysystem_bonus");
			if (flag3)
			{
				bool flag4 = fortification.Governor != null;
				if (flag4)
				{
					string countyTagForSettlement = CountyManager.GetCountyTagForSettlement(fortification.Settlement);
					string text = CountyManager.GetCountyBonus(countyTagForSettlement).BonusName.ToString();
					float settlementProsperityValue = CountyManager.GetSettlementProsperityValue(countyTagForSettlement);
					result.Add(settlementProsperityValue, new TextObject(text, null), null);
				}
				else
				{
					bool flag5 = fortification.OwnerClan != Clan.PlayerClan && PerSaveSettings<ThreeKingdomsCountrySystemMCMUISettings>.Instance.AiGovernor;
					if (flag5)
					{
						string countyTagForSettlement2 = CountyManager.GetCountyTagForSettlement(fortification.Settlement);
						string text2 = CountyManager.GetCountyBonus(countyTagForSettlement2).BonusName.ToString();
						float settlementProsperityValue2 = CountyManager.GetSettlementProsperityValue(countyTagForSettlement2);
						result.Add(settlementProsperityValue2, new TextObject(text2, null), null);
					}
				}
			}
			bool flag6 = fortification.Governor != null && fortification != null && CountrySystemData.HasHistoryCountyflags != null;
			if (flag6)
			{
				bool flag7 = false;
				foreach (string text3 in CountrySystemData.HasHistoryCountyflags)
				{
					foreach (string str in CountrySystemData.HistoryCountyflags)
					{
						foreach (HistoricalRegionCombination historicalRegionCombination in CountyManager._historicalCombinations.Values)
						{
							bool flag8 = text3 == str + historicalRegionCombination.CombinationId;
							if (flag8)
							{
								bool flag9 = MBObjectBaseExtensions.HasFlag(fortification, text3);
								if (flag9)
								{
									string text4 = historicalRegionCombination.CombinationName.ToString();
									float historySeettlementprosperityValue = CountyManager.GetHistorySeettlementprosperityValue(historicalRegionCombination);
									result.Add(historySeettlementprosperityValue, new TextObject(text4, null), null);
									flag7 = true;
									break;
								}
							}
						}
						bool flag10 = flag7;
						if (flag10)
						{
							break;
						}
					}
					bool flag11 = flag7;
					if (flag11)
					{
						break;
					}
				}
			}
			bool flag12 = fortification.Governor != null;
			if (flag12)
			{
				float theGovernorGovernanceValue = CountyManager.GetTheGovernorGovernanceValue(fortification.Governor);
				float settlementGovernanceDifficultyValue = CountyManager.GetSettlementGovernanceDifficultyValue(fortification);
				float num2 = theGovernorGovernanceValue - settlementGovernanceDifficultyValue;
				bool flag13 = num2 < 0f;
				if (flag13)
				{
					num2 = -1.5f;
					result.Add(num2, new TextObject("太守治理现状：民不聊生", null), null);
				}
				else
				{
					bool flag14 = num2 < 2000f;
					if (flag14)
					{
						num2 = -0.5f;
						result.Add(num2, new TextObject("太守治理现状：苟安一时", null), null);
					}
					else
					{
						bool flag15 = num2 < 4000f;
						if (flag15)
						{
							num2 = 0.25f;
							result.Add(num2, new TextObject("太守治理现状：政清人和", null), null);
						}
						else
						{
							bool flag16 = num2 < 7500f;
							if (flag16)
							{
								num2 = 0.5f;
								result.Add(num2, new TextObject("太守治理现状：百废俱兴", null), null);
							}
							else
							{
								num2 = 1.25f;
								result.Add(num2, new TextObject("太守治理现状：政通人和", null), null);
							}
						}
					}
				}
			}
			else
			{
				float num3 = 12f;
				num3 -= (float)fortification.OwnerClan.Tier;
				bool flag17 = fortification.OwnerClan != Clan.PlayerClan;
				if (flag17)
				{
					num3 = 1f;
				}
				result.Add(-num3, new TextObject("太守治理现状：无人治理", null), null);
			}
			return result;
		}

		// Token: 0x04000136 RID: 310
		private static readonly TextObject RaidedText = new TextObject("{=RVas572P}Raided", null);
	}
}
