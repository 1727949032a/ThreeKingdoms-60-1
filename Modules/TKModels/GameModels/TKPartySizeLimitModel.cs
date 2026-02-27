using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Modules.HistoryKingdoms;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000069 RID: 105
	public class TKPartySizeLimitModel : PartySizeLimitModel
	{
		// Token: 0x0600023B RID: 571 RVA: 0x00020224 File Offset: 0x0001E424
		public override ExplainedNumber GetPartyMemberSizeLimit(PartyBase party, bool includeDescriptions = false)
		{
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(30f, includeDescriptions, null);
			bool flag = !party.IsMobile;
			ExplainedNumber result;
			if (flag)
			{
				result = explainedNumber;
			}
			else
			{
				bool isGarrison = party.MobileParty.IsGarrison;
				if (isGarrison)
				{
					explainedNumber..ctor(200f, includeDescriptions, null);
					float prosperity = party.MobileParty.CurrentSettlement.Town.Prosperity;
					int num = (int)Math.Round((double)(prosperity / 50f));
					explainedNumber.Add((float)num, new TextObject("经济承载修正", null), null);
					bool flag2 = party.Owner.Clan.Culture.HasFeat(YiguCulturalFeats.SiliGarrisonNumFeat);
					if (flag2)
					{
						explainedNumber.Add(YiguCulturalFeats.SiliGarrisonNumFeat.EffectBonus, new TextObject("文化", null), null);
					}
					explainedNumber.Add((float)this.GetTownBonus(party.MobileParty), this._townBonusText, null);
					this.GetLeadershipSkillLevelEffect(party.MobileParty, TKPartySizeLimitModel.LimitType.GarrisonPartySizeLimit, ref explainedNumber);
					this.AddGarrisonOwnerPerkEffects(party.MobileParty.CurrentSettlement, ref explainedNumber);
					this.AddSettlementProjectBonuses(party.MobileParty.Party, ref explainedNumber);
				}
				else
				{
					bool isCaravan = party.MobileParty.IsCaravan;
					if (isCaravan)
					{
						bool flag3 = party.MobileParty.Owner == Hero.MainHero;
						if (flag3)
						{
							explainedNumber.Add(10f, this._randomSizeBonusTemporary, null);
						}
						else
						{
							Hero owner = party.MobileParty.Owner;
							bool flag4 = ((owner != null) ? (owner.IsNotable ? 1 : 0) : 0) != 0;
							if (flag4)
							{
								explainedNumber.Add((float)(10 * (((double)party.MobileParty.Owner.Power < 100.0) ? 1 : (((double)party.MobileParty.Owner.Power < 200.0) ? 2 : 3))), this._randomSizeBonusTemporary, null);
							}
						}
					}
					else
					{
						bool isVillager = party.MobileParty.IsVillager;
						if (isVillager)
						{
							explainedNumber.Add(50f, this._randomSizeBonusTemporary, null);
						}
						else
						{
							explainedNumber = this.CalculateMobilePartyMemberSizeLimit(party.MobileParty, includeDescriptions);
							bool flag5 = party.LeaderHero != null && party.MobileParty.IsLordParty;
							if (flag5)
							{
								bool flag6 = party.LeaderHero.Culture.HasFeat(YiguCulturalFeats.SiliPartyNumFeat);
								if (flag6)
								{
									int num2 = party.Owner.Clan.Tier;
									num2++;
									explainedNumber.Add((float)num2 * YiguCulturalFeats.SiliPartyNumFeat.EffectBonus, new TextObject("文化", null), null);
								}
							}
							bool flag7 = HistoryKingdomsBehavior.IsSaviour && party == MobileParty.MainParty.Party;
							if (flag7)
							{
								explainedNumber.Add(15f, new TextObject("天命在我！", null), null);
							}
							try
							{
								MobileParty mobileParty = party.MobileParty;
								bool flag8;
								if (mobileParty == null)
								{
									flag8 = (null != null);
								}
								else
								{
									Hero leaderHero = mobileParty.LeaderHero;
									flag8 = (((leaderHero != null) ? leaderHero.Clan : null) != null);
								}
								bool flag9 = flag8 && !party.MobileParty.IsCaravan && party.MapFaction != null && party.MobileParty.IsLordParty && party.IsMobile && party.MemberRoster != null && party.MobileParty.MemberRoster.TotalManCount > 50 && party.LeaderHero != Hero.MainHero;
								if (flag9)
								{
									float resultNumber = explainedNumber.ResultNumber;
									float num3 = this.CalculatePartyCurrentSize(party.MobileParty.LeaderHero.Clan.Gold);
									float num4 = Math.Max(0f, (1f - num3) * resultNumber);
									bool flag10 = num4 > 0f;
									if (flag10)
									{
										explainedNumber.Add(-num4, new TextObject("AI动态平衡部队上限", null), null);
									}
								}
							}
							catch (Exception)
							{
								bool flag11 = party.LeaderHero != null;
								if (flag11)
								{
									TextObject name = party.LeaderHero.Name;
									InformationManager.DisplayMessage(new InformationMessage(((name != null) ? name.ToString() : null) + "正在思考用兵方略！"));
								}
							}
						}
					}
				}
				result = explainedNumber;
			}
			return result;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00020648 File Offset: 0x0001E848
		private int GetTownBonus(MobileParty party)
		{
			Settlement currentSettlement = party.CurrentSettlement;
			return (currentSettlement != null && currentSettlement.IsFortification && currentSettlement.IsTown) ? 200 : 0;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0002067C File Offset: 0x0001E87C
		private void GetLeadershipSkillLevelEffect(MobileParty party, TKPartySizeLimitModel.LimitType type, ref ExplainedNumber partySizeBonus)
		{
			Hero hero;
			if (!party.IsGarrison)
			{
				hero = party.LeaderHero;
			}
			else
			{
				Settlement currentSettlement = party.CurrentSettlement;
				if (currentSettlement == null)
				{
					hero = null;
				}
				else
				{
					Clan ownerClan = currentSettlement.OwnerClan;
					hero = ((ownerClan != null) ? ownerClan.Leader : null);
				}
			}
			Hero hero2 = hero;
			bool flag = hero2 == null || type != TKPartySizeLimitModel.LimitType.GarrisonPartySizeLimit;
			if (!flag)
			{
				SkillHelper.AddSkillBonusForCharacter(DefaultSkills.Leadership, DefaultSkillEffects.LeadershipGarrisonSizeBonus, hero2.CharacterObject, ref partySizeBonus, -1, true, 0);
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x000206E8 File Offset: 0x0001E8E8
		private void AddGarrisonOwnerPerkEffects(Settlement currentSettlement, ref ExplainedNumber result)
		{
			bool flag = currentSettlement == null || !currentSettlement.IsTown;
			if (!flag)
			{
				PerkHelper.AddPerkBonusForTown(DefaultPerks.OneHanded.CorpsACorps, currentSettlement.Town, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Leadership.VeteransRespect, currentSettlement.Town, ref result);
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00020730 File Offset: 0x0001E930
		private void AddSettlementProjectBonuses(PartyBase party, ref ExplainedNumber result)
		{
			bool flag = party.Owner == null;
			if (!flag)
			{
				Settlement currentSettlement = party.MobileParty.CurrentSettlement;
				bool flag2 = currentSettlement == null || (!currentSettlement.IsTown && !currentSettlement.IsCastle);
				if (!flag2)
				{
					foreach (Building building in currentSettlement.Town.Buildings)
					{
						float buildingEffectAmount = building.GetBuildingEffectAmount(0);
						bool flag3 = (double)buildingEffectAmount > 0.0;
						if (flag3)
						{
							result.Add(buildingEffectAmount, building.Name, null);
						}
					}
				}
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x000207F4 File Offset: 0x0001E9F4
		public override ExplainedNumber GetPartyPrisonerSizeLimit(PartyBase party, bool includeDescriptions = false)
		{
			bool isSettlement = party.IsSettlement;
			ExplainedNumber result;
			if (isSettlement)
			{
				result = this.CalculateSettlementPartyPrisonerSizeLimitInternal(party.Settlement, includeDescriptions);
			}
			else
			{
				result = this.CalculateMobilePartyPrisonerSizeLimitInternal(party, includeDescriptions);
			}
			return result;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0002082C File Offset: 0x0001EA2C
		public override int GetTierPartySizeEffect(int tier)
		{
			return (tier >= 1) ? (15 * tier) : 0;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0002084C File Offset: 0x0001EA4C
		public override int GetAssumedPartySizeForLordParty(Hero leaderHero, IFaction partyMapFaction, Clan actualClan)
		{
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(20f, false, this._baseSizeText);
			bool flag = leaderHero != null && leaderHero.Clan != null;
			if (flag)
			{
				this.CalculateBaseMemberSize(leaderHero, partyMapFaction, actualClan, ref explainedNumber);
				explainedNumber.Add((float)(leaderHero.GetSkillValue(DefaultSkills.Steward) / 4), this._quarterMasterText, null);
			}
			return (int)explainedNumber.BaseNumber;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x000208B8 File Offset: 0x0001EAB8
		private ExplainedNumber CalculateMobilePartyMemberSizeLimit(MobileParty party, bool includeDescriptions = false)
		{
			ExplainedNumber result;
			result..ctor(30f, includeDescriptions, this._baseSizeText);
			this.CalculateBaseMemberSize(party.LeaderHero, party.MapFaction, party.ActualClan, ref result);
			bool flag = party.EffectiveQuartermaster != null;
			if (flag)
			{
				result.Add((float)(party.EffectiveQuartermaster.GetSkillValue(DefaultSkills.Steward) / 4), this._quarterMasterText, null);
			}
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(party.LeaderHero);
			bool flag2 = heroActiveMilitaryOP != null;
			if (flag2)
			{
				TextObject textObject = new TextObject(OfficialPositionConstants.MILITARY_OFFICIAL_POSITION_FULL_NAME.Value, null);
				textObject.SetTextVariable("MILITARY_OP", heroActiveMilitaryOP.Name);
				result.Add((float)heroActiveMilitaryOP.PartySizeLimitBonus, heroActiveMilitaryOP.Name, null);
			}
			return result;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00020988 File Offset: 0x0001EB88
		private void CalculateBaseMemberSize(Hero partyLeader, IFaction partyMapFaction, Clan actualClan, ref ExplainedNumber result)
		{
			bool flag = partyLeader == null || partyMapFaction == null;
			if (!flag)
			{
				bool flag2 = partyMapFaction.IsKingdomFaction && partyLeader == partyMapFaction.Leader;
				if (flag2)
				{
					result.Add(20f, this._factionLeaderText, null);
				}
				bool perkValue = partyLeader.GetPerkValue(DefaultPerks.OneHanded.Prestige);
				if (perkValue)
				{
					result.Add(DefaultPerks.OneHanded.Prestige.SecondaryBonus, DefaultPerks.OneHanded.Prestige.Name, null);
				}
				bool perkValue2 = partyLeader.GetPerkValue(DefaultPerks.TwoHanded.Hope);
				if (perkValue2)
				{
					result.Add(DefaultPerks.TwoHanded.Hope.SecondaryBonus, DefaultPerks.TwoHanded.Hope.Name, null);
				}
				bool perkValue3 = partyLeader.GetPerkValue(DefaultPerks.Athletics.ImposingStature);
				if (perkValue3)
				{
					result.Add(DefaultPerks.Athletics.ImposingStature.SecondaryBonus, DefaultPerks.Athletics.ImposingStature.Name, null);
				}
				bool perkValue4 = partyLeader.GetPerkValue(DefaultPerks.Bow.MerryMen);
				if (perkValue4)
				{
					result.Add(DefaultPerks.Bow.MerryMen.PrimaryBonus, DefaultPerks.Bow.MerryMen.Name, null);
				}
				bool perkValue5 = partyLeader.GetPerkValue(DefaultPerks.Tactics.HordeLeader);
				if (perkValue5)
				{
					result.Add(DefaultPerks.Tactics.HordeLeader.PrimaryBonus, DefaultPerks.Tactics.HordeLeader.Name, null);
				}
				bool perkValue6 = partyLeader.GetPerkValue(DefaultPerks.Scouting.MountedScouts);
				if (perkValue6)
				{
					result.Add(DefaultPerks.Scouting.MountedScouts.SecondaryBonus, DefaultPerks.Scouting.MountedScouts.Name, null);
				}
				bool perkValue7 = partyLeader.GetPerkValue(DefaultPerks.Leadership.Authority);
				if (perkValue7)
				{
					result.Add(DefaultPerks.Leadership.Authority.SecondaryBonus, DefaultPerks.Leadership.Authority.Name, null);
				}
				bool perkValue8 = partyLeader.GetPerkValue(DefaultPerks.Leadership.UpliftingSpirit);
				if (perkValue8)
				{
					result.Add(DefaultPerks.Leadership.UpliftingSpirit.SecondaryBonus, DefaultPerks.Leadership.UpliftingSpirit.Name, null);
				}
				bool perkValue9 = partyLeader.GetPerkValue(DefaultPerks.Leadership.TalentMagnet);
				if (perkValue9)
				{
					result.Add(DefaultPerks.Leadership.TalentMagnet.PrimaryBonus, DefaultPerks.Leadership.TalentMagnet.Name, null);
				}
				bool flag3 = partyLeader.GetSkillValue(DefaultSkills.Leadership) > Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus && partyLeader.GetPerkValue(DefaultPerks.Leadership.UltimateLeader);
				if (flag3)
				{
					int num = partyLeader.GetSkillValue(DefaultSkills.Leadership) - Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus;
					result.Add((float)num * DefaultPerks.Leadership.UltimateLeader.PrimaryBonus, this._leadershipPerkUltimateLeaderBonusText, null);
				}
				bool flag4 = actualClan != null;
				if (flag4)
				{
					Hero leader = actualClan.Leader;
					bool flag5 = leader != null && leader.GetPerkValue(DefaultPerks.Leadership.LeaderOfMasses);
					if (flag5)
					{
						int num2 = 0;
						foreach (Settlement settlement in actualClan.Settlements)
						{
							bool isTown = settlement.IsTown;
							if (isTown)
							{
								num2++;
							}
						}
						float num3 = (float)num2 * DefaultPerks.Leadership.LeaderOfMasses.PrimaryBonus;
						bool flag6 = num3 > 0f;
						if (flag6)
						{
							result.Add(num3, DefaultPerks.Leadership.LeaderOfMasses.Name, null);
						}
					}
				}
				bool flag7 = partyLeader.Clan.Leader == partyLeader;
				if (flag7)
				{
					bool flag8 = partyLeader.Clan.Tier >= 5 && partyMapFaction.IsKingdomFaction && ((Kingdom)partyMapFaction).ActivePolicies.Contains(DefaultPolicies.NobleRetinues);
					if (flag8)
					{
						result.Add(40f, DefaultPolicies.NobleRetinues.Name, null);
					}
					bool flag9 = partyMapFaction.IsKingdomFaction && partyMapFaction.Leader == partyLeader && ((Kingdom)partyMapFaction).ActivePolicies.Contains(DefaultPolicies.RoyalGuard);
					if (flag9)
					{
						result.Add(60f, DefaultPolicies.RoyalGuard.Name, null);
					}
					bool flag10 = partyLeader.Clan.Tier > 0;
					if (flag10)
					{
						result.Add((float)(partyLeader.Clan.Tier * 20 + 8), this._clanTierText, null);
					}
				}
				else
				{
					bool flag11 = partyLeader.Clan.Tier > 0;
					if (flag11)
					{
						result.Add((float)(partyLeader.Clan.Tier * 20), this._clanTierText, null);
					}
				}
			}
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00020DC4 File Offset: 0x0001EFC4
		private ExplainedNumber CalculateSettlementPartyPrisonerSizeLimitInternal(Settlement settlement, bool includeDescriptions = false)
		{
			ExplainedNumber result;
			result..ctor(100f, includeDescriptions, this._baseSizeText);
			Town town = settlement.Town;
			int num = (town != null) ? town.GetWallLevel() : 0;
			bool flag = num > 0;
			if (flag)
			{
				result.Add((float)(num * 50), this._wallLevelBonusText, null);
			}
			return result;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00020E20 File Offset: 0x0001F020
		private ExplainedNumber CalculateMobilePartyPrisonerSizeLimitInternal(PartyBase party, bool includeDescriptions = false)
		{
			ExplainedNumber result;
			result..ctor(20f, includeDescriptions, this._baseSizeText);
			result.Add((float)this.GetCurrentPartySizeEffect(party) / 1.3f, this._currentPartySizeBonusText, null);
			this.AddMobilePartyLeaderPrisonerSizePerkEffects(party, ref result);
			return result;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00020E70 File Offset: 0x0001F070
		private int GetCurrentPartySizeEffect(PartyBase party)
		{
			return party.NumberOfHealthyMembers / 2;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00020E8C File Offset: 0x0001F08C
		private void AddMobilePartyLeaderPrisonerSizePerkEffects(PartyBase party, ref ExplainedNumber result)
		{
			bool flag = party.LeaderHero != null;
			if (flag)
			{
				bool perkValue = party.LeaderHero.GetPerkValue(DefaultPerks.TwoHanded.Terror);
				if (perkValue)
				{
					bool isMobile = party.IsMobile;
					if (isMobile)
					{
						SpecialityHelper.AddPerkBonusForSubCommander(SpecialityCollection.Warden, party.MobileParty, ref result, 1);
					}
				}
				bool perkValue2 = party.LeaderHero.GetPerkValue(DefaultPerks.Athletics.Stamina);
				if (perkValue2)
				{
					result.Add(DefaultPerks.Athletics.Stamina.SecondaryBonus, DefaultPerks.Athletics.Stamina.Name, null);
				}
				bool perkValue3 = party.LeaderHero.GetPerkValue(DefaultPerks.Roguery.Manhunter);
				if (perkValue3)
				{
					result.Add(DefaultPerks.Roguery.Manhunter.SecondaryBonus, DefaultPerks.Roguery.Manhunter.Name, null);
				}
				bool perkValue4 = party.LeaderHero.GetPerkValue(DefaultPerks.Scouting.VantagePoint);
				if (perkValue4)
				{
					result.Add(DefaultPerks.Scouting.VantagePoint.SecondaryBonus, DefaultPerks.Scouting.VantagePoint.Name, null);
				}
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00020F74 File Offset: 0x0001F174
		private float CalculatePartyCurrentSize(int clanGold)
		{
			bool flag = clanGold < 25000;
			float result;
			if (flag)
			{
				result = 0.4f;
			}
			else
			{
				bool flag2 = clanGold < 75000;
				if (flag2)
				{
					result = 0.6f;
				}
				else
				{
					bool flag3 = clanGold < 150000;
					if (flag3)
					{
						result = 0.8f;
					}
					else
					{
						bool flag4 = clanGold < 200000;
						if (flag4)
						{
							result = 0.9f;
						}
						else
						{
							result = 1f;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x04000113 RID: 275
		private const int BaseTierSize = 20;

		// Token: 0x04000114 RID: 276
		private const int BaseLeaderMobilePartySize = 20;

		// Token: 0x04000115 RID: 277
		private const int BaseMobilePartySize = 30;

		// Token: 0x04000116 RID: 278
		private const int BaseMobilePartyPrisonerSize = 20;

		// Token: 0x04000117 RID: 279
		private const int BaseSettlementPrisonerSize = 100;

		// Token: 0x04000118 RID: 280
		private const int BaseGarrisonPartySize = 200;

		// Token: 0x04000119 RID: 281
		private const int TownGarrisonSizeBonus = 200;

		// Token: 0x0400011A RID: 282
		private const int SettlementPrisonerSizeBonusPerWallLevel = 50;

		// Token: 0x0400011B RID: 283
		private readonly TextObject _baseSizeText = GameTexts.FindText("str_base_size", null);

		// Token: 0x0400011C RID: 284
		private readonly TextObject _wallLevelBonusText = GameTexts.FindText("str_map_tooltip_wall_level", null);

		// Token: 0x0400011D RID: 285
		private readonly TextObject _currentPartySizeBonusText = GameTexts.FindText("str_current_party_size_bonus", null);

		// Token: 0x0400011E RID: 286
		private readonly TextObject _townBonusText = GameTexts.FindText("str_town_bonus", null);

		// Token: 0x0400011F RID: 287
		private readonly TextObject _quarterMasterText = GameTexts.FindText("str_clan_role", "quartermaster");

		// Token: 0x04000120 RID: 288
		private readonly TextObject _factionLeaderText = GameTexts.FindText("str_faction_leader_bonus", null);

		// Token: 0x04000121 RID: 289
		private readonly TextObject _leadershipPerkUltimateLeaderBonusText = GameTexts.FindText("str_leadership_perk_bonus", null);

		// Token: 0x04000122 RID: 290
		private readonly TextObject _clanTierText = GameTexts.FindText("str_clan_tier_bonus", null);

		// Token: 0x04000123 RID: 291
		private readonly TextObject _randomSizeBonusTemporary = new TextObject("{=hynFV8jC}Extra size bonus (Perk-like Effect)", null);

		// Token: 0x020002D3 RID: 723
		private enum LimitType
		{
			// Token: 0x04000A7C RID: 2684
			MobilePartySizeLimit,
			// Token: 0x04000A7D RID: 2685
			GarrisonPartySizeLimit,
			// Token: 0x04000A7E RID: 2686
			PrisonerSizeLimit
		}
	}
}
