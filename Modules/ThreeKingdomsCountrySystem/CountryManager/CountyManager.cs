using System;
using System.Collections.Generic;
using System.Linq;
using Bannerlord.ButterLib.ObjectSystem.Extensions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountrySystem;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.data;
using YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.SystemComponet;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.ThreeKingdomsCountrySystem.CountryManager
{
	// Token: 0x02000092 RID: 146
	public class CountyManager
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00035D3C File Offset: 0x00033F3C
		public static CountyManager Instance
		{
			get
			{
				CountyManager result;
				if ((result = CountyManager._instance) == null)
				{
					result = (CountyManager._instance = new CountyManager());
				}
				return result;
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00035D52 File Offset: 0x00033F52
		private CountyManager()
		{
			CountrySystemData.InitializeCountyNameMap();
			CountrySystemData.InitializeCountyBonuses();
			CountrySystemData.InitializeHistoricalCombinations();
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00035D7C File Offset: 0x00033F7C
		public void Initialize()
		{
			CountyManager._countySettlementsMap.Clear();
			CountyManager._allCountyTags.Clear();
			foreach (Settlement settlement in Settlement.All)
			{
				PoliticalZoningComponent orCreateCountyComponent = this.GetOrCreateCountyComponent(settlement);
				bool flag = !orCreateCountyComponent.IsValid;
				if (!flag)
				{
					this.AddSettlementToCountyMap(settlement, orCreateCountyComponent.CountyTag);
					bool flag2 = !CountyManager._allCountyTags.Contains(orCreateCountyComponent.CountyTag);
					if (flag2)
					{
						CountyManager._allCountyTags.Add(orCreateCountyComponent.CountyTag);
					}
				}
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00035E34 File Offset: 0x00034034
		private PoliticalZoningComponent GetOrCreateCountyComponent(Settlement settlement)
		{
			return new PoliticalZoningComponent(settlement);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00035E50 File Offset: 0x00034050
		private void AddSettlementToCountyMap(Settlement settlement, string countyTag)
		{
			bool flag = !CountyManager._countySettlementsMap.ContainsKey(countyTag);
			if (flag)
			{
				CountyManager._countySettlementsMap[countyTag] = new List<Settlement>();
			}
			bool flag2 = !CountyManager._countySettlementsMap[countyTag].Contains(settlement);
			if (flag2)
			{
				CountyManager._countySettlementsMap[countyTag].Add(settlement);
			}
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00035EB0 File Offset: 0x000340B0
		public static List<Settlement> GetSettlementsByCounty(string countyTag)
		{
			List<Settlement> collection;
			return CountyManager._countySettlementsMap.TryGetValue(countyTag.ToLower(), out collection) ? new List<Settlement>(collection) : new List<Settlement>();
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00035EE4 File Offset: 0x000340E4
		public List<Settlement> GetCitiesByCounty(string countyTag)
		{
			List<Settlement> settlementsByCounty = CountyManager.GetSettlementsByCounty(countyTag);
			return settlementsByCounty.FindAll((Settlement s) => s.IsTown);
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00035F24 File Offset: 0x00034124
		public List<Settlement> GetCastlesByCounty(string countyTag)
		{
			List<Settlement> settlementsByCounty = CountyManager.GetSettlementsByCounty(countyTag);
			return settlementsByCounty.FindAll((Settlement s) => s.IsCastle);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00035F64 File Offset: 0x00034164
		public static List<string> GetAllCountyTags()
		{
			return new List<string>(CountyManager._allCountyTags);
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00035F80 File Offset: 0x00034180
		public bool DoesFactionControlCounty(IFaction faction, string countyTag, HistoricalRegionCombination combination)
		{
			List<Settlement> settlementsByCounty = CountyManager.GetSettlementsByCounty(countyTag);
			bool flag = settlementsByCounty.Count == 0;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				foreach (Settlement settlement in settlementsByCounty)
				{
					Clan ownerClan = settlement.OwnerClan;
					bool flag2 = ((ownerClan != null) ? ownerClan.Kingdom : null) != faction;
					if (flag2)
					{
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00036010 File Offset: 0x00034210
		public static string GetCountyTagForSettlement(Settlement settlement)
		{
			PoliticalZoningComponent politicalZoningComponent = new PoliticalZoningComponent(settlement);
			return politicalZoningComponent.CountyTag;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00036034 File Offset: 0x00034234
		public TextObject GetCountyName(string countyTag)
		{
			TextObject textObject;
			bool flag = CountyManager._countyNameMap.TryGetValue(countyTag.ToLower(), out textObject);
			TextObject result;
			if (flag)
			{
				result = textObject;
			}
			else
			{
				result = new TextObject("{=county_unknown}" + countyTag, null);
			}
			return result;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00036074 File Offset: 0x00034274
		public static CountyBonus GetCountyBonus(string countyTag)
		{
			CountyBonus countyBonus;
			bool flag = CountyManager._countyBonuses.TryGetValue(countyTag.ToLower(), out countyBonus);
			CountyBonus result;
			if (flag)
			{
				result = countyBonus;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000360A4 File Offset: 0x000342A4
		public void CheckCountyControlChanges(Settlement changedSettlement, Kingdom kingdom2)
		{
			string countyTagForSettlement = CountyManager.GetCountyTagForSettlement(changedSettlement);
			bool flag = countyTagForSettlement == "unknown" || countyTagForSettlement == "invalid";
			bool flag2 = flag;
			if (!flag2)
			{
				bool flag3 = changedSettlement.OwnerClan.Kingdom == null && kingdom2 == null;
				if (flag3)
				{
					FactionBonusTracker instance = FactionBonusTracker.Instance;
					foreach (Settlement settlement in CountyManager.GetSettlementsByCounty(countyTagForSettlement))
					{
						bool flag4 = MBObjectBaseExtensions.HasFlag(settlement.SettlementComponent, "is_food_countrysystem_bonus");
						if (flag4)
						{
							MBObjectBaseExtensions.RemoveFlag(settlement.SettlementComponent, "is_food_countrysystem_bonus");
						}
						bool flag5 = MBObjectBaseExtensions.HasFlag(settlement.SettlementComponent, "is_influence_countrysystem_bonus");
						if (flag5)
						{
							MBObjectBaseExtensions.RemoveFlag(settlement.SettlementComponent, "is_influence_countrysystem_bonus");
						}
						bool flag6 = MBObjectBaseExtensions.HasFlag(settlement.SettlementComponent, "is_loyalty_countrysystem_bonus");
						if (flag6)
						{
							MBObjectBaseExtensions.RemoveFlag(settlement.SettlementComponent, "is_loyalty_countrysystem_bonus");
						}
						bool flag7 = MBObjectBaseExtensions.HasFlag(settlement.SettlementComponent, "is_prosperity_countrysystem_bonus");
						if (flag7)
						{
							MBObjectBaseExtensions.RemoveFlag(settlement.SettlementComponent, "is_prosperity_countrysystem_bonus");
						}
						bool flag8 = MBObjectBaseExtensions.HasFlag(settlement.SettlementComponent, "is_taxincome_countrysystem_bonus");
						if (flag8)
						{
							MBObjectBaseExtensions.RemoveFlag(settlement.SettlementComponent, "is_taxincome_countrysystem_bonus");
						}
						bool flag9 = MBObjectBaseExtensions.HasFlag(settlement.SettlementComponent, "is_tariffIncome_countrysystem_bonus");
						if (flag9)
						{
							MBObjectBaseExtensions.RemoveFlag(settlement.SettlementComponent, "is_tariffIncome_countrysystem_bonus");
						}
						bool flag10 = MBObjectBaseExtensions.HasFlag(settlement.SettlementComponent, "is_security_countrysystem_bonus");
						if (flag10)
						{
							MBObjectBaseExtensions.RemoveFlag(settlement.SettlementComponent, "is_security_countrysystem_bonus");
						}
						bool flag11 = MBObjectBaseExtensions.HasFlag(settlement.SettlementComponent, "is_spceialsoliders_countrysystem_bonus");
						if (flag11)
						{
							MBObjectBaseExtensions.RemoveFlag(settlement.SettlementComponent, "is_spceialsoliders_countrysystem_bonus");
						}
						bool flag12 = MBObjectBaseExtensions.HasFlag(settlement.SettlementComponent, "is_county_controlled");
						if (flag12)
						{
							MBObjectBaseExtensions.RemoveFlag(settlement.SettlementComponent, "is_county_controlled");
						}
					}
					foreach (HistoricalRegionCombination historicalRegionCombination in CountyManager._historicalCombinations.Values)
					{
						bool flag13 = historicalRegionCombination.RequiredCounties == null;
						if (flag13)
						{
							break;
						}
						List<Settlement> list = new List<Settlement>();
						foreach (string countyTag in historicalRegionCombination.RequiredCounties)
						{
							foreach (Settlement item in CountyManager.GetSettlementsByCounty(countyTag))
							{
								list.Add(item);
							}
						}
						bool flag14 = false;
						foreach (Settlement settlement2 in list)
						{
							bool flag15 = changedSettlement == settlement2;
							if (flag15)
							{
								flag14 = true;
							}
						}
						bool flag16 = flag14;
						if (flag16)
						{
							foreach (Settlement settlement3 in list)
							{
								bool flag17 = MBObjectBaseExtensions.HasFlag(settlement3.SettlementComponent, "is_food_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								if (flag17)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement3.SettlementComponent, "is_food_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								}
								bool flag18 = MBObjectBaseExtensions.HasFlag(settlement3.SettlementComponent, "is_influence_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								if (flag18)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement3.SettlementComponent, "is_influence_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								}
								bool flag19 = MBObjectBaseExtensions.HasFlag(settlement3.SettlementComponent, "is_loyalty_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								if (flag19)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement3.SettlementComponent, "is_loyalty_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								}
								bool flag20 = MBObjectBaseExtensions.HasFlag(settlement3.SettlementComponent, "is_prosperity_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								if (flag20)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement3.SettlementComponent, "is_prosperity_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								}
								bool flag21 = MBObjectBaseExtensions.HasFlag(settlement3.SettlementComponent, "is_taxincome_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								if (flag21)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement3.SettlementComponent, "is_taxincome_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								}
								bool flag22 = MBObjectBaseExtensions.HasFlag(settlement3.SettlementComponent, "is_tariffIncome_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								if (flag22)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement3.SettlementComponent, "is_tariffIncome_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								}
								bool flag23 = MBObjectBaseExtensions.HasFlag(settlement3.SettlementComponent, "is_spceialsoliders_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								if (flag23)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement3.SettlementComponent, "is_spceialsoliders_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								}
								bool flag24 = MBObjectBaseExtensions.HasFlag(settlement3.SettlementComponent, "is_security_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								if (flag24)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement3.SettlementComponent, "is_security_countrysystem_bonus" + historicalRegionCombination.CombinationId);
								}
							}
						}
						this._activatedCombinations.Remove(historicalRegionCombination.CombinationId);
					}
				}
				else
				{
					bool flag25 = changedSettlement.OwnerClan.Kingdom == null && kingdom2 == null;
					if (!flag25)
					{
						FactionBonusTracker instance2 = FactionBonusTracker.Instance;
						bool flag26 = kingdom2 == null;
						IFaction faction;
						if (flag26)
						{
							faction = changedSettlement.OwnerClan.Kingdom;
						}
						else
						{
							faction = kingdom2;
						}
						bool flag27 = this.DoesFactionControlCounty(faction, countyTagForSettlement, null);
						if (flag27)
						{
							bool flag28 = instance2.HasFactionCountyBonus(faction, countyTagForSettlement);
							bool flag29 = flag28;
							if (!flag29)
							{
								this.OnCountyControlled(countyTagForSettlement);
							}
							this.CheckHistoricalCombinations(faction);
						}
						else
						{
							foreach (Settlement settlement4 in CountyManager.GetSettlementsByCounty(countyTagForSettlement))
							{
								bool flag30 = MBObjectBaseExtensions.HasFlag(settlement4.SettlementComponent, "is_food_countrysystem_bonus");
								if (flag30)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement4.SettlementComponent, "is_food_countrysystem_bonus");
								}
								bool flag31 = MBObjectBaseExtensions.HasFlag(settlement4.SettlementComponent, "is_influence_countrysystem_bonus");
								if (flag31)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement4.SettlementComponent, "is_influence_countrysystem_bonus");
								}
								bool flag32 = MBObjectBaseExtensions.HasFlag(settlement4.SettlementComponent, "is_loyalty_countrysystem_bonus");
								if (flag32)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement4.SettlementComponent, "is_loyalty_countrysystem_bonus");
								}
								bool flag33 = MBObjectBaseExtensions.HasFlag(settlement4.SettlementComponent, "is_prosperity_countrysystem_bonus");
								if (flag33)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement4.SettlementComponent, "is_prosperity_countrysystem_bonus");
								}
								bool flag34 = MBObjectBaseExtensions.HasFlag(settlement4.SettlementComponent, "is_taxincome_countrysystem_bonus");
								if (flag34)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement4.SettlementComponent, "is_taxincome_countrysystem_bonus");
								}
								bool flag35 = MBObjectBaseExtensions.HasFlag(settlement4.SettlementComponent, "is_tariffIncome_countrysystem_bonus");
								if (flag35)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement4.SettlementComponent, "is_tariffIncome_countrysystem_bonus");
								}
								bool flag36 = MBObjectBaseExtensions.HasFlag(settlement4.SettlementComponent, "is_security_countrysystem_bonus");
								if (flag36)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement4.SettlementComponent, "is_security_countrysystem_bonus");
								}
								bool flag37 = MBObjectBaseExtensions.HasFlag(settlement4.SettlementComponent, "is_spceialsoliders_countrysystem_bonus");
								if (flag37)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement4.SettlementComponent, "is_spceialsoliders_countrysystem_bonus");
								}
								bool flag38 = MBObjectBaseExtensions.HasFlag(settlement4.SettlementComponent, "is_county_controlled");
								if (flag38)
								{
									MBObjectBaseExtensions.RemoveFlag(settlement4.SettlementComponent, "is_county_controlled");
								}
							}
							foreach (HistoricalRegionCombination historicalRegionCombination2 in CountyManager._historicalCombinations.Values)
							{
								bool flag39 = historicalRegionCombination2.RequiredCounties == null;
								if (flag39)
								{
									break;
								}
								List<Settlement> list2 = new List<Settlement>();
								foreach (string countyTag2 in historicalRegionCombination2.RequiredCounties)
								{
									foreach (Settlement item2 in CountyManager.GetSettlementsByCounty(countyTag2))
									{
										list2.Add(item2);
									}
								}
								bool flag40 = false;
								foreach (Settlement settlement5 in list2)
								{
									bool flag41 = changedSettlement == settlement5;
									if (flag41)
									{
										flag40 = true;
									}
								}
								bool flag42 = flag40;
								if (flag42)
								{
									foreach (Settlement settlement6 in list2)
									{
										bool flag43 = MBObjectBaseExtensions.HasFlag(settlement6.SettlementComponent, "is_food_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										if (flag43)
										{
											MBObjectBaseExtensions.RemoveFlag(settlement6.SettlementComponent, "is_food_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										}
										bool flag44 = MBObjectBaseExtensions.HasFlag(settlement6.SettlementComponent, "is_influence_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										if (flag44)
										{
											MBObjectBaseExtensions.RemoveFlag(settlement6.SettlementComponent, "is_influence_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										}
										bool flag45 = MBObjectBaseExtensions.HasFlag(settlement6.SettlementComponent, "is_loyalty_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										if (flag45)
										{
											MBObjectBaseExtensions.RemoveFlag(settlement6.SettlementComponent, "is_loyalty_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										}
										bool flag46 = MBObjectBaseExtensions.HasFlag(settlement6.SettlementComponent, "is_prosperity_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										if (flag46)
										{
											MBObjectBaseExtensions.RemoveFlag(settlement6.SettlementComponent, "is_prosperity_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										}
										bool flag47 = MBObjectBaseExtensions.HasFlag(settlement6.SettlementComponent, "is_taxincome_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										if (flag47)
										{
											MBObjectBaseExtensions.RemoveFlag(settlement6.SettlementComponent, "is_taxincome_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										}
										bool flag48 = MBObjectBaseExtensions.HasFlag(settlement6.SettlementComponent, "is_tariffIncome_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										if (flag48)
										{
											MBObjectBaseExtensions.RemoveFlag(settlement6.SettlementComponent, "is_tariffIncome_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										}
										bool flag49 = MBObjectBaseExtensions.HasFlag(settlement6.SettlementComponent, "is_spceialsoliders_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										if (flag49)
										{
											MBObjectBaseExtensions.RemoveFlag(settlement6.SettlementComponent, "is_spceialsoliders_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										}
										bool flag50 = MBObjectBaseExtensions.HasFlag(settlement6.SettlementComponent, "is_security_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										if (flag50)
										{
											MBObjectBaseExtensions.RemoveFlag(settlement6.SettlementComponent, "is_security_countrysystem_bonus" + historicalRegionCombination2.CombinationId);
										}
									}
								}
								this._activatedCombinations.Remove(historicalRegionCombination2.CombinationId);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00036D44 File Offset: 0x00034F44
		private void OnCountyControlled(string countyTag)
		{
			foreach (Settlement settlement in CountyManager.GetSettlementsByCounty(countyTag))
			{
				MBObjectBaseExtensions.SetFlag(settlement.SettlementComponent, "is_county_controlled");
			}
			CountyBonus countyBonus = CountyManager.GetCountyBonus(countyTag);
			bool flag = countyBonus != null;
			if (flag)
			{
				FactionBonusTracker instance = FactionBonusTracker.Instance;
				Settlement settlement2 = CountyManager.GetSettlementsByCounty(countyTag).FirstOrDefault<Settlement>();
				Kingdom kingdom;
				if (settlement2 == null)
				{
					kingdom = null;
				}
				else
				{
					Clan ownerClan = settlement2.OwnerClan;
					kingdom = ((ownerClan != null) ? ownerClan.Kingdom : null);
				}
				Kingdom kingdom2 = kingdom;
				IFaction faction = kingdom2;
				instance.MarkFactionCountyBonus(faction, countyTag);
				ThreeKingdomsCountrySystemBehavior.ApplyCountyBonus(countyBonus);
				this.ShowCountyControlNotification(countyTag, countyBonus);
			}
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00036E04 File Offset: 0x00035004
		private void ShowCountyControlNotification(string countyTag, CountyBonus bonus)
		{
			TextObject countyName = this.GetCountyName(countyTag);
			TextObject textObject = new TextObject("{=county_control_notification}{Kingdom_NAME}完全控制了 {COUNTY_NAME}！", null);
			Settlement settlement = CountyManager.GetSettlementsByCounty(countyTag).FirstOrDefault<Settlement>();
			Kingdom kingdom;
			if (settlement == null)
			{
				kingdom = null;
			}
			else
			{
				Clan ownerClan = settlement.OwnerClan;
				kingdom = ((ownerClan != null) ? ownerClan.Kingdom : null);
			}
			Kingdom kingdom2 = kingdom;
			textObject.SetTextVariable("Kingdom_NAME", (kingdom2 != null) ? kingdom2.Name : null);
			textObject.SetTextVariable("COUNTY_NAME", countyName);
			textObject.SetTextVariable("BONUS_NAME", bonus.BonusName);
			textObject.SetTextVariable("BONUS_DESC", bonus.Description);
			InformationManager.DisplayMessage(new InformationMessage(textObject.ToString()));
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00036EA4 File Offset: 0x000350A4
		public void CheckHistoricalCombinations(IFaction faction)
		{
			try
			{
				FactionBonusTracker instance = FactionBonusTracker.Instance;
				foreach (HistoricalRegionCombination historicalRegionCombination in CountyManager._historicalCombinations.Values)
				{
					bool flag = historicalRegionCombination.RequiredCounties == null;
					if (flag)
					{
						break;
					}
					bool flag2 = true;
					foreach (string countyTag in historicalRegionCombination.RequiredCounties)
					{
						bool flag3 = !this.DoesFactionControlCounty(faction, countyTag, historicalRegionCombination);
						if (flag3)
						{
							flag2 = false;
							break;
						}
					}
					bool flag4 = flag2;
					if (flag4)
					{
						bool flag5 = instance.HasFactionHistoricalCombination(faction, historicalRegionCombination.CombinationId);
						bool flag6 = flag5;
						if (!flag6)
						{
							this.OnHistoricalCombinationControlled(historicalRegionCombination, faction);
							this.ShowHistoricalCombinationNotification(historicalRegionCombination);
							this._activatedCombinations.Add(historicalRegionCombination.CombinationId);
							instance.MarkFactionHistoricalCombination(faction, historicalRegionCombination.CombinationId);
						}
					}
					else
					{
						this._activatedCombinations.Remove(historicalRegionCombination.CombinationId);
					}
				}
			}
			catch (Exception arg)
			{
				TKLog.Instance.Error(string.Format("has err: {0}", arg));
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00037034 File Offset: 0x00035234
		private void OnHistoricalCombinationControlled(HistoricalRegionCombination combination, IFaction faction)
		{
			ThreeKingdomsCountrySystemBehavior.ApplyHistoryCountyBonus(combination.CombinationId, combination.SpecialBonus, combination.RequiredCounties);
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00037050 File Offset: 0x00035250
		private void ShowHistoricalCombinationNotification(HistoricalRegionCombination combination)
		{
			TextObject textObject = new TextObject("{=historical_combo_notification}{Kingdom_NAME}控制了 {COMBO_NAME}地区!\r\n{BONUS_NAME}:{BONUS_DESC}", null);
			Settlement settlement = CountyManager.GetSettlementsByCounty(combination.RequiredCounties.First<string>()).FirstOrDefault<Settlement>();
			Kingdom kingdom;
			if (settlement == null)
			{
				kingdom = null;
			}
			else
			{
				Clan ownerClan = settlement.OwnerClan;
				kingdom = ((ownerClan != null) ? ownerClan.Kingdom : null);
			}
			Kingdom kingdom2 = kingdom;
			textObject.SetTextVariable("Kingdom_NAME", ((kingdom2 != null) ? kingdom2.Name.ToString() : null) ?? "unknown");
			textObject.SetTextVariable("COMBO_NAME", combination.CombinationName);
			textObject.SetTextVariable("BONUS_NAME", combination.SpecialBonus.BonusName);
			textObject.SetTextVariable("BONUS_DESC", combination.SpecialBonus.Description);
			InformationManager.DisplayMessage(new InformationMessage(textObject.ToString()));
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00037110 File Offset: 0x00035310
		public static float GetVillageProductionValue(string countyTag)
		{
			CountyBonus countyBonus;
			bool flag = CountyManager._countyBonuses.TryGetValue(countyTag, out countyBonus);
			if (flag)
			{
				foreach (CountyEffect countyEffect in countyBonus.Effects)
				{
					bool flag2 = countyEffect.Type == EffectType.VillageProduction;
					if (flag2)
					{
						return countyEffect.Value;
					}
				}
			}
			return 0f;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0003719C File Offset: 0x0003539C
		public static float GetSettlementSecurityValue(string countyTag)
		{
			CountyBonus countyBonus;
			bool flag = CountyManager._countyBonuses.TryGetValue(countyTag, out countyBonus);
			if (flag)
			{
				foreach (CountyEffect countyEffect in countyBonus.Effects)
				{
					bool flag2 = countyEffect.Type == EffectType.Security;
					if (flag2)
					{
						return countyEffect.Value;
					}
				}
			}
			return 0f;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00037228 File Offset: 0x00035428
		public static float GetSettlementTaxValue(string countyTag)
		{
			CountyBonus countyBonus;
			bool flag = CountyManager._countyBonuses.TryGetValue(countyTag, out countyBonus);
			if (flag)
			{
				foreach (CountyEffect countyEffect in countyBonus.Effects)
				{
					bool flag2 = countyEffect.Type == EffectType.TaxIncome;
					if (flag2)
					{
						return countyEffect.Value;
					}
				}
			}
			return 0f;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x000372B4 File Offset: 0x000354B4
		public static float GetSettlementProsperityValue(string countyTag)
		{
			CountyBonus countyBonus;
			bool flag = CountyManager._countyBonuses.TryGetValue(countyTag, out countyBonus);
			if (flag)
			{
				foreach (CountyEffect countyEffect in countyBonus.Effects)
				{
					bool flag2 = countyEffect.Type == EffectType.Prosperity;
					if (flag2)
					{
						return countyEffect.Value;
					}
				}
			}
			return 0f;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00037340 File Offset: 0x00035540
		public static float GetSettlementFoodValue(string countyTag)
		{
			CountyBonus countyBonus;
			bool flag = CountyManager._countyBonuses.TryGetValue(countyTag, out countyBonus);
			if (flag)
			{
				foreach (CountyEffect countyEffect in countyBonus.Effects)
				{
					bool flag2 = countyEffect.Type == EffectType.FoodProduction;
					if (flag2)
					{
						return countyEffect.Value;
					}
				}
			}
			return 0f;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x000373CC File Offset: 0x000355CC
		public static float GetSettlementLoyaltyValue(string countyTag)
		{
			CountyBonus countyBonus;
			bool flag = CountyManager._countyBonuses.TryGetValue(countyTag, out countyBonus);
			if (flag)
			{
				foreach (CountyEffect countyEffect in countyBonus.Effects)
				{
					bool flag2 = countyEffect.Type == EffectType.Loyalty;
					if (flag2)
					{
						return countyEffect.Value;
					}
				}
			}
			return 0f;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00037458 File Offset: 0x00035658
		public static float GetSettlementInfulenceValue(string countyTag)
		{
			CountyBonus countyBonus;
			bool flag = CountyManager._countyBonuses.TryGetValue(countyTag, out countyBonus);
			if (flag)
			{
				foreach (CountyEffect countyEffect in countyBonus.Effects)
				{
					bool flag2 = countyEffect.Type == EffectType.Infulence;
					if (flag2)
					{
						return countyEffect.Value;
					}
				}
			}
			return 0f;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000374E4 File Offset: 0x000356E4
		public static float GetHistoryVillageProductionValue(HistoricalRegionCombination combination)
		{
			foreach (CountyEffect countyEffect in combination.SpecialBonus.Effects)
			{
				bool flag = countyEffect.Type == EffectType.VillageProduction;
				if (flag)
				{
					return countyEffect.Value;
				}
			}
			return 0f;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0003755C File Offset: 0x0003575C
		public static float GetHistorySeettlementFoodValue(HistoricalRegionCombination combination)
		{
			foreach (CountyEffect countyEffect in combination.SpecialBonus.Effects)
			{
				bool flag = countyEffect.Type == EffectType.FoodProduction;
				if (flag)
				{
					return countyEffect.Value;
				}
			}
			return 0f;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x000375D4 File Offset: 0x000357D4
		public static float GetHistorySeettlementloyaltyValue(HistoricalRegionCombination combination)
		{
			foreach (CountyEffect countyEffect in combination.SpecialBonus.Effects)
			{
				bool flag = countyEffect.Type == EffectType.Loyalty;
				if (flag)
				{
					return countyEffect.Value;
				}
			}
			return 0f;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0003764C File Offset: 0x0003584C
		public static float GetHistorySeettlementSecurityValue(HistoricalRegionCombination combination)
		{
			foreach (CountyEffect countyEffect in combination.SpecialBonus.Effects)
			{
				bool flag = countyEffect.Type == EffectType.Security;
				if (flag)
				{
					return countyEffect.Value;
				}
			}
			return 0f;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x000376C4 File Offset: 0x000358C4
		public static float GetHistorySeettlementprosperityValue(HistoricalRegionCombination combination)
		{
			foreach (CountyEffect countyEffect in combination.SpecialBonus.Effects)
			{
				bool flag = countyEffect.Type == EffectType.Prosperity;
				if (flag)
				{
					return countyEffect.Value;
				}
			}
			return 0f;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0003773C File Offset: 0x0003593C
		public static float GetHistorySettlementTaxValue(HistoricalRegionCombination combination)
		{
			foreach (CountyEffect countyEffect in combination.SpecialBonus.Effects)
			{
				bool flag = countyEffect.Type == EffectType.TaxIncome;
				if (flag)
				{
					return countyEffect.Value;
				}
			}
			return 0f;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x000377B4 File Offset: 0x000359B4
		public static float GetHistorySettlementInfluenceValue(HistoricalRegionCombination combination)
		{
			foreach (CountyEffect countyEffect in combination.SpecialBonus.Effects)
			{
				bool flag = countyEffect.Type == EffectType.Infulence;
				if (flag)
				{
					return countyEffect.Value;
				}
			}
			return 0f;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0003782C File Offset: 0x00035A2C
		public static float GetTheGovernorGovernanceValue(Hero hero)
		{
			float num = (float)hero.GetAttributeValue(DefaultCharacterAttributes.Social);
			float num2 = (float)hero.GetAttributeValue(DefaultCharacterAttributes.Intelligence);
			float num3 = (float)hero.GetAttributeValue(DefaultCharacterAttributes.Cunning);
			float num4 = (float)hero.GetSkillValue(DefaultSkills.Charm);
			num4 = (float)((double)num4 * ((double)(num + num2 + num3) * 0.1 + 1.0));
			float num5 = (float)hero.GetSkillValue(DefaultSkills.Trade);
			num5 = (float)((double)num5 * ((double)(num + num2 + num3) * 0.1 + 1.0));
			float num6 = (float)hero.GetSkillValue(DefaultSkills.Steward);
			num6 = (float)((double)num6 * ((double)(num + num2 + num3) * 0.1 + 1.0));
			float num7 = (float)hero.GetSkillValue(DefaultSkills.Engineering);
			num7 = (float)((double)num7 * ((double)(num + num2 + num3) * 0.1 + 1.0));
			return (num4 + num5 + num6 + num7) * (num + num2 + num3 + 5f);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00037944 File Offset: 0x00035B44
		public static float GetSettlementGovernanceDifficultyValue(Town fortification)
		{
			float num = fortification.Prosperity * (float)fortification.GetWallLevel();
			num += (60f - fortification.Loyalty) * 5f * (float)fortification.GetWallLevel();
			num += (60f - fortification.Security) * 5f * (float)fortification.GetWallLevel();
			float num2 = 0f;
			foreach (Village village in fortification.Villages)
			{
				num2 += village.Hearth;
			}
			num += num2 * (float)fortification.GetWallLevel() * 2f;
			return num;
		}

		// Token: 0x04000176 RID: 374
		private static CountyManager _instance;

		// Token: 0x04000177 RID: 375
		public static readonly Dictionary<string, List<Settlement>> _countySettlementsMap = new Dictionary<string, List<Settlement>>();

		// Token: 0x04000178 RID: 376
		public static readonly Dictionary<string, TextObject> _countyNameMap = new Dictionary<string, TextObject>();

		// Token: 0x04000179 RID: 377
		public static readonly List<string> _allCountyTags = new List<string>();

		// Token: 0x0400017A RID: 378
		public static readonly Dictionary<string, CountyBonus> _countyBonuses = new Dictionary<string, CountyBonus>();

		// Token: 0x0400017B RID: 379
		public static readonly Dictionary<string, HistoricalRegionCombination> _historicalCombinations = new Dictionary<string, HistoricalRegionCombination>();

		// Token: 0x0400017C RID: 380
		private readonly HashSet<string> _activatedCombinations = new HashSet<string>();
	}
}
