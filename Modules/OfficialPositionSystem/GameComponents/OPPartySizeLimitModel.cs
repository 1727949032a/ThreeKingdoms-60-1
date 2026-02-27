using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.GameComponents
{
	// Token: 0x02000184 RID: 388
	public class OPPartySizeLimitModel : DefaultPartySizeLimitModel
	{
		// Token: 0x06000BC3 RID: 3011 RVA: 0x0006C5A4 File Offset: 0x0006A7A4
		public override ExplainedNumber GetPartyMemberSizeLimit(PartyBase party, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.GetPartyMemberSizeLimit(party, includeDescriptions);
			bool isMobile = party.IsMobile;
			if (isMobile)
			{
				Hero leaderHero = party.LeaderHero;
				bool flag = leaderHero != null && leaderHero.Clan != null && !party.MobileParty.IsCaravan;
				if (flag)
				{
					result = this.CalculateMobilePartyMemberSizeLimit(party.MobileParty, includeDescriptions);
				}
			}
			return result;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0006C608 File Offset: 0x0006A808
		private ExplainedNumber CalculateMobilePartyMemberSizeLimit(MobileParty party, bool includeDescriptions = false)
		{
			ExplainedNumber result;
			result..ctor(30f, includeDescriptions, this._baseSizeText);
			this.CalculateBaseMemberSize(party.LeaderHero, party.MapFaction, party.ActualClan, ref result);
			result.Add((float)(party.EffectiveQuartermaster.GetSkillValue(DefaultSkills.Steward) / 4), this._quarterMasterText, null);
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(party.LeaderHero);
			bool flag = heroActiveMilitaryOP != null;
			if (flag)
			{
				TextObject textObject = new TextObject(OfficialPositionConstants.MILITARY_OFFICIAL_POSITION_FULL_NAME.Value, null);
				textObject.SetTextVariable("MILITARY_OP", heroActiveMilitaryOP.Name);
				result.Add((float)heroActiveMilitaryOP.PartySizeLimitBonus, heroActiveMilitaryOP.Name, null);
			}
			return result;
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0006C6C8 File Offset: 0x0006A8C8
		private void CalculateBaseMemberSize(Hero partyLeader, IFaction partyMapFaction, Clan actualClan, ref ExplainedNumber result)
		{
			bool flag = partyMapFaction != null && partyMapFaction.IsKingdomFaction && partyLeader.MapFaction.Leader == partyLeader;
			if (flag)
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
			bool flag2 = partyLeader.GetSkillValue(DefaultSkills.Leadership) > Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus && partyLeader.GetPerkValue(DefaultPerks.Leadership.UltimateLeader);
			if (flag2)
			{
				int num = partyLeader.GetSkillValue(DefaultSkills.Leadership) - Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus;
				result.Add((float)num * DefaultPerks.Leadership.UltimateLeader.PrimaryBonus, this._leadershipPerkUltimateLeaderBonusText, null);
			}
			bool flag3 = actualClan != null;
			if (flag3)
			{
				Hero leader = actualClan.Leader;
				bool? flag4 = (leader != null) ? new bool?(leader.GetPerkValue(DefaultPerks.Leadership.LeaderOfMasses)) : null;
				bool flag5 = true;
				bool flag6 = flag4.GetValueOrDefault() == flag5 & flag4 != null;
				if (flag6)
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
					bool flag7 = num3 > 0f;
					if (flag7)
					{
						result.Add(num3, DefaultPerks.Leadership.LeaderOfMasses.Name, null);
					}
				}
			}
			bool flag8 = partyLeader.Clan.Leader == partyLeader;
			if (flag8)
			{
				bool flag9 = partyLeader.Clan.Tier >= 5 && partyMapFaction.IsKingdomFaction && ((Kingdom)partyMapFaction).ActivePolicies.Contains(DefaultPolicies.NobleRetinues);
				if (flag9)
				{
					result.Add(40f, DefaultPolicies.NobleRetinues.Name, null);
				}
				bool flag10 = partyMapFaction.IsKingdomFaction && partyMapFaction.Leader == partyLeader && ((Kingdom)partyMapFaction).ActivePolicies.Contains(DefaultPolicies.RoyalGuard);
				if (flag10)
				{
					result.Add(60f, DefaultPolicies.RoyalGuard.Name, null);
				}
				bool flag11 = partyLeader.Clan.Tier > 0;
				if (flag11)
				{
					result.Add((float)(partyLeader.Clan.Tier * 20), this._clanTierText, null);
				}
			}
			else
			{
				bool flag12 = partyLeader.Clan.Tier > 0;
				if (flag12)
				{
					result.Add((float)(partyLeader.Clan.Tier * 12), this._clanTierText, null);
				}
			}
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0006CB38 File Offset: 0x0006AD38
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

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0006CB70 File Offset: 0x0006AD70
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

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0006CBCC File Offset: 0x0006ADCC
		private ExplainedNumber CalculateMobilePartyPrisonerSizeLimitInternal(PartyBase party, bool includeDescriptions = false)
		{
			ExplainedNumber result;
			result..ctor(20f, includeDescriptions, this._baseSizeText);
			result.Add((float)this.GetCurrentPartySizeEffect(party) / 1.3f, this._currentPartySizeBonusText, null);
			this.AddMobilePartyLeaderPrisonerSizePerkEffects(party, ref result);
			return result;
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0006CC1C File Offset: 0x0006AE1C
		private int GetCurrentPartySizeEffect(PartyBase party)
		{
			return party.NumberOfHealthyMembers / 2;
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0006CC38 File Offset: 0x0006AE38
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
				bool flag2 = party.LeaderHero != null && party.LeaderHero.GetPerkValue(DefaultPerks.Scouting.VantagePoint);
				if (flag2)
				{
					result.Add(DefaultPerks.Scouting.VantagePoint.SecondaryBonus, DefaultPerks.Scouting.VantagePoint.Name, null);
				}
			}
		}

		// Token: 0x04000568 RID: 1384
		private const int BaseLeaderMobilePartySize = 20;

		// Token: 0x04000569 RID: 1385
		private const int BaseMobilePartySize = 30;

		// Token: 0x0400056A RID: 1386
		private const int BaseMobilePartyPrisonerSize = 20;

		// Token: 0x0400056B RID: 1387
		private const int BaseSettlementPrisonerSize = 100;

		// Token: 0x0400056C RID: 1388
		private const int SettlementPrisonerSizeBonusPerWallLevel = 50;

		// Token: 0x0400056D RID: 1389
		private readonly TextObject _baseSizeText = GameTexts.FindText("str_base_size", null);

		// Token: 0x0400056E RID: 1390
		private readonly TextObject _wallLevelBonusText = GameTexts.FindText("str_map_tooltip_wall_level", null);

		// Token: 0x0400056F RID: 1391
		private readonly TextObject _currentPartySizeBonusText = GameTexts.FindText("str_current_party_size_bonus", null);

		// Token: 0x04000570 RID: 1392
		private readonly TextObject _quarterMasterText = GameTexts.FindText("str_clan_role", "quartermaster");

		// Token: 0x04000571 RID: 1393
		private readonly TextObject _factionLeaderText = GameTexts.FindText("str_faction_leader_bonus", null);

		// Token: 0x04000572 RID: 1394
		private readonly TextObject _leadershipPerkUltimateLeaderBonusText = GameTexts.FindText("str_leadership_perk_bonus", null);

		// Token: 0x04000573 RID: 1395
		private readonly TextObject _clanTierText = GameTexts.FindText("str_clan_tier_bonus", null);
	}
}
