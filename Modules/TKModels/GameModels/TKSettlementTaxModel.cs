using System;
using Bannerlord.ButterLib.ObjectSystem.Extensions;
using Helpers;
using MCM.Abstractions.Base.PerSave;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.Config;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountryManager;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountrySystem;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.data;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000074 RID: 116
	public class TKSettlementTaxModel : DefaultSettlementTaxModel
	{
		// Token: 0x06000291 RID: 657 RVA: 0x00026238 File Offset: 0x00024438
		public override ExplainedNumber CalculateTownTax(Town town, bool includeDescriptions = false)
		{
			ExplainedNumber result;
			try
			{
				ExplainedNumber explainedNumber = base.CalculateTownTax(town, includeDescriptions);
				this.CalculateDailyTaxInternal(town, ref explainedNumber);
				bool flag = town.OwnerClan != Clan.PlayerClan;
				if (flag)
				{
					explainedNumber.Add(explainedNumber.ResultNumber * 1f, this._description, null);
				}
				bool isCastle = town.IsCastle;
				if (isCastle)
				{
					bool flag2 = town.OwnerClan != Clan.PlayerClan;
					if (flag2)
					{
						explainedNumber.Add(explainedNumber.ResultNumber * 1f, this._description, null);
					}
				}
				result = explainedNumber;
			}
			catch (Exception arg)
			{
				TKLog.Instance.Error(string.Format("has err:{0}", arg));
				result = base.CalculateTownTax(town, includeDescriptions);
			}
			return result;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00026308 File Offset: 0x00024508
		private void CalculateDailyTaxInternal(Town town, ref ExplainedNumber result)
		{
			float rawTax = this.CalculateDailyTax(town, ref result);
			this.CalculatePolicyGoldCut(town, rawTax, ref result);
			bool flag = town.IsTown || town.IsCastle;
			if (flag)
			{
				bool perkValueForTown = PerkHelper.GetPerkValueForTown(DefaultPerks.Bow.QuickDraw, town);
				if (perkValueForTown)
				{
					PerkHelper.AddPerkBonusForTown(DefaultPerks.Bow.QuickDraw, town, ref result);
				}
				Hero governor = town.Governor;
				bool flag2 = governor != null && governor.GetPerkValue(DefaultPerks.Steward.Logistician);
				if (flag2)
				{
					PerkHelper.AddPerkBonusForTown(DefaultPerks.Steward.Logistician, town, ref result);
				}
			}
			bool isTown = town.IsTown;
			if (isTown)
			{
				bool perkValueForTown2 = PerkHelper.GetPerkValueForTown(DefaultPerks.Scouting.DesertBorn, town);
				if (perkValueForTown2)
				{
					PerkHelper.AddPerkBonusForTown(DefaultPerks.Scouting.DesertBorn, town, ref result);
				}
				bool flag3 = town.Governor != null && town.Governor.GetPerkValue(DefaultPerks.Steward.PriceOfLoyalty);
				if (flag3)
				{
					int num = town.Governor.GetSkillValue(DefaultSkills.Steward) - Campaign.Current.Models.CharacterDevelopmentModel.MinSkillRequiredForEpicPerkBonus;
					result.AddFactor(DefaultPerks.Steward.PriceOfLoyalty.SecondaryBonus * (float)num, DefaultPerks.Steward.PriceOfLoyalty.Name);
				}
				bool flag4 = town.OwnerClan.Culture.HasFeat(YiguCulturalFeats.YanzhouTaxBonusFeat);
				if (flag4)
				{
					result.AddFactor(YiguCulturalFeats.YanzhouTaxBonusFeat.EffectBonus, GameTexts.FindText("str_culture", null));
				}
				bool flag5 = town.OwnerClan.Culture.HasFeat(YiguCulturalFeats.YongliangTaxPenaltyFeat);
				if (flag5)
				{
					result.AddFactor(YiguCulturalFeats.YongliangTaxPenaltyFeat.EffectBonus, GameTexts.FindText("str_culture", null));
				}
				bool flag6 = town.OwnerClan.Culture.HasFeat(YiguCulturalFeats.YuzhouTaxPenaltyFeat);
				if (flag6)
				{
					result.AddFactor(YiguCulturalFeats.YuzhouTaxPenaltyFeat.EffectBonus, GameTexts.FindText("str_culture", null));
				}
				bool flag7 = town.OwnerClan.Culture.HasFeat(YiguCulturalFeats.JiaozhouTaxPenaltyFeat);
				if (flag7)
				{
					result.AddFactor(YiguCulturalFeats.JiaozhouTaxPenaltyFeat.EffectBonus, GameTexts.FindText("str_culture", null));
				}
				bool flag8 = town.OwnerClan.Culture.HasFeat(YiguCulturalFeats.XuzhouTaxPenaltyFeat);
				if (flag8)
				{
					result.AddFactor(YiguCulturalFeats.XuzhouTaxPenaltyFeat.EffectBonus, GameTexts.FindText("str_culture", null));
				}
				bool flag9 = town.OwnerClan.Culture.HasFeat(YiguCulturalFeats.BingzhouTaxPenaltyFeat);
				if (flag9)
				{
					result.AddFactor(YiguCulturalFeats.BingzhouTaxPenaltyFeat.EffectBonus, GameTexts.FindText("str_culture", null));
				}
				bool flag10 = town.OwnerClan.Culture.HasFeat(YiguCulturalFeats.SiliTaxPenaltyFeat);
				if (flag10)
				{
					result.AddFactor(YiguCulturalFeats.SiliTaxPenaltyFeat.EffectBonus, GameTexts.FindText("str_culture", null));
				}
				bool flag11 = town.OwnerClan.Culture.HasFeat(YiguCulturalFeats.QingzhouTaxPenaltyFeat);
				if (flag11)
				{
					result.AddFactor(YiguCulturalFeats.QingzhouTaxPenaltyFeat.EffectBonus, GameTexts.FindText("str_culture", null));
				}
			}
			bool flag12 = town.Governor != null;
			if (flag12)
			{
				float theGovernorGovernanceValue = CountyManager.GetTheGovernorGovernanceValue(town.Governor);
				float settlementGovernanceDifficultyValue = CountyManager.GetSettlementGovernanceDifficultyValue(town);
				float num2 = theGovernorGovernanceValue - settlementGovernanceDifficultyValue;
				bool flag13 = num2 < 0f;
				if (flag13)
				{
					num2 = -0.15f;
					result.Add(num2, new TextObject("太守治理现状：民不聊生", null), null);
				}
				else
				{
					bool flag14 = num2 < 2000f;
					if (flag14)
					{
						num2 = -0.05f;
						result.Add(num2, new TextObject("太守治理现状：苟安一时", null), null);
					}
					else
					{
						bool flag15 = num2 < 4000f;
						if (flag15)
						{
							num2 = 0.01f;
							result.Add(num2, new TextObject("太守治理现状：政清人和", null), null);
						}
						else
						{
							bool flag16 = num2 < 7500f;
							if (flag16)
							{
								num2 = 0.05f;
								result.Add(num2, new TextObject("太守治理现状：百废俱兴", null), null);
							}
							else
							{
								num2 = 0.1f;
								result.Add(num2, new TextObject("太守治理现状：政通人和", null), null);
							}
						}
					}
				}
			}
			else
			{
				float num3 = 7f;
				num3 -= (float)town.OwnerClan.Tier;
				bool flag17 = town.OwnerClan != Clan.PlayerClan;
				if (flag17)
				{
					num3 = 0.05f;
				}
				num3 /= 10f;
				result.Add(-num3, new TextObject("太守治理现状：无人治理", null), null);
			}
			bool flag18 = MBObjectBaseExtensions.HasFlag(town.Settlement.SettlementComponent, "is_taxincome_countrysystem_bonus");
			if (flag18)
			{
				bool flag19 = town.Governor != null;
				if (flag19)
				{
					string countyTagForSettlement = CountyManager.GetCountyTagForSettlement(town.Settlement);
					float settlementTaxValue = CountyManager.GetSettlementTaxValue(countyTagForSettlement);
					string text = CountyManager.GetCountyBonus(countyTagForSettlement).BonusName.ToString();
					result.AddFactor(settlementTaxValue, new TextObject(text, null));
				}
				else
				{
					bool flag20 = town.OwnerClan != Clan.PlayerClan && PerSaveSettings<ThreeKingdomsCountrySystemMCMUISettings>.Instance.AiGovernor;
					if (flag20)
					{
						string countyTagForSettlement2 = CountyManager.GetCountyTagForSettlement(town.Settlement);
						float settlementTaxValue2 = CountyManager.GetSettlementTaxValue(countyTagForSettlement2);
						string text2 = CountyManager.GetCountyBonus(countyTagForSettlement2).BonusName.ToString();
						result.AddFactor(settlementTaxValue2, new TextObject(text2, null));
					}
				}
			}
			bool flag21 = town.Governor != null && town != null && CountrySystemData.HasHistoryCountyflags != null;
			if (flag21)
			{
				bool flag22 = false;
				foreach (string text3 in CountrySystemData.HasHistoryCountyflags)
				{
					foreach (string str in CountrySystemData.HistoryCountyflags)
					{
						foreach (HistoricalRegionCombination historicalRegionCombination in CountyManager._historicalCombinations.Values)
						{
							bool flag23 = text3 == str + historicalRegionCombination.CombinationId;
							if (flag23)
							{
								bool flag24 = MBObjectBaseExtensions.HasFlag(town, text3);
								if (flag24)
								{
									string text4 = historicalRegionCombination.CombinationName.ToString();
									float historySettlementTaxValue = CountyManager.GetHistorySettlementTaxValue(historicalRegionCombination);
									result.Add(historySettlementTaxValue, new TextObject(text4, null), null);
									flag22 = true;
									break;
								}
							}
						}
						bool flag25 = flag22;
						if (flag25)
						{
							break;
						}
					}
					bool flag26 = flag22;
					if (flag26)
					{
						break;
					}
				}
			}
			this.GetSettlementTaxChangeDueToIssues(town, ref result);
			this.CalculateSettlementTaxDueToSecurity(town, ref result);
			this.CalculateSettlementTaxDueToLoyalty(town, ref result);
			this.CalculateSettlementTaxDueToBuildings(town, ref result);
			result.Clamp(0f, float.MaxValue);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x000269DC File Offset: 0x00024BDC
		private float CalculateDailyTax(Town town, ref ExplainedNumber explainedNumber)
		{
			float prosperity = town.Prosperity;
			float num = 1f;
			bool flag = town.Settlement.OwnerClan.Kingdom != null && town.Settlement.OwnerClan.Kingdom.ActivePolicies.Contains(DefaultPolicies.CouncilOfTheCommons);
			if (flag)
			{
				num -= 0.05f;
			}
			float num2 = 0.35f;
			float num3 = prosperity * num2 * num;
			explainedNumber.Add(num3, TKSettlementTaxModel.ProsperityText, null);
			return explainedNumber.ResultNumber;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00026A60 File Offset: 0x00024C60
		private void CalculatePolicyGoldCut(Town town, float rawTax, ref ExplainedNumber explainedNumber)
		{
			bool isKingdomFaction = town.MapFaction.IsKingdomFaction;
			if (isKingdomFaction)
			{
				Kingdom kingdom = (Kingdom)town.MapFaction;
				bool flag = kingdom.ActivePolicies.Contains(DefaultPolicies.Magistrates);
				if (flag)
				{
					explainedNumber.Add(-0.05f * rawTax, DefaultPolicies.Magistrates.Name, null);
				}
				bool flag2 = kingdom.ActivePolicies.Contains(DefaultPolicies.Cantons);
				if (flag2)
				{
					explainedNumber.Add(-0.1f * rawTax, DefaultPolicies.Cantons.Name, null);
				}
				bool flag3 = kingdom.ActivePolicies.Contains(DefaultPolicies.Bailiffs);
				if (flag3)
				{
					explainedNumber.Add(-0.05f * rawTax, DefaultPolicies.Bailiffs.Name, null);
				}
				bool flag4 = kingdom.ActivePolicies.Contains(DefaultPolicies.TribunesOfThePeople);
				if (flag4)
				{
					explainedNumber.Add(-0.05f * rawTax, DefaultPolicies.TribunesOfThePeople.Name, null);
				}
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00026B46 File Offset: 0x00024D46
		private void GetSettlementTaxChangeDueToIssues(Town center, ref ExplainedNumber result)
		{
			Campaign.Current.Models.IssueModel.GetIssueEffectsOfSettlement(DefaultIssueEffects.SettlementTax, center.Owner.Settlement, ref result);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00026B70 File Offset: 0x00024D70
		private void CalculateSettlementTaxDueToSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
			SettlementSecurityModel settlementSecurityModel = Campaign.Current.Models.SettlementSecurityModel;
			bool flag = town.Security >= (float)settlementSecurityModel.ThresholdForTaxBoost;
			if (flag)
			{
				settlementSecurityModel.CalculateGoldGainDueToHighSecurity(town, ref explainedNumber);
			}
			else
			{
				bool flag2 = town.Security >= (float)settlementSecurityModel.ThresholdForHigherTaxCorruption && town.Security < (float)settlementSecurityModel.ThresholdForTaxCorruption;
				if (flag2)
				{
					settlementSecurityModel.CalculateGoldCutDueToLowSecurity(town, ref explainedNumber);
				}
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00026BE0 File Offset: 0x00024DE0
		private void CalculateSettlementTaxDueToLoyalty(Town town, ref ExplainedNumber explainedNumber)
		{
			SettlementLoyaltyModel settlementLoyaltyModel = Campaign.Current.Models.SettlementLoyaltyModel;
			bool flag = town.Loyalty >= (float)settlementLoyaltyModel.ThresholdForTaxBoost;
			if (flag)
			{
				settlementLoyaltyModel.CalculateGoldGainDueToHighLoyalty(town, ref explainedNumber);
			}
			else
			{
				bool flag2 = town.Loyalty >= (float)settlementLoyaltyModel.ThresholdForHigherTaxCorruption && town.Loyalty <= (float)settlementLoyaltyModel.ThresholdForTaxCorruption;
				if (flag2)
				{
					settlementLoyaltyModel.CalculateGoldCutDueToLowLoyalty(town, ref explainedNumber);
				}
				else
				{
					bool flag3 = town.Loyalty < (float)settlementLoyaltyModel.ThresholdForHigherTaxCorruption;
					if (flag3)
					{
						explainedNumber.AddFactor(-1f, TKSettlementTaxModel.VeryLowLoyalty);
					}
				}
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00026C78 File Offset: 0x00024E78
		private void CalculateSettlementTaxDueToBuildings(Town town, ref ExplainedNumber result)
		{
			bool flag = town.IsTown || town.IsCastle;
			if (flag)
			{
				foreach (Building building in town.Buildings)
				{
					float buildingEffectAmount = building.GetBuildingEffectAmount(3);
					result.AddFactor(buildingEffectAmount * 0.01f, building.Name);
				}
			}
		}

		// Token: 0x04000137 RID: 311
		private readonly TextObject _description = new TextObject("税收", null);

		// Token: 0x04000138 RID: 312
		private static readonly TextObject VeryLowLoyalty = new TextObject("{=CcQzFnpN}Very Low Loyalty", null);

		// Token: 0x04000139 RID: 313
		private static readonly TextObject ProsperityText = GameTexts.FindText("str_prosperity", null);
	}
}
