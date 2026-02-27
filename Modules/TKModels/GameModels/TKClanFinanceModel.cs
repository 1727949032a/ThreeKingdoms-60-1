using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000060 RID: 96
	public class TKClanFinanceModel : ClanFinanceModel
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0001CBC1 File Offset: 0x0001ADC1
		public override int PartyGoldLowerThreshold
		{
			get
			{
				return 10000;
			}
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0001CBC8 File Offset: 0x0001ADC8
		public override float RevenueSmoothenFraction()
		{
			return 5f;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0001CBD0 File Offset: 0x0001ADD0
		public override int CalculateNotableDailyGoldChange(Hero hero, bool applyWithdrawals)
		{
			ExplainedNumber explainedNumber = default(ExplainedNumber);
			this.CalculateHeroIncomeFromAssets(hero, ref explainedNumber, applyWithdrawals);
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0001CC00 File Offset: 0x0001AE00
		public override int CalculateOwnerIncomeFromCaravan(MobileParty caravan)
		{
			int num = (int)((float)MathF.Max(0, caravan.PartyTradeGold - 13000) / this.RevenueSmoothenFraction());
			bool flag = caravan.Owner.Culture.HasFeat(YiguCulturalFeats.XuzhouCaravanIncome);
			if (flag)
			{
				num += (int)(YiguCulturalFeats.XuzhouCaravanIncome.EffectBonus * (float)num);
			}
			return num;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0001CC5C File Offset: 0x0001AE5C
		public override int CalculateOwnerIncomeFromWorkshop(Workshop workshop)
		{
			return (int)((double)MathF.Max(0, workshop.ProfitMade) / (double)this.RevenueSmoothenFraction());
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0001CC84 File Offset: 0x0001AE84
		public override ExplainedNumber CalculateClanGoldChange(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
		{
			ExplainedNumber result;
			result..ctor(0f, includeDescriptions, null);
			this.CalculateClanIncomeInternal(clan, ref result, applyWithdrawals, includeDetails);
			this.CalculateClanExpensesInternal(clan, ref result, applyWithdrawals, includeDetails);
			this.AddIncomeFromHeroOfficialPosition(clan, ref result, applyWithdrawals, includeDetails);
			bool flag = clan != Clan.PlayerClan;
			if (flag)
			{
				bool flag2 = result.ResultNumber > 0f;
				if (flag2)
				{
					result.Add(result.ResultNumber * 0.5f, null, null);
				}
			}
			return result;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0001CD08 File Offset: 0x0001AF08
		private void CalculateClanIncomeInternal(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals = false, bool includeDetails = false)
		{
			bool isEliminated = clan.IsEliminated;
			if (!isEliminated)
			{
				Kingdom kingdom = clan.Kingdom;
				bool flag = ((kingdom != null) ? kingdom.RulingClan : null) == clan;
				if (flag)
				{
					this.AddRulingClanIncome(clan, ref goldChange, applyWithdrawals, includeDetails);
				}
				bool flag2 = clan != Clan.PlayerClan && (!clan.MapFaction.IsKingdomFaction || clan.IsUnderMercenaryService) && clan.Fiefs.Count == 0;
				if (flag2)
				{
					int num = clan.Tier * (80 + (clan.IsUnderMercenaryService ? 40 : 0));
					goldChange.Add((float)num, null, null);
				}
				this.AddMercenaryIncome(clan, ref goldChange, applyWithdrawals);
				this.AddSettlementIncome(clan, ref goldChange, applyWithdrawals, includeDetails);
				this.CalculateHeroIncomeFromWorkshops(clan.Leader, ref goldChange, applyWithdrawals);
				this.AddIncomeFromParties(clan, ref goldChange, applyWithdrawals, includeDetails);
				bool flag3 = clan == Clan.PlayerClan;
				if (flag3)
				{
					this.AddPlayerClanIncomeFromOwnedAlleys(ref goldChange);
				}
				bool flag4 = !clan.IsUnderMercenaryService;
				if (flag4)
				{
					this.AddIncomeFromTribute(clan, ref goldChange, applyWithdrawals, includeDetails);
				}
				bool flag5 = clan.Gold < 30000 && clan.Kingdom != null && clan.Leader != Hero.MainHero && !clan.IsUnderMercenaryService;
				if (flag5)
				{
					this.AddIncomeFromKingdomBudget(clan, ref goldChange, applyWithdrawals);
				}
				Hero leader = clan.Leader;
				bool flag6 = ((leader != null) ? (leader.GetPerkValue(DefaultPerks.Trade.SpringOfGold) ? 1 : 0) : 0) == 0;
				if (!flag6)
				{
					int num2 = MathF.Min(1000, MathF.Round((float)clan.Leader.Gold * DefaultPerks.Trade.SpringOfGold.PrimaryBonus));
					goldChange.Add((float)num2, DefaultPerks.Trade.SpringOfGold.Name, null);
				}
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0001CEAC File Offset: 0x0001B0AC
		public void CalculateClanExpensesInternal(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals = false, bool includeDetails = false)
		{
			this.AddExpensesFromPartiesAndGarrisons(clan, ref goldChange, applyWithdrawals, includeDetails);
			bool flag = !clan.IsUnderMercenaryService;
			if (flag)
			{
				this.AddExpensesForHiredMercenaries(clan, ref goldChange, applyWithdrawals);
				this.AddExpensesForTributes(clan, ref goldChange, applyWithdrawals);
			}
			this.AddExpensesForAutoRecruitment(clan, ref goldChange, applyWithdrawals);
			bool flag2 = clan.Gold > 100000 && clan.Kingdom != null && clan.Leader != Hero.MainHero && !clan.IsUnderMercenaryService;
			if (flag2)
			{
				int num = (int)(((double)clan.Gold - 100000.0) * 0.009999999776482582);
				if (applyWithdrawals)
				{
					clan.Kingdom.KingdomBudgetWallet += num;
				}
				goldChange.Add((float)(-(float)num), TKClanFinanceModel._kingdomBudgetStr, null);
			}
			bool flag3 = clan.DebtToKingdom > 0;
			if (flag3)
			{
				this.AddPaymentForDebts(clan, ref goldChange, applyWithdrawals);
			}
			bool flag4 = Clan.PlayerClan != clan;
			if (!flag4)
			{
				this.AddPlayerExpenseForWorkshops(ref goldChange);
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0001CFA4 File Offset: 0x0001B1A4
		private void AddPlayerExpenseForWorkshops(ref ExplainedNumber goldChange)
		{
			int num = 0;
			foreach (Workshop workshop in Hero.MainHero.OwnedWorkshops)
			{
				bool flag = workshop.Capital < Campaign.Current.Models.WorkshopModel.CapitalLowLimit;
				if (flag)
				{
					num -= workshop.Expense;
				}
			}
			goldChange.Add((float)num, TKClanFinanceModel._shopExpenseStr, null);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0001D034 File Offset: 0x0001B234
		private void AddIncomeFromHeroOfficialPosition(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals, bool includeDetails)
		{
			bool flag = clan.Leader != null;
			if (flag)
			{
				HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(clan.Leader);
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(0f, goldChange.IncludeDescriptions, null);
				for (int i = 0; i < heroActiveOfficialPosition.OfficialPositions.Length; i++)
				{
					OfficialPosition heroMilitaryOP = heroActiveOfficialPosition.GetHeroMilitaryOP();
					bool flag2 = heroMilitaryOP != null;
					if (flag2)
					{
						bool flag3 = goldChange.ResultNumber + (float)heroMilitaryOP.SupportWageFromForce < 0f && heroMilitaryOP.ShouldSupportWageFromForceCoverAllCost();
						if (flag3)
						{
							explainedNumber.Add(Math.Abs(goldChange.ResultNumber), OfficialPositionConstants.OPFinanceSupportFromForce, null);
						}
						else
						{
							explainedNumber.Add((float)heroMilitaryOP.SupportWageFromForce, OfficialPositionConstants.OPFinanceSupportFromForce, null);
						}
						OfficialPositionConstants.MILITARY_OFFICIAL_POSITION_FULL_NAME.SetTextVariable("MILITARY_OP", heroMilitaryOP.Name);
						explainedNumber.Add((float)heroMilitaryOP.DailyWage, OfficialPositionConstants.MILITARY_OFFICIAL_POSITION_FULL_NAME, null);
					}
					ValueTuple<OfficialPosition, Settlement, TextObject> heroNobleOP = Campaign.Current.NobleOPComponent().GetHeroNobleOP(clan.Leader, clan.Kingdom);
					bool flag4 = heroNobleOP.Item1 != null && heroNobleOP.Item2 != null;
					if (flag4)
					{
						TextObject textObject = new TextObject(OfficialPositionConstants.NOBLE_OFFICIAL_POSITION_FULL_NAME.Value, null);
						textObject.SetTextVariable("FIEF", heroNobleOP.Item2.Name);
						explainedNumber.Add((float)heroNobleOP.Item2.Village.TradeTaxAccumulated / this.RevenueSmoothenFraction(), textObject, null);
					}
				}
				bool flag5 = !includeDetails;
				if (flag5)
				{
					goldChange.Add(explainedNumber.ResultNumber, OfficialPositionConstants.OFFICIAL_POSITION_WAGE, null);
				}
				else
				{
					goldChange.AddFromExplainedNumber(explainedNumber, OfficialPositionConstants.OFFICIAL_POSITION_WAGE);
				}
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0001D1FC File Offset: 0x0001B3FC
		public override ExplainedNumber CalculateClanIncome(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
		{
			ExplainedNumber result;
			result..ctor(0f, includeDescriptions, null);
			this.CalculateClanIncomeInternal(clan, ref result, applyWithdrawals, includeDetails);
			return result;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0001D22C File Offset: 0x0001B42C
		public override ExplainedNumber CalculateClanExpenses(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
		{
			ExplainedNumber result;
			result..ctor(0f, includeDescriptions, null);
			this.CalculateClanExpensesInternal(clan, ref result, applyWithdrawals, includeDetails);
			return result;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0001D25C File Offset: 0x0001B45C
		public override ExplainedNumber CalculateTownIncomeFromTariffs(Clan clan, Town town, bool applyWithdrawals = false)
		{
			ExplainedNumber result;
			result..ctor((float)((int)((double)town.TradeTaxAccumulated / (double)this.RevenueSmoothenFraction())), false, null);
			int num = MathF.Round(result.ResultNumber);
			PerkHelper.AddPerkBonusForTown(DefaultPerks.Trade.ContentTrades, town, ref result);
			PerkHelper.AddPerkBonusForTown(DefaultPerks.Crossbow.Steady, town, ref result);
			PerkHelper.AddPerkBonusForTown(DefaultPerks.Roguery.SaltTheEarth, town, ref result);
			PerkHelper.AddPerkBonusForTown(DefaultPerks.Steward.GivingHands, town, ref result);
			if (applyWithdrawals)
			{
				town.TradeTaxAccumulated -= num;
				bool flag = clan == Clan.PlayerClan;
				if (flag)
				{
					CampaignEventDispatcher.Instance.OnPlayerEarnedGoldFromAsset(2, (int)result.ResultNumber);
				}
			}
			return result;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0001D308 File Offset: 0x0001B508
		public override int CalculateTownIncomeFromProjects(Town town)
		{
			return (town.CurrentDefaultBuilding != null && town.Governor != null && town.Governor.GetPerkValue(DefaultPerks.Engineering.ArchitecturalCommisions)) ? ((int)DefaultPerks.Engineering.ArchitecturalCommisions.SecondaryBonus) : 0;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0001D34C File Offset: 0x0001B54C
		public override int CalculateVillageIncome(Clan clan, Village village, bool applyWithdrawals = false)
		{
			bool flag = clan == null || village == null;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				int num = 0;
				bool flag2 = village.VillageState != 4 && village.VillageState != 1;
				if (flag2)
				{
					num = (int)((float)village.TradeTaxAccumulated / this.RevenueSmoothenFraction());
				}
				int num2 = num;
				int num3 = num;
				Settlement bound = village.Bound;
				Town town = (bound != null) ? bound.Town : null;
				Hero hero = (town != null) ? town.Governor : null;
				bool flag3 = clan.Kingdom != null && clan.Kingdom.RulingClan != clan && clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.LandTax);
				if (flag3)
				{
					num3 -= (int)(0.05f * (float)num3);
				}
				bool flag4 = hero != null;
				if (flag4)
				{
					bool perkValue = hero.GetPerkValue(DefaultPerks.Scouting.ForestKin);
					if (perkValue)
					{
						num3 += MathF.Round((float)num3 * DefaultPerks.Scouting.ForestKin.SecondaryBonus);
					}
					bool perkValue2 = hero.GetPerkValue(DefaultPerks.Steward.Logistician);
					if (perkValue2)
					{
						num3 += MathF.Round((float)num3 * DefaultPerks.Steward.Logistician.SecondaryBonus);
					}
				}
				if (applyWithdrawals)
				{
					village.TradeTaxAccumulated -= num2;
					bool flag5 = clan == Clan.PlayerClan;
					if (flag5)
					{
						CampaignEventDispatcher.Instance.OnPlayerEarnedGoldFromAsset(2, num3);
					}
				}
				result = num3;
			}
			return result;
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0001D4A8 File Offset: 0x0001B6A8
		private void CalculateHeroIncomeFromAssets(Hero hero, ref ExplainedNumber goldChange, bool applyWithdrawals)
		{
			bool flag = hero == null;
			if (!flag)
			{
				int num = 0;
				bool flag2 = hero.OwnedCaravans != null;
				if (flag2)
				{
					foreach (CaravanPartyComponent caravanPartyComponent in hero.OwnedCaravans)
					{
						bool flag3 = ((caravanPartyComponent != null) ? caravanPartyComponent.MobileParty : null) == null;
						if (!flag3)
						{
							MobileParty mobileParty = caravanPartyComponent.MobileParty;
							bool flag4 = mobileParty.PartyTradeGold > 13000;
							if (flag4)
							{
								int num2 = Campaign.Current.Models.ClanFinanceModel.CalculateOwnerIncomeFromCaravan(mobileParty);
								bool flag5 = applyWithdrawals && num2 > 0;
								if (flag5)
								{
									mobileParty.PartyTradeGold -= num2;
									SkillLevelingManager.OnTradeProfitMade(hero, num2);
								}
								bool flag6 = num2 > 0;
								if (flag6)
								{
									num += num2;
								}
							}
						}
					}
				}
				bool flag7 = num > 0;
				if (flag7)
				{
					goldChange.Add((float)num, TKClanFinanceModel._caravanIncomeStr, null);
				}
				this.CalculateHeroIncomeFromWorkshops(hero, ref goldChange, applyWithdrawals);
				Settlement currentSettlement = hero.CurrentSettlement;
				bool flag8 = currentSettlement == null || currentSettlement.Alleys == null;
				if (!flag8)
				{
					foreach (Alley alley in currentSettlement.Alleys)
					{
						bool flag9 = alley == null || alley.Owner != hero;
						if (!flag9)
						{
							goldChange.Add(30f, alley.Name, null);
						}
					}
				}
			}
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0001D66C File Offset: 0x0001B86C
		private void CalculateHeroIncomeFromWorkshops(Hero hero, ref ExplainedNumber goldChange, bool applyWithdrawals)
		{
			bool flag = hero == null;
			if (!flag)
			{
				int num = 0;
				int num2 = 0;
				bool flag2 = hero.OwnedWorkshops != null;
				if (flag2)
				{
					foreach (Workshop workshop in hero.OwnedWorkshops)
					{
						bool flag3 = workshop == null;
						if (!flag3)
						{
							int num3 = Campaign.Current.Models.ClanFinanceModel.CalculateOwnerIncomeFromWorkshop(workshop);
							num += num3;
							bool flag4 = applyWithdrawals && num3 > 0;
							if (flag4)
							{
								workshop.ChangeGold(-num3);
								bool flag5 = hero == Hero.MainHero;
								if (flag5)
								{
									CampaignEventDispatcher.Instance.OnPlayerEarnedGoldFromAsset(0, num3);
								}
							}
							bool flag6 = num3 > 0;
							if (flag6)
							{
								num2++;
							}
						}
					}
				}
				goldChange.Add((float)num, TKClanFinanceModel._shopIncomeStr, null);
				bool flag7 = false;
				Clan clan = hero.Clan;
				bool flag8 = clan != null && clan.Leader != null;
				if (flag8)
				{
					flag7 = hero.Clan.Leader.GetPerkValue(DefaultPerks.Trade.ArtisanCommunity);
				}
				int num4 = flag7 ? 1 : 0;
				int num5 = applyWithdrawals ? 1 : 0;
				bool flag9 = (num4 & num5) != 0 && num2 > 0;
				if (flag9)
				{
					Clan clan2 = hero.Clan;
					if (clan2 != null)
					{
						clan2.AddRenown((float)num2 * DefaultPerks.Trade.ArtisanCommunity.PrimaryBonus, true);
					}
				}
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0001D7F4 File Offset: 0x0001B9F4
		private void AddRulingClanIncome(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals, bool includeDetails)
		{
			bool flag = ((clan != null) ? clan.Kingdom : null) == null;
			if (!flag)
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(0f, goldChange.IncludeDescriptions, null);
				Kingdom kingdom = clan.Kingdom;
				int num = 0;
				int num2 = 0;
				bool flag2 = kingdom.ActivePolicies.Contains(DefaultPolicies.LandTax);
				float num3 = 0f;
				bool flag3 = clan.Fiefs != null;
				if (flag3)
				{
					foreach (Town town in clan.Fiefs)
					{
						bool flag4 = town == null;
						if (!flag4)
						{
							num += (int)Campaign.Current.Models.SettlementTaxModel.CalculateTownTax(town, false).ResultNumber;
							num2++;
						}
					}
				}
				bool flag5 = flag2 && kingdom.Villages != null;
				if (flag5)
				{
					foreach (Village village in kingdom.Villages)
					{
						if (village == null || village.IsOwnerUnassigned)
						{
							goto IL_13B;
						}
						Settlement settlement = village.Settlement;
						if (((settlement != null) ? settlement.OwnerClan : null) == clan || village.VillageState == 4)
						{
							goto IL_13B;
						}
						bool flag6 = village.VillageState == 1;
						IL_13C:
						bool flag7 = flag6;
						if (flag7)
						{
							continue;
						}
						int num4 = (int)((float)village.TradeTaxAccumulated / this.RevenueSmoothenFraction());
						num3 += (float)num4 * 0.05f;
						continue;
						IL_13B:
						flag6 = true;
						goto IL_13C;
					}
					bool flag8 = num3 > 0f;
					if (flag8)
					{
						explainedNumber.Add(num3, DefaultPolicies.LandTax.Name, null);
					}
				}
				bool flag9 = kingdom.RulingClan == clan;
				if (flag9)
				{
					bool flag10 = kingdom.ActivePolicies.Contains(DefaultPolicies.WarTax);
					if (flag10)
					{
						int num5 = (int)((double)num * 0.05);
						explainedNumber.Add((float)num5, DefaultPolicies.WarTax.Name, null);
					}
					bool flag11 = kingdom.ActivePolicies.Contains(DefaultPolicies.DebasementOfTheCurrency);
					if (flag11)
					{
						explainedNumber.Add((float)(num2 * 100), DefaultPolicies.DebasementOfTheCurrency.Name, null);
					}
				}
				int num6 = 0;
				int num7 = 0;
				bool flag12 = clan.Settlements != null;
				if (flag12)
				{
					foreach (Settlement settlement2 in clan.Settlements)
					{
						bool flag13 = settlement2 == null || !settlement2.IsTown || settlement2.Town == null;
						if (!flag13)
						{
							Town town2 = settlement2.Town;
							bool flag14 = kingdom.ActivePolicies.Contains(DefaultPolicies.RoadTolls);
							if (flag14)
							{
								int num8 = town2.TradeTaxAccumulated / 30;
								if (applyWithdrawals)
								{
									town2.TradeTaxAccumulated -= num8;
								}
								num6 += num8;
							}
							bool flag15 = kingdom.ActivePolicies.Contains(DefaultPolicies.StateMonopolies) && town2.Workshops != null;
							if (flag15)
							{
								int num9 = town2.Workshops.Sum((Workshop workshop) => (workshop != null) ? workshop.ProfitMade : 0);
								num7 += (int)((double)num9 * 0.05);
							}
						}
					}
				}
				bool flag16 = num6 > 0;
				if (flag16)
				{
					explainedNumber.Add((float)num6, DefaultPolicies.RoadTolls.Name, null);
				}
				bool flag17 = num7 > 0;
				if (flag17)
				{
					explainedNumber.Add((float)num7, DefaultPolicies.StateMonopolies.Name, null);
				}
				bool flag18 = !MBMath.ApproximatelyEqualsTo(explainedNumber.ResultNumber, 0f, 1E-05f);
				if (flag18)
				{
					bool flag19 = !includeDetails;
					if (flag19)
					{
						goldChange.Add(explainedNumber.ResultNumber, GameTexts.FindText("str_policies", null), null);
					}
					else
					{
						goldChange.AddFromExplainedNumber(explainedNumber, GameTexts.FindText("str_policies", null));
					}
				}
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0001DC18 File Offset: 0x0001BE18
		private void AddMercenaryIncome(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals)
		{
			bool flag = clan == null || !clan.IsUnderMercenaryService || clan.Leader == null || clan.Kingdom == null;
			if (!flag)
			{
				float num = (float)(MathF.Ceiling(clan.Influence / Campaign.Current.Models.ClanFinanceModel.RevenueSmoothenFraction()) * clan.MercenaryAwardMultiplier);
				int num2 = (int)num;
				bool flag2 = applyWithdrawals && num2 > 0;
				if (flag2)
				{
					clan.Kingdom.SetMercenaryWallet(clan.Kingdom.MercenaryWallet - num2);
				}
				bool flag3 = num2 > 0;
				if (flag3)
				{
					goldChange.Add((float)num2, TKClanFinanceModel._mercenaryStr, null);
				}
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0001DCBC File Offset: 0x0001BEBC
		private void AddSettlementIncome(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals, bool includeDetails)
		{
			bool flag = clan == null;
			if (!flag)
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(0f, goldChange.IncludeDescriptions, null);
				bool flag2 = clan.Fiefs != null;
				if (flag2)
				{
					foreach (Town town in clan.Fiefs)
					{
						bool flag3 = town == null;
						if (!flag3)
						{
							ExplainedNumber explainedNumber2 = Campaign.Current.Models.SettlementTaxModel.CalculateTownTax(town, false);
							ExplainedNumber explainedNumber3 = this.CalculateTownIncomeFromTariffs(clan, town, applyWithdrawals);
							int num = this.CalculateTownIncomeFromProjects(town);
							explainedNumber.Add((float)((int)explainedNumber2.ResultNumber), TKClanFinanceModel._townTaxStr, town.Name);
							explainedNumber.Add((float)((int)explainedNumber3.ResultNumber), TKClanFinanceModel._tariffTaxStr, town.Name);
							explainedNumber.Add((float)num, TKClanFinanceModel._projectsIncomeStr, null);
							bool flag4 = town.Villages != null;
							if (flag4)
							{
								foreach (Village village in town.Villages)
								{
									bool flag5 = village == null;
									if (!flag5)
									{
										int num2 = this.CalculateVillageIncome(clan, village, applyWithdrawals);
										explainedNumber.Add((float)num2, village.Name, null);
									}
								}
							}
						}
					}
				}
				bool flag6 = !includeDetails;
				if (flag6)
				{
					goldChange.Add(explainedNumber.ResultNumber, TKClanFinanceModel._settlementIncome, null);
				}
				else
				{
					goldChange.AddFromExplainedNumber(explainedNumber, TKClanFinanceModel._settlementIncome);
				}
			}
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0001DE98 File Offset: 0x0001C098
		private void AddIncomeFromParties(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals, bool includeDetails)
		{
			bool flag = clan == null;
			if (!flag)
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(0f, goldChange.IncludeDescriptions, null);
				TKClanFinanceModel.<>c__DisplayClass53_0 CS$<>8__locals1;
				CS$<>8__locals1.clanLeader = clan.Leader;
				bool flag2 = clan.Lords != null;
				if (flag2)
				{
					foreach (Hero hero in clan.Lords)
					{
						bool flag3 = hero == null || hero.OwnedCaravans == null;
						if (!flag3)
						{
							foreach (CaravanPartyComponent caravanPartyComponent in hero.OwnedCaravans)
							{
								bool flag4 = caravanPartyComponent == null || !TKClanFinanceModel.<AddIncomeFromParties>g__IsValidPartyForIncome|53_0(caravanPartyComponent.MobileParty, ref CS$<>8__locals1);
								if (!flag4)
								{
									int num = this.AddIncomeFromParty(caravanPartyComponent.MobileParty, clan, ref goldChange, applyWithdrawals);
									TextObject textObject = (caravanPartyComponent.Leader != null) ? caravanPartyComponent.Leader.Name : caravanPartyComponent.Name;
									explainedNumber.Add((float)num, TKClanFinanceModel._caravanIncomeStr, textObject);
								}
							}
						}
					}
				}
				bool flag5 = clan.Companions != null;
				if (flag5)
				{
					foreach (Hero hero2 in clan.Companions)
					{
						bool flag6 = hero2 == null || hero2.OwnedCaravans == null;
						if (!flag6)
						{
							foreach (CaravanPartyComponent caravanPartyComponent2 in hero2.OwnedCaravans)
							{
								bool flag7 = caravanPartyComponent2 == null || !TKClanFinanceModel.<AddIncomeFromParties>g__IsValidPartyForIncome|53_0(caravanPartyComponent2.MobileParty, ref CS$<>8__locals1);
								if (!flag7)
								{
									int num2 = this.AddIncomeFromParty(caravanPartyComponent2.MobileParty, clan, ref goldChange, applyWithdrawals);
									TextObject textObject2 = (caravanPartyComponent2.Leader != null) ? caravanPartyComponent2.Leader.Name : caravanPartyComponent2.Name;
									explainedNumber.Add((float)num2, TKClanFinanceModel._caravanIncomeStr, textObject2);
								}
							}
						}
					}
				}
				bool flag8 = clan.WarPartyComponents != null;
				if (flag8)
				{
					foreach (WarPartyComponent warPartyComponent in clan.WarPartyComponents)
					{
						bool flag9 = warPartyComponent == null || !TKClanFinanceModel.<AddIncomeFromParties>g__IsValidPartyForIncome|53_0(warPartyComponent.MobileParty, ref CS$<>8__locals1);
						if (!flag9)
						{
							int num3 = this.AddIncomeFromParty(warPartyComponent.MobileParty, clan, ref goldChange, applyWithdrawals);
							explainedNumber.Add((float)num3, TKClanFinanceModel._partyIncomeStr, warPartyComponent.MobileParty.Name);
						}
					}
				}
				bool flag10 = !includeDetails;
				if (flag10)
				{
					goldChange.Add(explainedNumber.ResultNumber, TKClanFinanceModel._caravanAndPartyIncome, null);
				}
				else
				{
					goldChange.AddFromExplainedNumber(explainedNumber, TKClanFinanceModel._caravanAndPartyIncome);
				}
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0001E1E4 File Offset: 0x0001C3E4
		private void AddPlayerClanIncomeFromOwnedAlleys(ref ExplainedNumber goldChange)
		{
			int num = 0;
			foreach (Alley alley in Hero.MainHero.OwnedAlleys)
			{
				num += Campaign.Current.Models.AlleyModel.GetDailyIncomeOfAlley(alley);
			}
			goldChange.Add((float)num, TKClanFinanceModel._alley, null);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0001E260 File Offset: 0x0001C460
		private void AddIncomeFromTribute(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals, bool includeDetails)
		{
			bool flag = clan == null;
			if (!flag)
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(0f, goldChange.IncludeDescriptions, null);
				IFaction mapFaction = clan.MapFaction;
				float num = 1f;
				bool flag2 = clan.Kingdom != null;
				if (flag2)
				{
					num = TKClanFinanceModel.CalculateShareFactor(clan);
				}
				bool flag3 = ((mapFaction != null) ? mapFaction.Stances : null) == null;
				if (!flag3)
				{
					foreach (StanceLink stanceLink in mapFaction.Stances)
					{
						bool flag4 = stanceLink == null;
						if (!flag4)
						{
							float num2 = (float)stanceLink.GetDailyTributePaid(mapFaction);
							bool flag5 = stanceLink.IsNeutral && num2 < 0f;
							if (flag5)
							{
								int num3 = (int)(num2 * num);
								IFaction faction = (stanceLink.Faction1 == mapFaction) ? stanceLink.Faction2 : stanceLink.Faction1;
								bool flag6 = applyWithdrawals && faction != null && num3 != 0;
								if (flag6)
								{
									faction.TributeWallet += num3;
									bool flag7 = stanceLink.Faction1 == mapFaction;
									if (flag7)
									{
										stanceLink.TotalTributePaidby2 += -num3;
									}
									bool flag8 = stanceLink.Faction2 == mapFaction;
									if (flag8)
									{
										stanceLink.TotalTributePaidby1 += -num3;
									}
									bool flag9 = clan == Clan.PlayerClan;
									if (flag9)
									{
										CampaignEventDispatcher.Instance.OnPlayerEarnedGoldFromAsset(3, num3);
									}
								}
								bool flag10 = faction != null;
								if (flag10)
								{
									explainedNumber.Add((float)(-(float)num3), TKClanFinanceModel._tributeIncomeStr, faction.InformalName);
								}
							}
						}
					}
					bool flag11 = !includeDetails;
					if (flag11)
					{
						goldChange.Add(explainedNumber.ResultNumber, TKClanFinanceModel._tributeIncomes, null);
					}
					else
					{
						goldChange.AddFromExplainedNumber(explainedNumber, TKClanFinanceModel._tributeIncomes);
					}
				}
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0001E460 File Offset: 0x0001C660
		private static float CalculateShareFactor(Clan clan)
		{
			bool flag = ((clan != null) ? clan.Kingdom : null) == null;
			float result;
			if (flag)
			{
				result = 1f;
			}
			else
			{
				Kingdom kingdom = clan.Kingdom;
				MBReadOnlyList<Town> fiefs = kingdom.Fiefs;
				int num;
				if (fiefs == null)
				{
					num = 0;
				}
				else
				{
					num = fiefs.Sum((Town x) => (x != null) ? ((!x.IsCastle) ? 3 : 1) : 0);
				}
				int num2 = num + 1;
				MBReadOnlyList<Clan> clans = kingdom.Clans;
				int num3 = num2 + ((clans != null) ? clans.Count : 0);
				MBReadOnlyList<Town> fiefs2 = clan.Fiefs;
				int num4;
				if (fiefs2 == null)
				{
					num4 = 0;
				}
				else
				{
					num4 = fiefs2.Sum((Town x) => (x != null) ? ((!x.IsCastle) ? 3 : 1) : 0);
				}
				int num5 = num4 + ((clan == kingdom.RulingClan) ? 1 : 0) + 1;
				bool flag2 = num3 <= 0;
				if (flag2)
				{
					result = 1f;
				}
				else
				{
					result = (float)num5 / (float)num3;
				}
			}
			return result;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0001E540 File Offset: 0x0001C740
		private void AddIncomeFromKingdomBudget(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals)
		{
			bool flag = ((clan != null) ? clan.Kingdom : null) == null;
			if (!flag)
			{
				Kingdom kingdom = clan.Kingdom;
				int gold = clan.Gold;
				int num = 500;
				bool flag2 = gold < 5000;
				if (flag2)
				{
					num = 3000;
				}
				else
				{
					bool flag3 = gold < 10000;
					if (flag3)
					{
						num = 2000;
					}
					else
					{
						bool flag4 = gold < 20000;
						if (flag4)
						{
							num = 1500;
						}
					}
				}
				int num2 = 1;
				bool flag5 = kingdom.KingdomBudgetWallet > 1000000;
				if (flag5)
				{
					num2 *= 2;
				}
				bool flag6 = clan.Leader == kingdom.Leader;
				if (flag6)
				{
					num2 *= 2;
				}
				int num3 = MathF.Min(kingdom.KingdomBudgetWallet, num * num2);
				bool flag7 = applyWithdrawals && num3 > 0;
				if (flag7)
				{
					kingdom.KingdomBudgetWallet -= num3;
				}
				goldChange.Add((float)num3, TKClanFinanceModel._kingdomSupport, null);
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0001E634 File Offset: 0x0001C834
		private void AddExpensesFromPartiesAndGarrisons(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals, bool includeDetails)
		{
			bool flag = clan == null;
			if (!flag)
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(0f, goldChange.IncludeDescriptions, null);
				TKClanFinanceModel.<>c__DisplayClass58_0 CS$<>8__locals1;
				CS$<>8__locals1.clanLeader = clan.Leader;
				int num = this.AddExpenseFromLeaderParty(clan, goldChange, applyWithdrawals);
				explainedNumber.Add((float)num, TKClanFinanceModel._mainPartywageStr, null);
				bool flag2 = clan.Lords != null;
				if (flag2)
				{
					foreach (Hero hero in clan.Lords)
					{
						bool flag3 = hero == null || hero.OwnedCaravans == null;
						if (!flag3)
						{
							foreach (CaravanPartyComponent caravanPartyComponent in hero.OwnedCaravans)
							{
								bool flag4 = caravanPartyComponent == null || !TKClanFinanceModel.<AddExpensesFromPartiesAndGarrisons>g__IsValidActiveParty|58_0(caravanPartyComponent.MobileParty, ref CS$<>8__locals1);
								if (!flag4)
								{
									int num2 = this.AddPartyExpense(caravanPartyComponent.MobileParty, clan, goldChange, applyWithdrawals);
									explainedNumber.Add((float)num2, TKClanFinanceModel._partyExpensesStr, caravanPartyComponent.Name);
								}
							}
						}
					}
				}
				bool flag5 = clan.Companions != null;
				if (flag5)
				{
					foreach (Hero hero2 in clan.Companions)
					{
						bool flag6 = hero2 == null || hero2.OwnedCaravans == null;
						if (!flag6)
						{
							foreach (CaravanPartyComponent caravanPartyComponent2 in hero2.OwnedCaravans)
							{
								bool flag7 = caravanPartyComponent2 == null || caravanPartyComponent2.MobileParty == null;
								if (!flag7)
								{
									int num3 = this.AddPartyExpense(caravanPartyComponent2.MobileParty, clan, goldChange, applyWithdrawals);
									explainedNumber.Add((float)num3, TKClanFinanceModel._partyExpensesStr, caravanPartyComponent2.Name);
								}
							}
						}
					}
				}
				bool flag8 = clan.WarPartyComponents != null;
				if (flag8)
				{
					foreach (WarPartyComponent warPartyComponent in clan.WarPartyComponents)
					{
						bool flag9 = warPartyComponent == null || !TKClanFinanceModel.<AddExpensesFromPartiesAndGarrisons>g__IsValidActiveParty|58_0(warPartyComponent.MobileParty, ref CS$<>8__locals1);
						if (!flag9)
						{
							int num4 = this.AddPartyExpense(warPartyComponent.MobileParty, clan, goldChange, applyWithdrawals);
							explainedNumber.Add((float)num4, TKClanFinanceModel._partyExpensesStr, warPartyComponent.Name);
						}
					}
				}
				bool flag10 = clan.Fiefs != null;
				if (flag10)
				{
					foreach (Town town in clan.Fiefs)
					{
						bool flag11 = town == null || town.GarrisonParty == null || !town.GarrisonParty.IsActive;
						if (!flag11)
						{
							int num5 = this.AddPartyExpense(town.GarrisonParty, clan, goldChange, applyWithdrawals);
							TextObject textObject = new TextObject("{=fsTBcLvA}{SETTLEMENT} Garrison", null);
							textObject.SetTextVariable("SETTLEMENT", town.Name);
							explainedNumber.Add((float)num5, TKClanFinanceModel._partyExpensesStr, textObject);
						}
					}
				}
				bool flag12 = !includeDetails;
				if (flag12)
				{
					goldChange.Add(explainedNumber.ResultNumber, TKClanFinanceModel._garrisonAndPartyExpenses, null);
				}
				else
				{
					goldChange.AddFromExplainedNumber(explainedNumber, TKClanFinanceModel._garrisonAndPartyExpenses);
				}
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0001EA34 File Offset: 0x0001CC34
		private int AddPartyExpense(MobileParty party, Clan clan, ExplainedNumber goldChange, bool applyWithdrawals)
		{
			bool flag = party == null || clan == null;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				int num = clan.Gold + (int)goldChange.ResultNumber;
				int num2 = num;
				int num3 = party.IsGarrison ? 12000 : 8000;
				bool flag2 = num < num3 && applyWithdrawals && clan != Clan.PlayerClan;
				if (flag2)
				{
					num2 = ((party.LeaderHero == null || party.LeaderHero.Gold >= 500) ? 0 : MathF.Min(num, 300));
				}
				int num4 = this.CalculatePartyWage(party, num2, applyWithdrawals);
				int num5 = (!party.IsLordParty || party.LeaderHero == null) ? party.PartyTradeGold : party.LeaderHero.Gold;
				bool flag3 = applyWithdrawals && num4 > 0;
				if (flag3)
				{
					bool isLordParty = party.IsLordParty;
					if (isLordParty)
					{
						bool flag4 = party.LeaderHero != null;
						if (flag4)
						{
							party.LeaderHero.Gold -= num4;
						}
						else
						{
							Clan actualClan = party.ActualClan;
							bool flag5 = ((actualClan != null) ? actualClan.Leader : null) != null;
							if (flag5)
							{
								party.ActualClan.Leader.Gold -= num4;
							}
						}
					}
					else
					{
						party.PartyTradeGold -= num4;
					}
				}
				int num6 = num5 - num4;
				bool flag6 = num6 >= this.PartyGoldLowerThreshold;
				if (flag6)
				{
					result = 0;
				}
				else
				{
					int num7 = this.PartyGoldLowerThreshold - num6;
					bool flag7 = applyWithdrawals && num7 > 0;
					if (flag7)
					{
						num7 = MathF.Min(num7, num2);
						bool flag8 = party.IsLordParty && party.LeaderHero != null;
						if (flag8)
						{
							party.LeaderHero.Gold += num7;
						}
						else
						{
							party.PartyTradeGold += num7;
						}
					}
					result = -num7;
				}
			}
			return result;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0001EC1C File Offset: 0x0001CE1C
		private int AddExpenseFromLeaderParty(Clan clan, ExplainedNumber goldChange, bool applyWithdrawals)
		{
			MobileParty mobileParty;
			if (clan == null)
			{
				mobileParty = null;
			}
			else
			{
				Hero leader = clan.Leader;
				mobileParty = ((leader != null) ? leader.PartyBelongedTo : null);
			}
			MobileParty mobileParty2 = mobileParty;
			bool flag = mobileParty2 == null;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				int num = clan.Gold + (int)goldChange.ResultNumber;
				bool flag2 = num < 3000 && applyWithdrawals && clan != Clan.PlayerClan;
				if (flag2)
				{
					num = 0;
				}
				result = -this.CalculatePartyWage(mobileParty2, num, applyWithdrawals);
			}
			return result;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0001EC94 File Offset: 0x0001CE94
		private int CalculatePartyWage(MobileParty mobileParty, int budget, bool applyWithdrawals)
		{
			int totalWage = mobileParty.TotalWage;
			int num = totalWage;
			if (applyWithdrawals)
			{
				num = MathF.Min(totalWage, budget);
				TKClanFinanceModel.ApplyMoraleEffect(mobileParty, totalWage, num);
			}
			return num;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0001ECC8 File Offset: 0x0001CEC8
		private static void ApplyMoraleEffect(MobileParty mobileParty, int wage, int paymentAmount)
		{
			bool flag;
			if (mobileParty != null && wage > 0 && paymentAmount >= 0)
			{
				Campaign campaign = Campaign.Current;
				object obj;
				if (campaign == null)
				{
					obj = null;
				}
				else
				{
					GameModels models = campaign.Models;
					obj = ((models != null) ? models.PartyMoraleModel : null);
				}
				flag = (obj == null);
			}
			else
			{
				flag = true;
			}
			bool flag2 = flag;
			if (flag2)
			{
				mobileParty.HasUnpaidWages = 0f;
			}
			else
			{
				bool flag3 = paymentAmount < wage;
				bool flag4 = flag3;
				if (flag4)
				{
					PartyMoraleModel partyMoraleModel = Campaign.Current.Models.PartyMoraleModel;
					float num = 1f - (float)paymentAmount / (float)wage;
					num = MathF.Clamp(num, 0f, 1f);
					float num2 = (float)partyMoraleModel.GetDailyNoWageMoralePenalty(mobileParty);
					float num3 = num2 * num;
					bool flag5 = mobileParty.HasUnpaidWages < num;
					if (flag5)
					{
						float num4 = num - mobileParty.HasUnpaidWages;
						num3 += num2 * num4;
					}
					mobileParty.RecentEventsMorale += num3;
					mobileParty.HasUnpaidWages = num;
					MBTextManager.SetTextVariable("reg1", MathF.Round(MathF.Abs(num3), 1));
					bool flag6 = mobileParty == MobileParty.MainParty;
					if (flag6)
					{
						MBInformationManager.AddQuickInformation(GameTexts.FindText("str_party_loses_moral_due_to_insufficent_funds", null), 0, null, "");
					}
				}
				else
				{
					mobileParty.HasUnpaidWages = 0f;
				}
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0001EDF8 File Offset: 0x0001CFF8
		private void AddExpensesForHiredMercenaries(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals)
		{
			Kingdom kingdom = clan.Kingdom;
			bool flag = kingdom == null;
			if (!flag)
			{
				float num = TKClanFinanceModel.CalculateShareFactor(clan);
				bool flag2 = kingdom.MercenaryWallet >= 0;
				if (!flag2)
				{
					int num2 = (int)((double)(-(double)kingdom.MercenaryWallet) * (double)num);
					TKClanFinanceModel.ApplyShareForExpenses(clan, ref goldChange, applyWithdrawals, num2, TKClanFinanceModel._mercenaryExpensesStr);
					bool flag3 = !applyWithdrawals;
					if (!flag3)
					{
						int mercenaryWallet = kingdom.MercenaryWallet;
						kingdom.SetMercenaryWallet(mercenaryWallet + num2);
					}
				}
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0001EE70 File Offset: 0x0001D070
		private static void ApplyShareForExpenses(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals, int expenseShare, TextObject mercenaryExpensesStr)
		{
			if (applyWithdrawals)
			{
				int num = (int)((double)clan.Gold + (double)goldChange.ResultNumber);
				bool flag = expenseShare > num;
				if (flag)
				{
					int num2 = expenseShare - num;
					expenseShare = num;
					clan.DebtToKingdom += num2;
				}
			}
			goldChange.Add((float)(-(float)expenseShare), mercenaryExpensesStr, null);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0001EEC4 File Offset: 0x0001D0C4
		private void AddExpensesForTributes(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals)
		{
			Kingdom kingdom = clan.Kingdom;
			bool flag = kingdom == null;
			if (!flag)
			{
				float num = TKClanFinanceModel.CalculateShareFactor(clan);
				bool flag2 = kingdom.TributeWallet >= 0;
				if (!flag2)
				{
					int num2 = (int)((double)(-(double)kingdom.TributeWallet) * (double)num);
					TKClanFinanceModel.ApplyShareForExpenses(clan, ref goldChange, applyWithdrawals, num2, TKClanFinanceModel._tributeExpensesStr);
					bool flag3 = !applyWithdrawals;
					if (!flag3)
					{
						kingdom.TributeWallet += num2;
						bool flag4 = clan != Clan.PlayerClan;
						if (!flag4)
						{
							CampaignEventDispatcher.Instance.OnPlayerEarnedGoldFromAsset(4, num2);
						}
					}
				}
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0001EF58 File Offset: 0x0001D158
		private void AddExpensesForAutoRecruitment(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals = false)
		{
			int num = clan.AutoRecruitmentExpenses / 5;
			if (applyWithdrawals)
			{
				clan.AutoRecruitmentExpenses -= num;
			}
			goldChange.Add((float)(-(float)num), TKClanFinanceModel._autoRecruitmentStr, null);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0001EF94 File Offset: 0x0001D194
		private void AddPaymentForDebts(Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals)
		{
			bool flag = clan.Kingdom == null || clan.DebtToKingdom <= 0;
			if (!flag)
			{
				int num = clan.DebtToKingdom;
				if (applyWithdrawals)
				{
					num = MathF.Min(num, (int)((double)clan.Gold + (double)goldChange.ResultNumber));
					clan.DebtToKingdom -= num;
				}
				goldChange.Add((float)(-(float)num), TKClanFinanceModel._debtStr, null);
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0001F004 File Offset: 0x0001D204
		private int AddIncomeFromParty(MobileParty party, Clan clan, ref ExplainedNumber goldChange, bool applyWithdrawals)
		{
			bool flag = party == null || clan == null || !party.IsActive || party.LeaderHero == clan.Leader;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				bool flag2 = party.IsLordParty || party.IsGarrison || party.IsCaravan;
				bool flag3 = !flag2;
				if (flag3)
				{
					result = 0;
				}
				else
				{
					int num = (!party.IsLordParty || party.LeaderHero == null) ? party.PartyTradeGold : party.LeaderHero.Gold;
					int num2 = 0;
					bool flag4 = num > 10000;
					if (flag4)
					{
						num2 = (num - 10000) / 10;
						bool flag5 = applyWithdrawals && num2 > 0;
						if (flag5)
						{
							this.RemovePartyGold(party, num2);
							bool flag6 = party.LeaderHero != null;
							if (flag6)
							{
								SkillLevelingManager.OnTradeProfitMade(party.LeaderHero, num2);
							}
							bool flag7;
							if (party.IsCaravan)
							{
								PartyBase party2 = party.Party;
								object obj;
								if (party2 == null)
								{
									obj = null;
								}
								else
								{
									Hero owner = party2.Owner;
									obj = ((owner != null) ? owner.Clan : null);
								}
								flag7 = (obj != null);
							}
							else
							{
								flag7 = false;
							}
							bool flag8 = flag7;
							if (flag8)
							{
								Clan clan2 = party.Party.Owner.Clan;
								bool flag9 = clan2.Leader != null && clan2.Leader.GetPerkValue(DefaultPerks.Trade.GreatInvestor);
								if (flag9)
								{
									clan2.AddRenown(DefaultPerks.Trade.GreatInvestor.PrimaryBonus, true);
								}
							}
							bool flag10 = clan == Clan.PlayerClan && party.IsCaravan;
							if (flag10)
							{
								CampaignEventDispatcher.Instance.OnPlayerEarnedGoldFromAsset(1, num2);
							}
						}
					}
					result = num2;
				}
			}
			return result;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0001F198 File Offset: 0x0001D398
		private void RemovePartyGold(MobileParty party, int share)
		{
			bool flag = party.IsLordParty && party.LeaderHero != null;
			if (flag)
			{
				party.LeaderHero.Gold -= share;
			}
			else
			{
				party.PartyTradeGold -= share;
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0001F3AC File Offset: 0x0001D5AC
		[CompilerGenerated]
		internal static bool <AddIncomeFromParties>g__IsValidPartyForIncome|53_0(MobileParty mobileParty, ref TKClanFinanceModel.<>c__DisplayClass53_0 A_1)
		{
			bool flag = mobileParty == null;
			return !flag && (mobileParty.IsActive && mobileParty.LeaderHero != A_1.clanLeader) && (mobileParty.IsLordParty || mobileParty.IsGarrison || mobileParty.IsCaravan);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0001F3FC File Offset: 0x0001D5FC
		[CompilerGenerated]
		internal static bool <AddExpensesFromPartiesAndGarrisons>g__IsValidActiveParty|58_0(MobileParty mobileParty, ref TKClanFinanceModel.<>c__DisplayClass58_0 A_1)
		{
			return mobileParty != null && mobileParty.IsActive && mobileParty.LeaderHero != A_1.clanLeader;
		}

		// Token: 0x040000F2 RID: 242
		private static readonly TextObject _townTaxStr = new TextObject("{=TLuaPAIO}{A0} Taxes", null);

		// Token: 0x040000F3 RID: 243
		private static readonly TextObject _partyIncomeStr = new TextObject("{=uuyso3mg}Income from Parties", null);

		// Token: 0x040000F4 RID: 244
		private static readonly TextObject _caravanIncomeStr = new TextObject("{=qyahMgD3}Caravan ({A0})", null);

		// Token: 0x040000F5 RID: 245
		private static readonly TextObject _projectsIncomeStr = new TextObject("{=uixuohBp}Settlement Projects", null);

		// Token: 0x040000F6 RID: 246
		private static readonly TextObject _partyExpensesStr = new TextObject("{=dZDFxUvU}{A0}", null);

		// Token: 0x040000F7 RID: 247
		private static readonly TextObject _shopIncomeStr = new TextObject("{=0g7MZCAK}Workshop Income", null);

		// Token: 0x040000F8 RID: 248
		private static readonly TextObject _shopExpenseStr = new TextObject("{=cSuNR48H}Workshop Expense", null);

		// Token: 0x040000F9 RID: 249
		private static readonly TextObject _mercenaryStr = new TextObject("{=qcaaJLhx}Mercenary Contract", null);

		// Token: 0x040000FA RID: 250
		private static readonly TextObject _mercenaryExpensesStr = new TextObject("{=5aElrlUt}Payment to Mercenaries", null);

		// Token: 0x040000FB RID: 251
		private static readonly TextObject _tributeExpensesStr = new TextObject("{=AtFv5RMW}Tribute Payments", null);

		// Token: 0x040000FC RID: 252
		private static readonly TextObject _tributeIncomeStr = new TextObject("{=rhfgzKtA}Tribute from {A0}", null);

		// Token: 0x040000FD RID: 253
		private static readonly TextObject _tributeIncomes = new TextObject("{=tributeIncome}Tribute Income", null);

		// Token: 0x040000FE RID: 254
		private static readonly TextObject _settlementIncome = new TextObject("{=AewK9qME}Settlement Income", null);

		// Token: 0x040000FF RID: 255
		private static readonly TextObject _mainPartywageStr = new TextObject("{=YkZKXsIn}Main party wages", null);

		// Token: 0x04000100 RID: 256
		private static readonly TextObject _townTradeTaxStr = new TextObject("{=dfwCjiRx}Trade Tax from {A0}", null);

		// Token: 0x04000101 RID: 257
		private static readonly TextObject _financialHelpStr = new TextObject("{=E3BsEDav}Financial Help for Parties", null);

		// Token: 0x04000102 RID: 258
		private static readonly TextObject _scutageTaxStr = new TextObject("{=RuHaC2Ck}Scutage Tax", null);

		// Token: 0x04000103 RID: 259
		private static readonly TextObject _caravanAndPartyIncome = new TextObject("{=8iLzK3Y4}Caravan and Party Income", null);

		// Token: 0x04000104 RID: 260
		private static readonly TextObject _garrisonAndPartyExpenses = new TextObject("{=ChUDSiJw}Garrison and Party Expense", null);

		// Token: 0x04000105 RID: 261
		private static readonly TextObject _debtStr = new TextObject("{=U3LdMEXb}Debts", null);

		// Token: 0x04000106 RID: 262
		private static readonly TextObject _kingdomSupport = new TextObject("{=essaRvXP}King's support", null);

		// Token: 0x04000107 RID: 263
		private static readonly TextObject _kingdomBudgetStr = new TextObject("{=7uzvI8e8}Kingdom Budget Expense", null);

		// Token: 0x04000108 RID: 264
		private static readonly TextObject _tariffTaxStr = new TextObject("{=wVMPdc8J}{A0}'s tariff", null);

		// Token: 0x04000109 RID: 265
		private static readonly TextObject _autoRecruitmentStr = new TextObject("{=6gvDrbe7}Recruitment Expense", null);

		// Token: 0x0400010A RID: 266
		private static readonly TextObject _alley = new TextObject("{=UQc6zg1Q}Owned Alleys", null);

		// Token: 0x0400010B RID: 267
		private static readonly TextObject _supportKing = new TextObject("{=WrJSUsBe}Support to king", null);

		// Token: 0x0400010C RID: 268
		private static readonly TextObject _workshopExpenseStr = new TextObject("{=oNgwQTTV}Workshop Expense", null);

		// Token: 0x0400010D RID: 269
		private const int PartyGoldIncomeThreshold = 13000;

		// Token: 0x0400010E RID: 270
		private const int payGarrisonWagesTreshold = 12000;

		// Token: 0x0400010F RID: 271
		private const int payClanPartiesTreshold = 8000;

		// Token: 0x04000110 RID: 272
		private const int payLeaderPartyWageTreshold = 3000;

		// Token: 0x04000111 RID: 273
		private const float VillageTax = 0.05f;
	}
}
