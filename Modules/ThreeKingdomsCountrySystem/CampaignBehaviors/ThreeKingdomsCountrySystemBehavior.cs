using System;
using System.Collections.Generic;
using Bannerlord.ButterLib.ObjectSystem.Extensions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountryManager;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountrySystem;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.data;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CampaignBehaviors
{
	// Token: 0x02000095 RID: 149
	public class ThreeKingdomsCountrySystemBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000362 RID: 866 RVA: 0x00038A7C File Offset: 0x00036C7C
		public override void RegisterEvents()
		{
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.OnSettlementOwnerChanged));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.OnTick));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.OnDailyTick));
			CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, new Action<Clan, Kingdom, Kingdom, ChangeKingdomAction.ChangeKingdomActionDetail, bool>(this.OnClanChangedKingdom));
			CampaignEvents.OnTroopRecruitedEvent.AddNonSerializedListener(this, new Action<Hero, Settlement, Hero, CharacterObject, int>(this.OnTroopRecruited));
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00038B34 File Offset: 0x00036D34
		private void OnTroopRecruited(Hero hero1, Settlement settlement, Hero hero2, CharacterObject @object, int arg5)
		{
			bool flag = ((hero1 != null) ? hero1.Clan.Kingdom : null) == null || settlement == null;
			if (!flag)
			{
				bool flag2 = hero1.Clan.Kingdom != settlement.OwnerClan.Kingdom;
				if (!flag2)
				{
					bool flag3 = MBObjectBaseExtensions.HasFlag(settlement.SettlementComponent, "is_spceialsoliders_countrysystem_bonus");
					if (flag3)
					{
						string countyTagForSettlement = CountyManager.GetCountyTagForSettlement(settlement);
						CountyBonus countyBonus = CountyManager.GetCountyBonus(countyTagForSettlement);
						Random random = new Random();
						int num = random.Next(1, 101);
						int num2 = 0;
						TroopRoster memberRoster = hero1.PartyBelongedTo.MemberRoster;
						CharacterObject characterObject = null;
						int num3 = 0;
						foreach (CountyEffect countyEffect in countyBonus.Effects)
						{
							bool flag4 = countyEffect.Type == EffectType.SpecialSoldiers;
							if (flag4)
							{
								string specialSoldiersId = countyEffect.SpecialSoldiersId;
								characterObject = CharacterObject.Find(specialSoldiersId);
								num3 = countyEffect.SpecialSoldiersNumbers;
							}
						}
						for (int i = 0; i < memberRoster.Count; i++)
						{
							TroopRosterElement elementCopyAtIndex = memberRoster.GetElementCopyAtIndex(i);
							bool flag5 = elementCopyAtIndex.Character == null;
							if (!flag5)
							{
								bool flag6 = elementCopyAtIndex.Character == characterObject;
								if (flag6)
								{
									num2++;
								}
							}
						}
						bool flag7 = settlement.IsTown || (settlement.IsCastle && settlement.Town.Governor != null && !settlement.IsVillage);
						if (flag7)
						{
							num -= 10;
						}
						else
						{
							num += 15;
						}
						bool flag8 = num2 < num3 && num <= 90;
						if (flag8)
						{
							GameSoldierUtil.AddHeroCountrySystemTroops(hero1.PartyBelongedTo, hero1, characterObject, num3, num2);
						}
					}
					bool flag9 = false;
					CountyBonus countyBonus2 = null;
					foreach (string str in CountrySystemData.HistoryCountyflags)
					{
						foreach (HistoricalRegionCombination historicalRegionCombination in CountyManager._historicalCombinations.Values)
						{
							bool flag10 = MBObjectBaseExtensions.HasFlag(settlement.SettlementComponent, str + historicalRegionCombination.CombinationId);
							if (flag10)
							{
								flag9 = true;
								countyBonus2 = historicalRegionCombination.SpecialBonus;
							}
						}
					}
					bool flag11 = flag9;
					if (flag11)
					{
						int num4 = MBRandom.RandomInt(1, 101);
						int num5 = 0;
						TroopRoster memberRoster2 = hero1.PartyBelongedTo.MemberRoster;
						CharacterObject characterObject2 = null;
						int num6 = 0;
						foreach (CountyEffect countyEffect2 in countyBonus2.Effects)
						{
							bool flag12 = countyEffect2.Type == EffectType.SpecialSoldiers;
							if (flag12)
							{
								string specialSoldiersId2 = countyEffect2.SpecialSoldiersId;
								characterObject2 = CharacterObject.Find(specialSoldiersId2);
								num6 = countyEffect2.SpecialSoldiersNumbers;
							}
						}
						for (int j = 0; j < memberRoster2.Count; j++)
						{
							TroopRosterElement elementCopyAtIndex2 = memberRoster2.GetElementCopyAtIndex(j);
							bool flag13 = elementCopyAtIndex2.Character == null;
							if (!flag13)
							{
								bool flag14 = elementCopyAtIndex2.Character == characterObject2;
								if (flag14)
								{
									num5++;
								}
							}
						}
						bool flag15 = settlement.IsTown || (settlement.IsCastle && settlement.Town.Governor != null && !settlement.IsVillage);
						if (flag15)
						{
							num4 -= 10;
						}
						else
						{
							num4 += 15;
						}
						bool flag16 = num5 < num6 && num4 <= 30;
						if (flag16)
						{
							GameSoldierUtil.AddHeroCountrySystemTroops(hero1.PartyBelongedTo, hero1, characterObject2, num6, num5);
						}
					}
				}
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00038F30 File Offset: 0x00037130
		private void OnClanChangedKingdom(Clan clan, Kingdom kingdom1, Kingdom kingdom2, ChangeKingdomAction.ChangeKingdomActionDetail detail, bool arg5)
		{
			MBReadOnlyList<Settlement> settlements = clan.Settlements;
			bool flag = settlements.Count == 0;
			if (!flag)
			{
				foreach (Settlement changedSettlement in settlements)
				{
					CountyManager.Instance.CheckCountyControlChanges(changedSettlement, kingdom2);
				}
			}
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00038FA0 File Offset: 0x000371A0
		private void OnDailyTick()
		{
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00038FA4 File Offset: 0x000371A4
		private void OnTick(float obj)
		{
			bool flag = this._flag;
			if (flag)
			{
				this._flag = false;
				foreach (Settlement changedSettlement in Settlement.All)
				{
					CountyManager.Instance.CheckCountyControlChanges(changedSettlement, null);
				}
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00039014 File Offset: 0x00037214
		private void OnSettlementOwnerChanged(Settlement settlement, bool arg2, Hero hero1, Hero hero2, Hero hero3, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			CountyManager.Instance.CheckCountyControlChanges(settlement, null);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00039024 File Offset: 0x00037224
		private void OnGameLoaded(CampaignGameStarter starter)
		{
			CountyManager.Instance.Initialize();
			this._flag = true;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00039039 File Offset: 0x00037239
		private void OnNewGameCreated(CampaignGameStarter starter)
		{
			CountyManager.Instance.Initialize();
			this._flag = true;
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00039050 File Offset: 0x00037250
		public static void ApplyCountyBonus(CountyBonus bonus)
		{
			List<Settlement> settlementsByCounty = CountyManager.GetSettlementsByCounty(bonus.CountyTag);
			bool flag = settlementsByCounty == null;
			if (!flag)
			{
				foreach (CountyEffect countyEffect in bonus.Effects)
				{
					switch (countyEffect.Type)
					{
					case EffectType.TaxIncome:
						foreach (Settlement settlement in settlementsByCounty)
						{
							bool flag2 = settlement.OwnerClan.Kingdom == null || settlement.IsVillage;
							if (!flag2)
							{
								MBObjectBaseExtensions.SetFlag(settlement.SettlementComponent, "is_taxincome_countrysystem_bonus");
							}
						}
						break;
					case EffectType.FoodProduction:
						foreach (Settlement settlement2 in settlementsByCounty)
						{
							bool flag3 = settlement2.OwnerClan.Kingdom == null || settlement2.IsVillage;
							if (!flag3)
							{
								MBObjectBaseExtensions.SetFlag(settlement2.SettlementComponent, "is_food_countrysystem_bonus");
							}
						}
						break;
					case EffectType.Loyalty:
						foreach (Settlement settlement3 in settlementsByCounty)
						{
							bool flag4 = settlement3.OwnerClan.Kingdom == null || settlement3.IsVillage;
							if (!flag4)
							{
								MBObjectBaseExtensions.SetFlag(settlement3.SettlementComponent, "is_loyalty_countrysystem_bonus");
							}
						}
						break;
					case EffectType.Prosperity:
						foreach (Settlement settlement4 in settlementsByCounty)
						{
							bool flag5 = settlement4.OwnerClan.Kingdom == null || settlement4.IsVillage;
							if (!flag5)
							{
								MBObjectBaseExtensions.SetFlag(settlement4.SettlementComponent, "is_prosperity_countrysystem_bonus");
							}
						}
						break;
					case EffectType.TariffIncome:
						foreach (Settlement settlement5 in settlementsByCounty)
						{
							bool flag6 = settlement5.OwnerClan.Kingdom == null || settlement5.IsVillage;
							if (!flag6)
							{
								MBObjectBaseExtensions.SetFlag(settlement5.SettlementComponent, "is_tariffIncome_countrysystem_bonus");
							}
						}
						break;
					case EffectType.Security:
						foreach (Settlement settlement6 in settlementsByCounty)
						{
							bool flag7 = settlement6.OwnerClan.Kingdom == null || settlement6.IsVillage;
							if (!flag7)
							{
								MBObjectBaseExtensions.SetFlag(settlement6.SettlementComponent, "is_security_countrysystem_bonus");
							}
						}
						break;
					case EffectType.SpecialSoldiers:
						foreach (Settlement settlement7 in settlementsByCounty)
						{
							bool flag8 = settlement7.OwnerClan.Kingdom == null;
							if (!flag8)
							{
								MBObjectBaseExtensions.SetFlag(settlement7.SettlementComponent, "is_spceialsoliders_countrysystem_bonus");
							}
						}
						break;
					case EffectType.Infulence:
						foreach (Settlement settlement8 in settlementsByCounty)
						{
							bool flag9 = settlement8.OwnerClan.Kingdom == null || settlement8.IsVillage;
							if (!flag9)
							{
								MBObjectBaseExtensions.SetFlag(settlement8.SettlementComponent, "is_influence_countrysystem_bonus");
							}
						}
						break;
					case EffectType.VillageProduction:
						foreach (Settlement settlement9 in settlementsByCounty)
						{
							bool flag10 = settlement9.OwnerClan.Kingdom == null || !settlement9.IsVillage;
							if (!flag10)
							{
								MBObjectBaseExtensions.SetFlag(settlement9.SettlementComponent, "is_villageproduction_countrysystem_bonus");
							}
						}
						break;
					}
				}
			}
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00039578 File Offset: 0x00037778
		public static void ApplyHistoryCountyBonus(string combinationId, CountyBonus bonus, List<string> requiredCounties)
		{
			bool flag = requiredCounties == null;
			if (!flag)
			{
				foreach (string countyTag in requiredCounties)
				{
					List<Settlement> settlementsByCounty = CountyManager.GetSettlementsByCounty(countyTag);
					bool flag2 = settlementsByCounty == null;
					if (flag2)
					{
						break;
					}
					foreach (CountyEffect countyEffect in bonus.Effects)
					{
						switch (countyEffect.Type)
						{
						case EffectType.TaxIncome:
							foreach (Settlement settlement in settlementsByCounty)
							{
								bool flag3 = settlement.OwnerClan.Kingdom == null || settlement.IsVillage;
								if (!flag3)
								{
									MBObjectBaseExtensions.SetFlag(settlement.SettlementComponent, "is_taxincome_countrysystem_bonus" + combinationId);
									string item = "is_taxincome_countrysystem_bonus" + combinationId;
									CountrySystemData.HasHistoryCountyflags.Add(item);
								}
							}
							break;
						case EffectType.FoodProduction:
							foreach (Settlement settlement2 in settlementsByCounty)
							{
								bool flag4 = settlement2.OwnerClan.Kingdom == null || settlement2.IsVillage;
								if (!flag4)
								{
									MBObjectBaseExtensions.SetFlag(settlement2.SettlementComponent, "is_food_countrysystem_bonus" + combinationId);
									string item2 = "is_food_countrysystem_bonus" + combinationId;
									CountrySystemData.HasHistoryCountyflags.Add(item2);
								}
							}
							break;
						case EffectType.Loyalty:
							foreach (Settlement settlement3 in settlementsByCounty)
							{
								bool flag5 = settlement3.OwnerClan.Kingdom == null || settlement3.IsVillage;
								if (!flag5)
								{
									MBObjectBaseExtensions.SetFlag(settlement3.SettlementComponent, "is_loyalty_countrysystem_bonus" + combinationId);
									string item3 = "is_loyalty_countrysystem_bonus" + combinationId;
									CountrySystemData.HasHistoryCountyflags.Add(item3);
								}
							}
							break;
						case EffectType.Prosperity:
							foreach (Settlement settlement4 in settlementsByCounty)
							{
								bool flag6 = settlement4.OwnerClan.Kingdom == null || settlement4.IsVillage;
								if (!flag6)
								{
									MBObjectBaseExtensions.SetFlag(settlement4.SettlementComponent, "is_prosperity_countrysystem_bonus" + combinationId);
									string item4 = "is_prosperity_countrysystem_bonus" + combinationId;
									CountrySystemData.HasHistoryCountyflags.Add(item4);
								}
							}
							break;
						case EffectType.TariffIncome:
							foreach (Settlement settlement5 in settlementsByCounty)
							{
								bool flag7 = settlement5.OwnerClan.Kingdom == null || settlement5.IsVillage;
								if (!flag7)
								{
									MBObjectBaseExtensions.SetFlag(settlement5.SettlementComponent, "is_tariffIncome_countrysystem_bonus" + combinationId);
									string item5 = "is_tariffIncome_countrysystem_bonus" + combinationId;
									CountrySystemData.HasHistoryCountyflags.Add(item5);
								}
							}
							break;
						case EffectType.Security:
							foreach (Settlement settlement6 in settlementsByCounty)
							{
								bool flag8 = settlement6.OwnerClan.Kingdom == null || settlement6.IsVillage;
								if (!flag8)
								{
									MBObjectBaseExtensions.SetFlag(settlement6.SettlementComponent, "is_security_countrysystem_bonus" + combinationId);
									string item6 = "is_security_countrysystem_bonus" + combinationId;
									CountrySystemData.HasHistoryCountyflags.Add(item6);
								}
							}
							break;
						case EffectType.SpecialSoldiers:
							foreach (Settlement settlement7 in settlementsByCounty)
							{
								bool flag9 = settlement7.OwnerClan.Kingdom == null;
								if (!flag9)
								{
									MBObjectBaseExtensions.SetFlag(settlement7.SettlementComponent, "is_spceialsoliders_countrysystem_bonus" + combinationId);
									string item7 = "is_spceialsoliders_countrysystem_bonus" + combinationId;
									CountrySystemData.HasHistoryCountyflags.Add(item7);
								}
							}
							break;
						case EffectType.Infulence:
							foreach (Settlement settlement8 in settlementsByCounty)
							{
								bool flag10 = settlement8.OwnerClan.Kingdom == null || settlement8.IsVillage;
								if (!flag10)
								{
									MBObjectBaseExtensions.SetFlag(settlement8.SettlementComponent, "is_influence_countrysystem_bonus" + combinationId);
									string item8 = "is_influence_countrysystem_bonus" + combinationId;
									CountrySystemData.HasHistoryCountyflags.Add(item8);
								}
							}
							break;
						case EffectType.VillageProduction:
							foreach (Settlement settlement9 in settlementsByCounty)
							{
								bool flag11 = settlement9.OwnerClan.Kingdom == null || !settlement9.IsVillage;
								if (!flag11)
								{
									MBObjectBaseExtensions.SetFlag(settlement9.SettlementComponent, "is_villageproduction_countrysystem_bonus" + combinationId);
									string item9 = "is_villageproduction_countrysystem_bonus" + combinationId;
									CountrySystemData.HasHistoryCountyflags.Add(item9);
								}
							}
							break;
						}
					}
				}
			}
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00039C1C File Offset: 0x00037E1C
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x04000181 RID: 385
		private bool _flag = true;
	}
}
