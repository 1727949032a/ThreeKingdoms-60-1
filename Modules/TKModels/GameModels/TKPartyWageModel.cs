using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x0200006D RID: 109
	public class TKPartyWageModel : PartyWageModel
	{
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00022CF3 File Offset: 0x00020EF3
		public override int MaxWage
		{
			get
			{
				return 100000;
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00022CFC File Offset: 0x00020EFC
		public override int GetCharacterWage(CharacterObject character)
		{
			int num;
			switch (character.Tier)
			{
			case 0:
				num = 1;
				break;
			case 1:
				num = 2;
				break;
			case 2:
				num = 3;
				break;
			case 3:
				num = 5;
				break;
			case 4:
				num = 8;
				break;
			case 5:
				num = 12;
				break;
			case 6:
				num = 17;
				break;
			case 7:
				num = 23;
				break;
			case 8:
				num = 30;
				break;
			case 9:
				num = 38;
				break;
			default:
				num = 25;
				break;
			}
			bool flag = character.Occupation == 2;
			if (flag)
			{
				num = (int)((float)num * 1.5f);
			}
			return num;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00022D98 File Offset: 0x00020F98
		public override ExplainedNumber GetTotalWage(MobileParty mobileParty, bool includeDescriptions = false)
		{
			bool flag = mobileParty == null || mobileParty.MemberRoster == null || mobileParty.MemberRoster.Count == 0;
			ExplainedNumber result;
			if (flag)
			{
				result = new ExplainedNumber(0f, includeDescriptions, null);
			}
			else
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int infantry = 0;
				int mounted = 0;
				int ranged = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				int num8 = 0;
				int caravanGuard = 0;
				int mercenary = 0;
				bool flag2 = !mobileParty.HasPerk(DefaultPerks.Steward.AidCorps, false);
				int totalRegulars = mobileParty.MemberRoster.TotalRegulars;
				Hero leaderHero = mobileParty.LeaderHero;
				for (int i = 0; i < mobileParty.MemberRoster.Count; i++)
				{
					TroopRosterElement elementCopyAtIndex = mobileParty.MemberRoster.GetElementCopyAtIndex(i);
					CharacterObject character = elementCopyAtIndex.Character;
					bool flag3 = character == null;
					if (!flag3)
					{
						int payCount = flag2 ? elementCopyAtIndex.Number : (elementCopyAtIndex.Number - elementCopyAtIndex.WoundedNumber);
						int number = elementCopyAtIndex.Number;
						int troopWage = character.TroopWage;
						bool isHero = character.IsHero;
						if (isHero)
						{
							this.CalculateHeroWage(character, leaderHero, ref num3);
						}
						else
						{
							this.CalculateRegularTroopWageAndCount(character, troopWage, payCount, number, ref num, ref num2, ref num3, ref num6, ref num7, ref num8, ref infantry, ref mounted, ref ranged, ref num4, ref num5, ref caravanGuard, ref mercenary);
						}
					}
				}
				ExplainedNumber explainedNumber = default(ExplainedNumber);
				int num9 = num + num2 + num3;
				bool flag4 = leaderHero != null && leaderHero.GetPerkValue(DefaultPerks.Roguery.DeepPockets);
				if (flag4)
				{
					num9 -= num6 + num7 + num8;
					explainedNumber.Add((float)(num6 + num7 + num8), null, null);
					PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Roguery.DeepPockets, leaderHero.CharacterObject, false, ref explainedNumber);
				}
				bool flag5 = mobileParty.HasPerk(DefaultPerks.Crossbow.PickedShots, false) && num4 > 0;
				if (flag5)
				{
					float num10 = (float)num5 * DefaultPerks.Crossbow.PickedShots.PrimaryBonus;
					num9 += (int)num10;
				}
				ExplainedNumber explainedNumber2;
				explainedNumber2..ctor((float)num9, includeDescriptions, null);
				ExplainedNumber buildingFactor;
				buildingFactor..ctor(1f, false, null);
				this.CalculateGarrisonWageBonus(mobileParty, infantry, mounted, ranged, totalRegulars, ref explainedNumber2, ref buildingFactor);
				explainedNumber2.Add(explainedNumber.ResultNumber, null, null);
				this.AddMilitaryCoronaePolicyBonus(mobileParty, leaderHero, ref explainedNumber2);
				this.AddTradeAndMercenaryPerkBonus(mobileParty, caravanGuard, mercenary, totalRegulars, ref explainedNumber2);
				this.AddCommonWageBonusFactors(mobileParty, buildingFactor, ref explainedNumber2);
				this.AddYiGuCulturalWageBonus(mobileParty, ref explainedNumber2);
				result = explainedNumber2;
			}
			return result;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00023000 File Offset: 0x00021200
		private void AddYiGuCulturalWageBonus(MobileParty mobileParty, ref ExplainedNumber totalWage)
		{
			bool flag = ((mobileParty != null) ? mobileParty.Party : null) == null;
			if (!flag)
			{
				bool flag2 = mobileParty.IsLordParty && PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.JizhouWageIncreaseFeat);
				if (flag2)
				{
					totalWage.AddFactor(YiguCulturalFeats.JizhouWageIncreaseFeat.EffectBonus, TKPartyWageModel.CultureText);
				}
				bool flag3 = mobileParty.IsGarrison && PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.YouzhouGarrisonWageFeat);
				if (flag3)
				{
					totalWage.AddFactor(YiguCulturalFeats.YouzhouGarrisonWageFeat.EffectBonus, TKPartyWageModel.CultureText);
				}
				bool flag4 = mobileParty.IsLordParty && PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.BingzhouPartyWageFeat);
				if (flag4)
				{
					totalWage.AddFactor(YiguCulturalFeats.BingzhouPartyWageFeat.EffectBonus, TKPartyWageModel.CultureText);
				}
				bool flag5 = mobileParty.IsLordParty && PartyBaseHelper.HasFeat(mobileParty.Party, YiguCulturalFeats.SiliPartyWageFeat);
				if (flag5)
				{
					totalWage.AddFactor(YiguCulturalFeats.SiliPartyWageFeat.EffectBonus, TKPartyWageModel.CultureText);
				}
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00023104 File Offset: 0x00021304
		private void CalculateHeroWage(CharacterObject heroTroop, Hero partyLeader, ref int highTierWage)
		{
			Hero heroObject = heroTroop.HeroObject;
			bool flag;
			if (heroObject != null)
			{
				Hero hero = heroObject;
				Clan clan = heroObject.Clan;
				flag = (hero == ((clan != null) ? clan.Leader : null));
			}
			else
			{
				flag = true;
			}
			bool flag2 = flag;
			if (!flag2)
			{
				bool flag3 = partyLeader != null && partyLeader.GetPerkValue(DefaultPerks.Steward.PaidInPromise);
				if (flag3)
				{
					highTierWage += MathF.Round((float)heroTroop.TroopWage * (1f + DefaultPerks.Steward.PaidInPromise.PrimaryBonus));
				}
				else
				{
					highTierWage += heroTroop.TroopWage;
				}
			}
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00023184 File Offset: 0x00021384
		private void CalculateRegularTroopWageAndCount(CharacterObject troop, int singleWage, int payCount, int fullCount, ref int lowTierWage, ref int midTierWage, ref int highTierWage, ref int bandit13, ref int bandit4, ref int bandit5Plus, ref int infantry, ref int mounted, ref int ranged, ref int eliteRanged, ref int eliteRangedWage, ref int caravanGuard, ref int mercenary)
		{
			bool flag = troop.Tier < 4;
			if (flag)
			{
				lowTierWage += singleWage * payCount;
				CultureObject culture = troop.Culture;
				bool flag2 = culture != null && culture.IsBandit;
				if (flag2)
				{
					bandit13 += singleWage * fullCount;
				}
			}
			else
			{
				bool flag3 = troop.Tier == 4;
				if (flag3)
				{
					midTierWage += singleWage * payCount;
					CultureObject culture = troop.Culture;
					bool flag4 = culture != null && culture.IsBandit;
					if (flag4)
					{
						bandit4 += singleWage * fullCount;
					}
				}
				else
				{
					bool flag5 = troop.Tier > 4;
					if (flag5)
					{
						highTierWage += singleWage * payCount;
						CultureObject culture = troop.Culture;
						bool flag6 = culture != null && culture.IsBandit;
						if (flag6)
						{
							bandit5Plus += singleWage * fullCount;
						}
					}
				}
			}
			bool isInfantry = troop.IsInfantry;
			if (isInfantry)
			{
				infantry += payCount;
			}
			bool isMounted = troop.IsMounted;
			if (isMounted)
			{
				mounted += payCount;
			}
			bool isRanged = troop.IsRanged;
			if (isRanged)
			{
				ranged += payCount;
				bool flag7 = troop.Tier >= 4;
				if (flag7)
				{
					eliteRanged += payCount;
					eliteRangedWage += singleWage * fullCount;
				}
			}
			bool flag8 = troop.Occupation == 30;
			if (flag8)
			{
				caravanGuard += fullCount;
			}
			bool flag9 = troop.Occupation == 2;
			if (flag9)
			{
				mercenary += fullCount;
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x000232E4 File Offset: 0x000214E4
		private void CalculateGarrisonWageBonus(MobileParty mobileParty, int infantry, int mounted, int ranged, int totalTroops, ref ExplainedNumber totalWage, ref ExplainedNumber buildingFactor)
		{
			bool flag;
			if (mobileParty.IsGarrison)
			{
				Settlement currentSettlement = mobileParty.CurrentSettlement;
				flag = (((currentSettlement != null) ? currentSettlement.Town : null) == null);
			}
			else
			{
				flag = true;
			}
			bool flag2 = flag;
			if (!flag2)
			{
				Settlement currentSettlement2 = mobileParty.CurrentSettlement;
				Town town = currentSettlement2.Town;
				float num = (float)MathF.Max(1, totalTroops);
				bool isTown = currentSettlement2.IsTown;
				if (isTown)
				{
					PerkHelper.AddPerkBonusForTown(DefaultPerks.OneHanded.MilitaryTradition, town, ref totalWage);
					PerkHelper.AddPerkBonusForTown(DefaultPerks.TwoHanded.Berserker, town, ref totalWage);
					PerkHelper.AddPerkBonusForTown(DefaultPerks.Bow.HunterClan, town, ref totalWage);
					this.CalculatePartialGarrisonWageReduction((float)infantry / num, mobileParty, DefaultPerks.Polearm.StandardBearer, ref totalWage, true);
					this.CalculatePartialGarrisonWageReduction((float)mounted / num, mobileParty, DefaultPerks.Riding.CavalryTactics, ref totalWage, true);
					this.CalculatePartialGarrisonWageReduction((float)ranged / num, mobileParty, DefaultPerks.Crossbow.PeasantLeader, ref totalWage, true);
				}
				else
				{
					bool isCastle = currentSettlement2.IsCastle;
					if (isCastle)
					{
						PerkHelper.AddPerkBonusForTown(DefaultPerks.Steward.StiffUpperLip, town, ref totalWage);
					}
				}
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Steward.DrillSergant, town, ref totalWage);
				foreach (Building building in town.Buildings)
				{
					float buildingEffectAmount = building.GetBuildingEffectAmount(17);
					bool flag3 = (double)buildingEffectAmount > 0.0;
					if (flag3)
					{
						buildingFactor.AddFactor(-(buildingEffectAmount / 100f), building.Name);
					}
				}
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00023454 File Offset: 0x00021654
		private void CalculatePartialGarrisonWageReduction(float troopRatio, MobileParty mobileParty, PerkObject perk, ref ExplainedNumber garrisonWageReductionMultiplier, bool isSecondaryEffect)
		{
			bool flag = (double)troopRatio <= 0.0 || mobileParty.CurrentSettlement.Town.Governor == null || !PerkHelper.GetPerkValueForTown(perk, mobileParty.CurrentSettlement.Town);
			if (!flag)
			{
				garrisonWageReductionMultiplier.AddFactor(isSecondaryEffect ? (perk.SecondaryBonus * troopRatio) : (perk.PrimaryBonus * troopRatio), perk.Name);
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x000234C4 File Offset: 0x000216C4
		private void AddMilitaryCoronaePolicyBonus(MobileParty mobileParty, Hero leader, ref ExplainedNumber totalWage)
		{
			float num = 0f;
			bool flag;
			if (leader != null)
			{
				Clan clan = leader.Clan;
				if (clan != null && clan.Kingdom != null && !clan.IsUnderMercenaryService)
				{
					flag = leader.Clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.MilitaryCoronae);
					goto IL_41;
				}
			}
			flag = false;
			IL_41:
			bool flag2 = flag;
			if (flag2)
			{
				num = 0.1f;
			}
			totalWage.AddFactor(num, DefaultPolicies.MilitaryCoronae.Name);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00023530 File Offset: 0x00021730
		private void AddTradeAndMercenaryPerkBonus(MobileParty mobileParty, int caravanGuard, int mercenary, int totalTroops, ref ExplainedNumber totalWage)
		{
			float num = (float)MathF.Max(1, totalTroops);
			bool flag = mobileParty.HasPerk(DefaultPerks.Trade.SwordForBarter, true);
			if (flag)
			{
				float num2 = (float)caravanGuard / num;
				bool flag2 = num2 > 0f;
				if (flag2)
				{
					totalWage.AddFactor(DefaultPerks.Trade.SwordForBarter.SecondaryBonus * num2, DefaultPerks.Trade.SwordForBarter.Name);
				}
			}
			bool flag3 = mobileParty.HasPerk(DefaultPerks.Steward.Contractors, false);
			if (flag3)
			{
				float num3 = (float)mercenary / num;
				bool flag4 = num3 > 0f;
				if (flag4)
				{
					totalWage.AddFactor(DefaultPerks.Steward.Contractors.PrimaryBonus * num3, DefaultPerks.Steward.Contractors.Name);
				}
			}
			bool flag5 = mobileParty.HasPerk(DefaultPerks.Trade.MercenaryConnections, true);
			if (flag5)
			{
				float num4 = (float)mercenary / num;
				bool flag6 = num4 > 0f;
				if (flag6)
				{
					totalWage.AddFactor(DefaultPerks.Trade.MercenaryConnections.SecondaryBonus * num4, DefaultPerks.Trade.MercenaryConnections.Name);
				}
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0002361C File Offset: 0x0002181C
		private void AddCommonWageBonusFactors(MobileParty mobileParty, ExplainedNumber buildingFactor, ref ExplainedNumber totalWage)
		{
			totalWage.AddFactor(buildingFactor.ResultNumber - 1f, TKPartyWageModel.BuildingEffects);
			bool flag = mobileParty.HasPerk(DefaultPerks.Steward.Frugal, false);
			if (flag)
			{
				totalWage.AddFactor(DefaultPerks.Steward.Frugal.PrimaryBonus, DefaultPerks.Steward.Frugal.Name);
			}
			bool flag2 = mobileParty.Army != null && mobileParty.HasPerk(DefaultPerks.Steward.EfficientCampaigner, true);
			if (flag2)
			{
				totalWage.AddFactor(DefaultPerks.Steward.EfficientCampaigner.SecondaryBonus, DefaultPerks.Steward.EfficientCampaigner.Name);
			}
			bool flag3 = mobileParty.SiegeEvent != null && mobileParty.SiegeEvent.BesiegerCamp.HasInvolvedPartyForEventType(mobileParty.Party, 5) && mobileParty.HasPerk(DefaultPerks.Steward.MasterOfWarcraft, false);
			if (flag3)
			{
				totalWage.AddFactor(DefaultPerks.Steward.MasterOfWarcraft.PrimaryBonus, DefaultPerks.Steward.MasterOfWarcraft.Name);
			}
			bool flag4 = mobileParty.EffectiveQuartermaster != null;
			if (flag4)
			{
				PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.Steward.PriceOfLoyalty, mobileParty.EffectiveQuartermaster.CharacterObject, DefaultSkills.Steward, true, ref totalWage, Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus);
			}
			bool flag5 = mobileParty.CurrentSettlement != null && mobileParty.LeaderHero != null && mobileParty.LeaderHero.GetPerkValue(DefaultPerks.Trade.ContentTrades);
			if (flag5)
			{
				totalWage.AddFactor(DefaultPerks.Trade.ContentTrades.SecondaryBonus, DefaultPerks.Trade.ContentTrades.Name);
			}
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00023780 File Offset: 0x00021980
		public override int GetTroopRecruitmentCost(CharacterObject troop, Hero buyerHero, bool withoutItemCost = false)
		{
			int result;
			try
			{
				bool flag = troop == null;
				if (flag)
				{
					result = 10;
				}
				else
				{
					int level = troop.Level;
					if (!true)
					{
					}
					int num;
					if (level <= 21)
					{
						if (level <= 11)
						{
							if (level > 1)
							{
								if (level > 6)
								{
									num = 50;
								}
								else
								{
									num = 20;
								}
							}
							else
							{
								num = 10;
							}
						}
						else if (level > 16)
						{
							num = 200;
						}
						else
						{
							num = 100;
						}
					}
					else if (level <= 31)
					{
						if (level > 26)
						{
							num = 600;
						}
						else
						{
							num = 400;
						}
					}
					else if (level > 36)
					{
						num = 1500;
					}
					else
					{
						num = 1000;
					}
					if (!true)
					{
					}
					int num2 = num;
					bool flag2 = troop.Equipment.Horse.Item != null && !withoutItemCost;
					if (flag2)
					{
						num2 += ((troop.Level < 26) ? 150 : 500);
					}
					Occupation occupation = troop.Occupation;
					bool flag3 = occupation == 2 || occupation == 27 || occupation == 30;
					bool flag4 = flag3;
					bool flag5 = flag4;
					if (flag5)
					{
						num2 = MathF.Round((float)num2 * 2f);
					}
					bool flag6 = buyerHero != null;
					if (flag6)
					{
						ExplainedNumber explainedNumber;
						explainedNumber..ctor(1f, false, null);
						this.AddHeadHunterPerkBonus(troop, buyerHero, ref explainedNumber);
						this.AddInfantryRelatedBonus(troop, buyerHero, ref explainedNumber);
						this.AddRangedRelatedBonus(troop, buyerHero, ref explainedNumber);
						this.AddMountedRelatedBonus(troop, buyerHero, ref explainedNumber);
						this.AddFrugalStewardPerkBonus(buyerHero, ref explainedNumber);
						this.AddMercenaryNegotiateBonus(flag4, buyerHero, ref explainedNumber);
						num2 = MathF.Max(1, MathF.Round((float)num2 * explainedNumber.ResultNumber));
					}
					result = num2;
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
				result = 10;
			}
			return result;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0002395C File Offset: 0x00021B5C
		private void AddHeadHunterPerkBonus(CharacterObject troop, Hero hero, ref ExplainedNumber costFactor)
		{
			bool flag = troop.Tier >= 2 && hero.GetPerkValue(DefaultPerks.Throwing.HeadHunter);
			if (flag)
			{
				costFactor.AddFactor(DefaultPerks.Throwing.HeadHunter.SecondaryBonus, null);
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0002399C File Offset: 0x00021B9C
		private void AddInfantryRelatedBonus(CharacterObject troop, Hero hero, ref ExplainedNumber costFactor)
		{
			bool flag = !troop.IsInfantry;
			if (!flag)
			{
				bool perkValue = hero.GetPerkValue(DefaultPerks.OneHanded.ChinkInTheArmor);
				if (perkValue)
				{
					SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.ForceVolunteer, hero.CharacterObject, ref costFactor, 1);
				}
				bool perkValue2 = hero.GetPerkValue(DefaultPerks.TwoHanded.ShowOfStrength);
				if (perkValue2)
				{
					costFactor.AddFactor(DefaultPerks.TwoHanded.ShowOfStrength.SecondaryBonus, null);
				}
				bool perkValue3 = hero.GetPerkValue(DefaultPerks.Polearm.HardyFrontline);
				if (perkValue3)
				{
					costFactor.AddFactor(DefaultPerks.Polearm.HardyFrontline.SecondaryBonus, null);
				}
				this.AddCulturalFeatBonus(hero, YiguCulturalFeats.YanzhouInfantryCostFeat, ref costFactor);
				this.AddCulturalFeatBonus(hero, YiguCulturalFeats.YizhouInfantryCostFeat, ref costFactor);
				this.AddCulturalFeatBonus(hero, YiguCulturalFeats.XuzhouInfantryCostFeat, ref costFactor);
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00023A50 File Offset: 0x00021C50
		private void AddRangedRelatedBonus(CharacterObject troop, Hero hero, ref ExplainedNumber costFactor)
		{
			bool flag = !troop.IsRanged;
			if (!flag)
			{
				bool perkValue = hero.GetPerkValue(DefaultPerks.Bow.RenownedArcher);
				if (perkValue)
				{
					SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.ArcherLeader, hero.CharacterObject, ref costFactor, 1);
				}
				bool perkValue2 = hero.GetPerkValue(DefaultPerks.Crossbow.Piercer);
				if (perkValue2)
				{
					costFactor.AddFactor(DefaultPerks.Crossbow.Piercer.SecondaryBonus, null);
				}
				bool flag2 = troop.IsCrossbowman();
				if (flag2)
				{
					this.AddCulturalFeatBonus(hero, YiguCulturalFeats.YongliangCavalryCostFeat, ref costFactor);
					this.AddCulturalFeatBonus(hero, YiguCulturalFeats.YouzhouCavalryCostFeat, ref costFactor);
				}
				bool flag3 = troop.IsArcher();
				if (flag3)
				{
					this.AddCulturalFeatBonus(hero, YiguCulturalFeats.JingzhouArcherCostFeat, ref costFactor);
					this.AddCulturalFeatBonus(hero, YiguCulturalFeats.YangzhouArcherCostFeat, ref costFactor);
				}
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00023B0C File Offset: 0x00021D0C
		private void AddMountedRelatedBonus(CharacterObject troop, Hero hero, ref ExplainedNumber costFactor)
		{
			bool flag = !troop.IsMounted;
			if (!flag)
			{
				this.AddCulturalFeatBonus(hero, YiguCulturalFeats.YouzhouCavalryCostFeat, ref costFactor);
				this.AddCulturalFeatBonus(hero, YiguCulturalFeats.YongliangCavalryCostFeat, ref costFactor);
				this.AddCulturalFeatBonus(hero, YiguCulturalFeats.JiaozhouCavalryCostFeat, ref costFactor);
				this.AddCulturalFeatBonus(hero, YiguCulturalFeats.BingzhougCavalryCostFeat, ref costFactor);
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00023B64 File Offset: 0x00021D64
		private void AddFrugalStewardPerkBonus(Hero hero, ref ExplainedNumber costFactor)
		{
			bool flag = hero.IsPartyLeader && hero.GetPerkValue(DefaultPerks.Steward.Frugal);
			if (flag)
			{
				costFactor.AddFactor(DefaultPerks.Steward.Frugal.SecondaryBonus, null);
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00023BA0 File Offset: 0x00021DA0
		private void AddMercenaryNegotiateBonus(bool isMercenaryType, Hero hero, ref ExplainedNumber costFactor)
		{
			bool flag = !isMercenaryType;
			if (!flag)
			{
				bool perkValue = hero.GetPerkValue(DefaultPerks.Trade.SwordForBarter);
				if (perkValue)
				{
					costFactor.AddFactor(DefaultPerks.Trade.SwordForBarter.PrimaryBonus, null);
				}
				bool perkValue2 = hero.GetPerkValue(DefaultPerks.Charm.SlickNegotiator);
				if (perkValue2)
				{
					costFactor.AddFactor(DefaultPerks.Charm.SlickNegotiator.PrimaryBonus, null);
				}
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00023C00 File Offset: 0x00021E00
		private void AddCulturalFeatBonus(Hero hero, FeatObject feat, ref ExplainedNumber costFactor)
		{
			bool flag = hero.Culture.HasFeat(feat);
			if (flag)
			{
				costFactor.AddFactor(feat.EffectBonus, TKPartyWageModel.CultureText);
			}
		}

		// Token: 0x0400012B RID: 299
		private static readonly TextObject CultureText = GameTexts.FindText("str_culture", null);

		// Token: 0x0400012C RID: 300
		private static readonly TextObject BuildingEffects = GameTexts.FindText("str_building_effects", null);

		// Token: 0x0400012D RID: 301
		private const float MercenaryWageFactor = 1.5f;

		// Token: 0x0400012E RID: 302
		private const int DefaultTroopRecruitment = 10;
	}
}
