using System;
using Bannerlord.ButterLib.ObjectSystem.Extensions;
using MCM.Abstractions.Base.PerSave;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.Config;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountryManager;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountrySystem;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.data;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000073 RID: 115
	public class TKSettlementSecurityModel : DefaultSettlementSecurityModel
	{
		// Token: 0x0600028F RID: 655 RVA: 0x00025D98 File Offset: 0x00023F98
		public override ExplainedNumber CalculateSecurityChange(Town town, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.CalculateSecurityChange(town, includeDescriptions);
			bool flag = town.Governor != null;
			if (flag)
			{
				float num = 0f;
				SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.Benavolent, town.Governor, ref num, 2);
				bool flag2 = num > 0f;
				if (flag2)
				{
					HeroSpeciality heroSpecialityReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(town.Governor, SpecialityCollection.Benavolent);
					result.Add(num, new TextObject(string.Format("太守特性：{0}", heroSpecialityReadOnly.Speciality.Name), null), null);
				}
			}
			bool flag3 = town.Governor != null;
			if (flag3)
			{
				float theGovernorGovernanceValue = CountyManager.GetTheGovernorGovernanceValue(town.Governor);
				float settlementGovernanceDifficultyValue = CountyManager.GetSettlementGovernanceDifficultyValue(town);
				float num2 = theGovernorGovernanceValue - settlementGovernanceDifficultyValue;
				bool flag4 = num2 < 0f;
				if (flag4)
				{
					num2 = -1.25f;
					result.Add(num2, new TextObject("太守治理现状：民不聊生", null), null);
				}
				else
				{
					bool flag5 = num2 < 2000f;
					if (flag5)
					{
						num2 = -0.5f;
						result.Add(num2, new TextObject("太守治理现状：苟安一时", null), null);
					}
					else
					{
						bool flag6 = num2 < 4000f;
						if (flag6)
						{
							num2 = 0.25f;
							result.Add(num2, new TextObject("太守治理现状：政清人和", null), null);
						}
						else
						{
							bool flag7 = num2 < 7500f;
							if (flag7)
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
				num3 -= (float)town.OwnerClan.Tier;
				bool flag8 = town.OwnerClan != Clan.PlayerClan;
				if (flag8)
				{
					num3 = 0.5f;
				}
				result.Add(-num3, new TextObject("太守治理现状：无人治理", null), null);
			}
			bool flag9 = MBObjectBaseExtensions.HasFlag(town.Settlement.SettlementComponent, "is_security_countrysystem_bonus");
			if (flag9)
			{
				bool flag10 = town.Governor != null;
				if (flag10)
				{
					string countyTagForSettlement = CountyManager.GetCountyTagForSettlement(town.Settlement);
					float settlementSecurityValue = CountyManager.GetSettlementSecurityValue(countyTagForSettlement);
					string text = CountyManager.GetCountyBonus(countyTagForSettlement).BonusName.ToString();
					result.Add(settlementSecurityValue, new TextObject(text, null), null);
				}
				else
				{
					bool flag11 = town.OwnerClan != Clan.PlayerClan && PerSaveSettings<ThreeKingdomsCountrySystemMCMUISettings>.Instance.AiGovernor;
					if (flag11)
					{
						string countyTagForSettlement2 = CountyManager.GetCountyTagForSettlement(town.Settlement);
						float settlementSecurityValue2 = CountyManager.GetSettlementSecurityValue(countyTagForSettlement2);
						string text2 = CountyManager.GetCountyBonus(countyTagForSettlement2).BonusName.ToString();
						result.Add(settlementSecurityValue2, new TextObject(text2, null), null);
					}
				}
			}
			bool flag12 = town.Governor != null && town != null && CountrySystemData.HasHistoryCountyflags != null;
			if (flag12)
			{
				bool flag13 = false;
				foreach (string text3 in CountrySystemData.HasHistoryCountyflags)
				{
					foreach (string str in CountrySystemData.HistoryCountyflags)
					{
						foreach (HistoricalRegionCombination historicalRegionCombination in CountyManager._historicalCombinations.Values)
						{
							bool flag14 = text3 == str + historicalRegionCombination.CombinationId;
							if (flag14)
							{
								bool flag15 = MBObjectBaseExtensions.HasFlag(town, text3);
								if (flag15)
								{
									string text4 = historicalRegionCombination.CombinationName.ToString();
									float historySeettlementSecurityValue = CountyManager.GetHistorySeettlementSecurityValue(historicalRegionCombination);
									result.Add(historySeettlementSecurityValue, new TextObject(text4, null), null);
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
			bool flag18 = town != null && town.OwnerClan != null && town.OwnerClan.Culture.HasFeat(YiguCulturalFeats.QingzhouSecurityFeat);
			if (flag18)
			{
				result.AddFactor(YiguCulturalFeats.QingzhouSecurityFeat.EffectBonus, null);
			}
			return result;
		}
	}
}
