using System;
using Bannerlord.ButterLib.ObjectSystem.Extensions;
using MCM.Abstractions.Base.PerSave;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.Config;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountryManager;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountrySystem;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.data;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x0200006E RID: 110
	public class TKSettlementFoodModel : DefaultSettlementFoodModel
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00023C5D File Offset: 0x00021E5D
		public override int FoodStocksUpperLimit
		{
			get
			{
				return 300;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00023C64 File Offset: 0x00021E64
		public override int NumberOfProsperityToEatOneFood
		{
			get
			{
				return 90;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00023C68 File Offset: 0x00021E68
		public override int NumberOfMenOnGarrisonToEatOneFood
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000278 RID: 632 RVA: 0x00023C6C File Offset: 0x00021E6C
		public override int CastleFoodStockUpperLimitBonus
		{
			get
			{
				return 500;
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00023C74 File Offset: 0x00021E74
		public override ExplainedNumber CalculateTownFoodStocksChange(Town town, bool includeMarketStocks = true, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.CalculateTownFoodStocksChange(town, includeMarketStocks, includeDescriptions);
			bool flag = town.Governor != null;
			if (flag)
			{
				float num = 0f;
				SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.Benavolent, town.Governor, ref num, 1);
				bool flag2 = num > 0f;
				if (flag2)
				{
					HeroSpeciality heroSpecialityReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(town.Governor, SpecialityCollection.Benavolent);
					result.Add(num, new TextObject(string.Format("太守特性：{0}", heroSpecialityReadOnly.Speciality.Name), null), null);
				}
			}
			bool flag3 = MBObjectBaseExtensions.HasFlag(town.Settlement.SettlementComponent, "is_food_countrysystem_bonus");
			if (flag3)
			{
				bool flag4 = town.Governor != null;
				if (flag4)
				{
					string countyTagForSettlement = CountyManager.GetCountyTagForSettlement(town.Settlement);
					float settlementFoodValue = CountyManager.GetSettlementFoodValue(countyTagForSettlement);
					string text = CountyManager.GetCountyBonus(countyTagForSettlement).BonusName.ToString();
					result.Add(settlementFoodValue, new TextObject(text, null), null);
				}
				else
				{
					bool flag5 = town.OwnerClan != Clan.PlayerClan && PerSaveSettings<ThreeKingdomsCountrySystemMCMUISettings>.Instance.AiGovernor;
					if (flag5)
					{
						string countyTagForSettlement2 = CountyManager.GetCountyTagForSettlement(town.Settlement);
						float settlementFoodValue2 = CountyManager.GetSettlementFoodValue(countyTagForSettlement2);
						string text2 = CountyManager.GetCountyBonus(countyTagForSettlement2).BonusName.ToString();
						result.Add(settlementFoodValue2, new TextObject(text2, null), null);
					}
				}
			}
			bool flag6 = town.Governor != null && town != null && CountrySystemData.HasHistoryCountyflags != null;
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
								bool flag9 = MBObjectBaseExtensions.HasFlag(town, text3);
								if (flag9)
								{
									string text4 = historicalRegionCombination.CombinationName.ToString();
									float historySeettlementFoodValue = CountyManager.GetHistorySeettlementFoodValue(historicalRegionCombination);
									result.Add(historySeettlementFoodValue, new TextObject(text4, null), null);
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
			bool flag12 = town.IsCastle && !town.IsUnderSiege;
			if (flag12)
			{
				foreach (Village village in Village.All)
				{
					bool flag13 = village != null && village.VillageState == null && village.Bound == town.Settlement;
					if (flag13)
					{
						int num2 = (village.GetHearthLevel() + 2) * 6;
						result.Add((float)num2, village.Name, null);
					}
				}
			}
			bool flag14 = town.Governor != null;
			if (flag14)
			{
				float theGovernorGovernanceValue = CountyManager.GetTheGovernorGovernanceValue(town.Governor);
				float settlementGovernanceDifficultyValue = CountyManager.GetSettlementGovernanceDifficultyValue(town);
				float num3 = theGovernorGovernanceValue - settlementGovernanceDifficultyValue;
				bool flag15 = num3 < 0f;
				if (flag15)
				{
					num3 = -30f;
					bool isCastle = town.IsCastle;
					if (isCastle)
					{
						num3 = -5f;
					}
					result.Add(num3, new TextObject("太守治理现状：民不聊生", null), null);
				}
				else
				{
					bool flag16 = num3 < 2000f;
					if (flag16)
					{
						num3 = -15f;
						bool isCastle2 = town.IsCastle;
						if (isCastle2)
						{
							num3 = -2.5f;
						}
						result.Add(num3, new TextObject("太守治理现状：苟安一时", null), null);
					}
					else
					{
						bool flag17 = num3 < 4000f;
						if (flag17)
						{
							num3 = 5f;
							bool isCastle3 = town.IsCastle;
							if (isCastle3)
							{
								num3 = 10f;
							}
							result.Add(num3, new TextObject("太守治理现状：政清人和", null), null);
						}
						else
						{
							bool flag18 = num3 < 7500f;
							if (flag18)
							{
								num3 = 10f;
								bool isCastle4 = town.IsCastle;
								if (isCastle4)
								{
									num3 = 15f;
								}
								result.Add(num3, new TextObject("太守治理现状：百废俱兴", null), null);
							}
							else
							{
								num3 = 30f;
								bool isCastle5 = town.IsCastle;
								if (isCastle5)
								{
									num3 = 25f;
								}
								result.Add(num3, new TextObject("太守治理现状：政通人和", null), null);
							}
						}
					}
				}
			}
			else
			{
				float num4 = 100f;
				num4 -= (float)town.OwnerClan.Tier;
				bool flag19 = town.OwnerClan != Clan.PlayerClan;
				if (flag19)
				{
					num4 = 10f;
				}
				result.Add(-num4, new TextObject("太守治理现状：无人治理", null), null);
			}
			bool flag20 = !town.IsUnderSiege;
			if (flag20)
			{
				this.RemoveGarrisonConsumption(town, ref result, includeDescriptions);
			}
			return result;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00024204 File Offset: 0x00022404
		private void RemoveGarrisonConsumption(Town town, ref ExplainedNumber result, bool includeDescriptions)
		{
			MobileParty garrisonParty = town.GarrisonParty;
			bool flag = garrisonParty != null;
			if (flag)
			{
				int numberOfAllMembers = garrisonParty.Party.NumberOfAllMembers;
				float num = (float)numberOfAllMembers / (float)this.NumberOfMenOnGarrisonToEatOneFood;
				result.Add(num, new TextObject("{=jlgjLDo7}Garrison", null), null);
			}
		}
	}
}
