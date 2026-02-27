using System;
using Bannerlord.ButterLib.ObjectSystem.Extensions;
using Helpers;
using MCM.Abstractions.Base.PerSave;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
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
	// Token: 0x02000077 RID: 119
	public class TKVillageProductionCalculatorModel : DefaultVillageProductionCalculatorModel
	{
		// Token: 0x0600029F RID: 671 RVA: 0x00027490 File Offset: 0x00025690
		public override float CalculateDailyProductionAmount(Village village, ItemObject item)
		{
			float result;
			try
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(0f, false, null);
				bool flag = village.VillageState == 0;
				if (flag)
				{
					foreach (ValueTuple<ItemObject, float> valueTuple in village.VillageType.Productions)
					{
						ItemObject item2 = valueTuple.Item1;
						float num = valueTuple.Item2;
						bool flag2 = item2 == item;
						if (flag2)
						{
							bool flag3 = village.Bound != null;
							if (flag3)
							{
								float num2 = (float)(village.GetHearthLevel() + 1) * 0.5f;
								bool flag4 = item.IsMountable && item.Tier == 1 && PerkHelper.GetPerkValueForTown(DefaultPerks.Riding.Shepherd, village.Bound.Town) && MBRandom.RandomFloat < DefaultPerks.Riding.Shepherd.SecondaryBonus;
								if (flag4)
								{
									num += 1f;
								}
								explainedNumber.Add(num * num2, null, null);
								bool flag5 = item.ItemCategory == DefaultItemCategories.Grain || item.ItemCategory == DefaultItemCategories.Olives || item.ItemCategory == DefaultItemCategories.Fish || item.ItemCategory == DefaultItemCategories.DateFruit;
								if (flag5)
								{
									PerkHelper.AddPerkBonusForTown(DefaultPerks.Trade.GranaryAccountant, village.Bound.Town, ref explainedNumber);
								}
								else
								{
									bool flag6 = item.ItemCategory == DefaultItemCategories.Clay || item.ItemCategory == DefaultItemCategories.Iron || item.ItemCategory == DefaultItemCategories.Cotton || item.ItemCategory == DefaultItemCategories.Silver;
									if (flag6)
									{
										PerkHelper.AddPerkBonusForTown(DefaultPerks.Trade.TradeyardForeman, village.Bound.Town, ref explainedNumber);
									}
								}
								bool isTradeGood = item.IsTradeGood;
								if (isTradeGood)
								{
									PerkHelper.AddPerkBonusForTown(DefaultPerks.Athletics.Steady, village.Bound.Town, ref explainedNumber);
								}
								bool isAnimal = item.IsAnimal;
								if (isAnimal)
								{
									PerkHelper.AddPerkBonusForTown(DefaultPerks.Medicine.PerfectHealth, village.Bound.Town, ref explainedNumber);
								}
								PerkHelper.AddPerkBonusForTown(DefaultPerks.Riding.Breeder, village.Bound.Town, ref explainedNumber);
							}
							bool flag7 = village.Settlement.OwnerClan.Culture.HasFeat(DefaultCulturalFeats.KhuzaitAnimalProductionFeat) && (item.ItemCategory == DefaultItemCategories.Sheep || item.ItemCategory == DefaultItemCategories.Cow || item.ItemCategory == DefaultItemCategories.WarHorse || item.ItemCategory == DefaultItemCategories.Horse || item.ItemCategory == DefaultItemCategories.PackAnimal);
							if (flag7)
							{
								explainedNumber.AddFactor(DefaultCulturalFeats.KhuzaitAnimalProductionFeat.EffectBonus, GameTexts.FindText("str_culture", null));
							}
							bool flag8 = village.Settlement.OwnerClan.Culture.HasFeat(YiguCulturalFeats.YangzhouVillageProductionFeat);
							if (flag8)
							{
								string stringId = item.StringId;
								string a = stringId;
								if (a == "grain" || a == "fish" || a == "cotton" || a == "olives")
								{
									explainedNumber.AddFactor(YiguCulturalFeats.YangzhouVillageProductionFeat.EffectBonus, GameTexts.FindText("str_culture", null));
								}
							}
							bool flag9 = village.Settlement.OwnerClan.Culture.HasFeat(YiguCulturalFeats.YanzhouVillageProductionFeat);
							if (flag9)
							{
								string stringId2 = item.StringId;
								string a2 = stringId2;
								if (a2 == "grain" || a2 == "fish" || a2 == "iron" || a2 == "clay")
								{
									explainedNumber.AddFactor(YiguCulturalFeats.YanzhouVillageProductionFeat.EffectBonus, GameTexts.FindText("str_culture", null));
								}
							}
							bool flag10 = village.Settlement.OwnerClan.Culture.HasFeat(YiguCulturalFeats.YongliangAnimalProductionFeat);
							if (flag10)
							{
								bool flag11 = item.ItemCategory == DefaultItemCategories.Sheep || item.ItemCategory == DefaultItemCategories.Cow || item.ItemCategory == DefaultItemCategories.WarHorse || item.ItemCategory == DefaultItemCategories.Horse || item.ItemCategory == DefaultItemCategories.PackAnimal;
								if (flag11)
								{
									explainedNumber.AddFactor(YiguCulturalFeats.YongliangAnimalProductionFeat.EffectBonus, GameTexts.FindText("str_culture", null));
								}
								break;
							}
							bool flag12 = village.Settlement.OwnerClan.Culture.HasFeat(YiguCulturalFeats.JiaozhouVillageProductionFeat);
							if (flag12)
							{
								string stringId3 = item.StringId;
								string a3 = stringId3;
								if (a3 == "grain" || a3 == "fish" || a3 == "iron" || a3 == "clay")
								{
									explainedNumber.AddFactor(YiguCulturalFeats.JiaozhouVillageProductionFeat.EffectBonus, GameTexts.FindText("str_culture", null));
								}
							}
							bool flag13 = village.Settlement.OwnerClan.Culture.HasFeat(YiguCulturalFeats.BingzhouVillageProductionFeat);
							if (flag13)
							{
								ItemObject.ItemTypeEnum type = item.Type;
								ItemObject.ItemTypeEnum itemTypeEnum = type;
								if (itemTypeEnum == 1)
								{
									explainedNumber.AddFactor(YiguCulturalFeats.BingzhouVillageProductionFeat.EffectBonus, GameTexts.FindText("str_culture", null));
								}
								string stringId4 = item.StringId;
								string a4 = stringId4;
								if (a4 == "fur")
								{
									explainedNumber.AddFactor(YiguCulturalFeats.BingzhouVillageProductionFeat.EffectBonus, GameTexts.FindText("str_culture", null));
								}
							}
							bool flag14 = village.Bound.Town.Governor != null && MBObjectBaseExtensions.HasFlag(village.Settlement.SettlementComponent, "is_villageproduction_countrysystem_bonus");
							if (flag14)
							{
								bool flag15 = village.Bound.Town.Governor != null;
								if (flag15)
								{
									string countyTagForSettlement = CountyManager.GetCountyTagForSettlement(village.Settlement);
									string text = CountyManager.GetCountyBonus(countyTagForSettlement).BonusName.ToString();
									float villageProductionValue = CountyManager.GetVillageProductionValue(countyTagForSettlement);
									string stringId5 = item.StringId;
									string a5 = stringId5;
									if (a5 == "grain" || a5 == "fish" || a5 == "iron" || a5 == "clay" || a5 == "cotton" || a5 == "olives")
									{
										explainedNumber.AddFactor(villageProductionValue, new TextObject(text, null));
									}
									bool flag16 = item.ItemCategory == DefaultItemCategories.Sheep || item.ItemCategory == DefaultItemCategories.Cow || item.ItemCategory == DefaultItemCategories.WarHorse || item.ItemCategory == DefaultItemCategories.Horse || item.ItemCategory == DefaultItemCategories.PackAnimal;
									if (flag16)
									{
										explainedNumber.AddFactor(villageProductionValue, new TextObject(text, null));
									}
									break;
								}
								bool flag17 = village.Bound.Town.OwnerClan != Clan.PlayerClan && PerSaveSettings<ThreeKingdomsCountrySystemMCMUISettings>.Instance.AiGovernor;
								if (flag17)
								{
									string countyTagForSettlement2 = CountyManager.GetCountyTagForSettlement(village.Settlement);
									string text2 = CountyManager.GetCountyBonus(countyTagForSettlement2).BonusName.ToString();
									float villageProductionValue2 = CountyManager.GetVillageProductionValue(countyTagForSettlement2);
									string stringId6 = item.StringId;
									string a6 = stringId6;
									if (a6 == "grain" || a6 == "fish" || a6 == "iron" || a6 == "clay" || a6 == "cotton" || a6 == "olives")
									{
										explainedNumber.AddFactor(villageProductionValue2, new TextObject(text2, null));
									}
									bool flag18 = item.ItemCategory == DefaultItemCategories.Sheep || item.ItemCategory == DefaultItemCategories.Cow || item.ItemCategory == DefaultItemCategories.WarHorse || item.ItemCategory == DefaultItemCategories.Horse || item.ItemCategory == DefaultItemCategories.PackAnimal;
									if (flag18)
									{
										explainedNumber.AddFactor(villageProductionValue2, new TextObject(text2, null));
									}
									break;
								}
							}
							bool flag19 = village.Bound.Town.Governor != null && village != null && CountrySystemData.HasHistoryCountyflags != null;
							if (flag19)
							{
								bool flag20 = false;
								foreach (string text3 in CountrySystemData.HasHistoryCountyflags)
								{
									foreach (string str in CountrySystemData.HistoryCountyflags)
									{
										foreach (HistoricalRegionCombination historicalRegionCombination in CountyManager._historicalCombinations.Values)
										{
											bool flag21 = text3 == str + historicalRegionCombination.CombinationId;
											if (flag21)
											{
												bool flag22 = MBObjectBaseExtensions.HasFlag(village.Settlement.SettlementComponent, text3);
												if (flag22)
												{
													string text4 = historicalRegionCombination.CombinationName.ToString();
													float historyVillageProductionValue = CountyManager.GetHistoryVillageProductionValue(historicalRegionCombination);
													string stringId7 = item.StringId;
													string a7 = stringId7;
													if (a7 == "grain" || a7 == "fish" || a7 == "iron" || a7 == "clay" || a7 == "cotton" || a7 == "olives")
													{
														explainedNumber.AddFactor(historyVillageProductionValue, new TextObject(text4, null));
													}
													bool flag23 = item.ItemCategory == DefaultItemCategories.Sheep || item.ItemCategory == DefaultItemCategories.Cow || item.ItemCategory == DefaultItemCategories.WarHorse || item.ItemCategory == DefaultItemCategories.Horse || item.ItemCategory == DefaultItemCategories.PackAnimal;
													if (flag23)
													{
														explainedNumber.AddFactor(historyVillageProductionValue, new TextObject(text4, null));
													}
													flag20 = true;
													break;
												}
											}
										}
										bool flag24 = flag20;
										if (flag24)
										{
											break;
										}
									}
									bool flag25 = flag20;
									if (flag25)
									{
										break;
									}
								}
							}
							bool flag26 = village.Bound != null && village.Bound.Town.Governor != null;
							if (flag26)
							{
								float theGovernorGovernanceValue = CountyManager.GetTheGovernorGovernanceValue(village.Bound.Town.Governor);
								float settlementGovernanceDifficultyValue = CountyManager.GetSettlementGovernanceDifficultyValue(village.Bound.Town);
								float num3 = theGovernorGovernanceValue - settlementGovernanceDifficultyValue;
								bool flag27 = num3 < 0f;
								if (flag27)
								{
									num3 = -0.15f;
									explainedNumber.Add(num3, new TextObject("太守治理现状：民不聊生", null), null);
								}
								else
								{
									bool flag28 = num3 < 500f;
									if (flag28)
									{
										num3 = -0.05f;
										explainedNumber.Add(num3, new TextObject("太守治理现状：苟安一时", null), null);
									}
									else
									{
										bool flag29 = num3 < 1000f;
										if (flag29)
										{
											num3 = 0.01f;
											explainedNumber.Add(num3, new TextObject("太守治理现状：政清人和", null), null);
										}
										else
										{
											bool flag30 = num3 < 2500f;
											if (flag30)
											{
												num3 = 0.05f;
												explainedNumber.Add(num3, new TextObject("太守治理现状：百废俱兴", null), null);
											}
											else
											{
												bool flag31 = num3 < 4500f;
												if (flag31)
												{
													num3 = 0.1f;
													explainedNumber.Add(num3, new TextObject("太守治理现状：政通人和", null), null);
												}
											}
										}
									}
								}
							}
							else
							{
								float num4 = 7f;
								num4 -= (float)village.Bound.Town.OwnerClan.Tier;
								bool flag32 = village.Bound.Town.OwnerClan != Clan.PlayerClan;
								if (flag32)
								{
									num4 = 0.05f;
								}
								num4 /= 10f;
								explainedNumber.Add(-num4, new TextObject("太守治理现状：无人治理", null), null);
							}
						}
					}
				}
				result = explainedNumber.ResultNumber * 1.2f;
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
				result = base.CalculateDailyProductionAmount(village, item);
			}
			return result;
		}
	}
}
