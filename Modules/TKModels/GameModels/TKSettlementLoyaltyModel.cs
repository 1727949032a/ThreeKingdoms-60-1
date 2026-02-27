using System;
using System.Collections.Generic;
using Bannerlord.ButterLib.ObjectSystem.Extensions;
using MCM.Abstractions.Base.PerSave;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Modules.HistoryKingdoms;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.Config;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountryManager;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountrySystem;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.data;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.SystemComponet;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000070 RID: 112
	public class TKSettlementLoyaltyModel : DefaultSettlementLoyaltyModel
	{
		// Token: 0x06000280 RID: 640 RVA: 0x000245B0 File Offset: 0x000227B0
		public override ExplainedNumber CalculateLoyaltyChange(Town fortification, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.CalculateLoyaltyChange(fortification, includeDescriptions);
			bool flag = HistoryKingdomsBehavior.IsSaviour && fortification.OwnerClan.Kingdom == Clan.PlayerClan.Kingdom;
			if (flag)
			{
				result.AddFactor(0.5f, new TextObject("天命加身！", null));
			}
			bool flag2 = fortification.OwnerClan.Kingdom != null && fortification.OwnerClan.Kingdom.Leader.StringId == "lord_liubei";
			if (flag2)
			{
				bool flag3 = fortification.Loyalty < 30f;
				if (flag3)
				{
					float num = 3f;
					result.Add(num, new TextObject("刘备：仁德昭昭", null), null);
				}
				else
				{
					bool flag4 = fortification.Loyalty < 60f;
					if (flag4)
					{
						float num = 1.5f;
						result.Add(num, new TextObject("刘备：仁德昭昭", null), null);
					}
					else
					{
						bool flag5 = fortification.Loyalty < 80f;
						if (flag5)
						{
							float num = 0.15f;
							result.AddFactor(num, new TextObject("刘备：仁德昭昭", null));
						}
					}
				}
			}
			bool flag6 = fortification.Governor != null;
			if (flag6)
			{
				float theGovernorGovernanceValue = CountyManager.GetTheGovernorGovernanceValue(fortification.Governor);
				float settlementGovernanceDifficultyValue = CountyManager.GetSettlementGovernanceDifficultyValue(fortification);
				float num2 = theGovernorGovernanceValue - settlementGovernanceDifficultyValue;
				bool flag7 = num2 < 0f;
				if (flag7)
				{
					num2 = -0.5f;
					result.Add(num2, new TextObject("太守治理现状：民不聊生", null), null);
				}
				else
				{
					bool flag8 = num2 < 2000f;
					if (flag8)
					{
						num2 = -0.25f;
						result.Add(num2, new TextObject("太守治理现状：苟安一时", null), null);
					}
					else
					{
						bool flag9 = num2 < 4000f;
						if (flag9)
						{
							num2 = 0.25f;
							result.Add(num2, new TextObject("太守治理现状：政清人和", null), null);
						}
						else
						{
							bool flag10 = num2 < 7500f;
							if (flag10)
							{
								num2 = 0.5f;
								result.Add(num2, new TextObject("太守治理现状：百废俱兴", null), null);
							}
							else
							{
								num2 = 1f;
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
				bool flag11 = fortification.OwnerClan != Clan.PlayerClan;
				if (flag11)
				{
					num3 = 0.5f;
				}
				result.Add(-num3, new TextObject("太守治理现状：无人治理", null), null);
			}
			bool flag12 = fortification != null && CountrySystemData.HasHistoryCountyflags != null;
			if (flag12)
			{
				bool flag13 = false;
				foreach (string text in CountrySystemData.HasHistoryCountyflags)
				{
					foreach (string str in CountrySystemData.HistoryCountyflags)
					{
						foreach (HistoricalRegionCombination historicalRegionCombination in CountyManager._historicalCombinations.Values)
						{
							bool flag14 = text == str + historicalRegionCombination.CombinationId;
							if (flag14)
							{
								bool flag15 = MBObjectBaseExtensions.HasFlag(fortification, text);
								if (flag15)
								{
									string text2 = historicalRegionCombination.CombinationName.ToString();
									float historySeettlementloyaltyValue = CountyManager.GetHistorySeettlementloyaltyValue(historicalRegionCombination);
									result.Add(historySeettlementloyaltyValue, new TextObject(text2, null), null);
									flag13 = true;
									break;
								}
							}
						}
						bool flag16 = flag13;
						if (flag16)
						{
							break;
						}
					}
					bool flag17 = flag13;
					if (flag17)
					{
						break;
					}
				}
			}
			bool flag18 = fortification.Governor != null && fortification != null && MBObjectBaseExtensions.HasFlag(fortification, "is_county_controlled");
			if (flag18)
			{
				bool flag19 = fortification.Governor != null;
				if (flag19)
				{
					string countyTagForSettlement = CountyManager.GetCountyTagForSettlement(fortification.Settlement);
					List<Settlement> settlementsByCounty = CountyManager.GetSettlementsByCounty(countyTagForSettlement);
					PoliticalZoningComponent politicalZoningComponent = new PoliticalZoningComponent(fortification.Settlement);
					result.Add(1.25f, new TextObject("完全占领：" + politicalZoningComponent.CountryName, null), null);
				}
				else
				{
					bool flag20 = fortification.OwnerClan != Clan.PlayerClan && PerSaveSettings<ThreeKingdomsCountrySystemMCMUISettings>.Instance.AiGovernor;
					if (flag20)
					{
						string countyTagForSettlement2 = CountyManager.GetCountyTagForSettlement(fortification.Settlement);
						List<Settlement> settlementsByCounty2 = CountyManager.GetSettlementsByCounty(countyTagForSettlement2);
						PoliticalZoningComponent politicalZoningComponent2 = new PoliticalZoningComponent(fortification.Settlement);
						result.Add(1.25f, new TextObject("完全占领：" + politicalZoningComponent2.CountryName, null), null);
					}
				}
			}
			bool flag21 = fortification.Governor != null && fortification != null && MBObjectBaseExtensions.HasFlag(fortification.Settlement.SettlementComponent, "is_loyalty_countrysystem_bonus");
			if (flag21)
			{
				bool flag22 = fortification.Governor != null;
				if (flag22)
				{
					string countyTagForSettlement3 = CountyManager.GetCountyTagForSettlement(fortification.Settlement);
					float settlementLoyaltyValue = CountyManager.GetSettlementLoyaltyValue(countyTagForSettlement3);
					string text3 = CountyManager.GetCountyBonus(countyTagForSettlement3).BonusName.ToString();
					result.Add(settlementLoyaltyValue, new TextObject(text3, null), null);
				}
				else
				{
					bool flag23 = fortification.OwnerClan != Clan.PlayerClan && PerSaveSettings<ThreeKingdomsCountrySystemMCMUISettings>.Instance.AiGovernor;
					if (flag23)
					{
						string countyTagForSettlement4 = CountyManager.GetCountyTagForSettlement(fortification.Settlement);
						float settlementLoyaltyValue2 = CountyManager.GetSettlementLoyaltyValue(countyTagForSettlement4);
						string text4 = CountyManager.GetCountyBonus(countyTagForSettlement4).BonusName.ToString();
						result.Add(settlementLoyaltyValue2, new TextObject(text4, null), null);
					}
				}
			}
			bool flag24 = fortification != null && fortification.Owner != null && fortification.Owner.Culture.HasFeat(YiguCulturalFeats.SiliLoyaltyFeat);
			if (flag24)
			{
				result.AddFactor(YiguCulturalFeats.SiliLoyaltyFeat.EffectBonus, null);
			}
			bool flag25 = fortification.OwnerClan.Kingdom != null && fortification.OwnerClan.Kingdom.StringId == "liuxie";
			if (flag25)
			{
				TextObject textObject = new TextObject("汉室衰微", null);
				bool flag26 = PerSaveSettings<ThreeKingdomsCountrySystemMCMUISettings>.Instance.hanshishuaiwei_debuff_time > TkRebellionsCampaignBehavior._hanshishuaiweidays;
				if (flag26)
				{
					bool flag27 = fortification.Loyalty < 20f;
					if (flag27)
					{
						float num4 = -0.5f;
						result.Add(num4, textObject, null);
					}
					else
					{
						bool flag28 = fortification.Governor == null;
						if (flag28)
						{
							float num4 = -1.5f;
							result.Add(num4, textObject, null);
						}
						else
						{
							float num4 = -4f;
							result.Add(num4, textObject, null);
						}
					}
				}
			}
			return result;
		}
	}
}
