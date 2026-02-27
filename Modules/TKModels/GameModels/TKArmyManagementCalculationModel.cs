using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x0200005A RID: 90
	public class TKArmyManagementCalculationModel : DefaultArmyManagementCalculationModel
	{
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0001B17B File Offset: 0x0001937B
		public override int AverageCallToArmyCost
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0001B180 File Offset: 0x00019380
		public override int CalculatePartyInfluenceCost(MobileParty armyLeaderParty, MobileParty party)
		{
			int result;
			try
			{
				bool flag = armyLeaderParty.LeaderHero != null && party.LeaderHero != null && armyLeaderParty.LeaderHero.Clan == party.LeaderHero.Clan;
				if (flag)
				{
					result = 0;
				}
				else
				{
					bool flag2 = party == null;
					if (flag2)
					{
						result = 0;
					}
					else
					{
						bool flag3 = armyLeaderParty.LeaderHero != null && party.LeaderHero != null && armyLeaderParty.LeaderHero.Clan == party.LeaderHero.Clan;
						if (flag3)
						{
							result = 0;
						}
						else
						{
							float num = (float)armyLeaderParty.LeaderHero.GetRelation(party.LeaderHero);
							float partySizeScore = this.GetPartySizeScore(party);
							float num2 = (float)MathF.Round(party.Party.TotalStrength);
							float num3 = (num < 0f) ? (1f + MathF.Sqrt(MathF.Abs(MathF.Max(-100f, num))) / 10f) : (1f - MathF.Sqrt(MathF.Abs(MathF.Min(100f, num))) / 20f);
							float num4 = 0.5f + MathF.Min(1000f, num2) / 100f;
							float num5 = 0.5f + 1f * (1f - (partySizeScore - this._minimumPartySizeScoreNeeded) / (1f - this._minimumPartySizeScoreNeeded));
							float num6 = 1f + 1f * MathF.Pow(MathF.Min(Campaign.MapDiagonal * 10f, MathF.Max(1f, Campaign.Current.Models.MapDistanceModel.GetDistance(armyLeaderParty, party)) / Campaign.MapDiagonal), 0.67f);
							Hero leaderHero = party.LeaderHero;
							float num7 = (leaderHero != null) ? RandomOwnerExtensions.RandomFloat(leaderHero, 0.75f, 1.25f) : 1f;
							float num8 = 1f;
							float num9 = 1f;
							float num10 = 1f;
							Hero leaderHero2 = armyLeaderParty.LeaderHero;
							bool flag4 = ((leaderHero2 != null) ? leaderHero2.Clan.Kingdom : null) != null;
							if (flag4)
							{
								bool flag5 = armyLeaderParty.LeaderHero.Clan.Tier >= 5 && armyLeaderParty.LeaderHero.Clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.Marshals);
								if (flag5)
								{
									num8 -= 0.1f;
								}
								bool flag6 = armyLeaderParty.LeaderHero.Clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.RoyalCommissions);
								if (flag6)
								{
									bool flag7 = armyLeaderParty.LeaderHero == armyLeaderParty.LeaderHero.Clan.Kingdom.Leader;
									if (flag7)
									{
										num8 -= 0.3f;
									}
									else
									{
										num8 += 0.1f;
									}
								}
								bool flag8 = party.LeaderHero != null;
								if (flag8)
								{
									bool flag9 = armyLeaderParty.LeaderHero.Clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.LordsPrivyCouncil) && party.LeaderHero.Clan.Tier <= 4;
									if (flag9)
									{
										num8 += 0.2f;
									}
									bool flag10 = armyLeaderParty.LeaderHero.Clan.Kingdom.ActivePolicies.Contains(DefaultPolicies.Senate) && party.LeaderHero.Clan.Tier <= 2;
									if (flag10)
									{
										num8 += 0.1f;
									}
								}
								bool perkValue = armyLeaderParty.LeaderHero.GetPerkValue(DefaultPerks.Leadership.InspiringLeader);
								if (perkValue)
								{
									num9 += DefaultPerks.Leadership.InspiringLeader.PrimaryBonus;
								}
								bool perkValue2 = armyLeaderParty.LeaderHero.GetPerkValue(DefaultPerks.Tactics.CallToArms);
								if (perkValue2)
								{
									num9 += DefaultPerks.Tactics.CallToArms.SecondaryBonus;
								}
							}
							bool flag11 = PartyBaseHelper.HasFeat(armyLeaderParty.Party, YiguCulturalFeats.YanzhouArmySummonInfluenceFeat);
							if (flag11)
							{
								num10 += YiguCulturalFeats.YanzhouArmySummonInfluenceFeat.EffectBonus;
							}
							bool flag12 = PartyBaseHelper.HasFeat(armyLeaderParty.Party, YiguCulturalFeats.YuzhouArmySummonInfluenceFeat);
							if (flag12)
							{
								num10 += YiguCulturalFeats.YuzhouArmySummonInfluenceFeat.EffectBonus;
							}
							bool flag13 = PartyBaseHelper.HasFeat(armyLeaderParty.Party, YiguCulturalFeats.JiaozhouArmySummonInfluenceFeat);
							if (flag13)
							{
								num10 += YiguCulturalFeats.JiaozhouArmySummonInfluenceFeat.EffectBonus;
							}
							bool flag14 = PartyBaseHelper.HasFeat(armyLeaderParty.Party, YiguCulturalFeats.QingzhouArmySummonInfluenceFeat);
							if (flag14)
							{
								num10 += YiguCulturalFeats.QingzhouArmySummonInfluenceFeat.EffectBonus;
							}
							float num11 = 1f;
							OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(leaderHero2);
							bool flag15 = armyLeaderParty.Army != null && heroActiveMilitaryOP != null && heroActiveMilitaryOP.InfluenceBuff > 0f;
							if (flag15)
							{
								num11 -= heroActiveMilitaryOP.InfluenceBuff;
							}
							float num12 = 1f;
							HeroSpeciality armySpeciality = TKCampaign.Current.SpecialitySystem.GetArmySpeciality(armyLeaderParty, SpecialityCollection.FriendshipWithMAN);
							bool flag16 = armySpeciality != null;
							if (flag16)
							{
								HashSet<string> hashSet = new HashSet<string>
								{
									"yizhou",
									"jiaozhou"
								};
								Settlement settlement = SettlementHelper.FindNearestVillage(null, party);
								bool flag17 = settlement != null && hashSet.Contains(settlement.Culture.StringId);
								if (flag17)
								{
									SpecialityHelper.AddPerkBonusForCharacter(armySpeciality.Speciality.ID, armySpeciality.OwnerHero, ref num12, 2);
								}
							}
							result = (int)(0.65f * num3 * num4 * num7 * num6 * num5 * num8 * num9 * num10 * num11 * num12 * (float)this.AverageCallToArmyCost);
						}
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
				result = 0;
			}
			return result;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0001B6F0 File Offset: 0x000198F0
		public override float DailyBeingAtArmyInfluenceAward(MobileParty armyMemberParty)
		{
			float result;
			try
			{
				float num = (armyMemberParty.Party.TotalStrength + 20f) / 200f;
				bool flag = PartyBaseHelper.HasFeat(armyMemberParty.Party, YiguCulturalFeats.YouzhouArmyInfluenceFeat);
				if (flag)
				{
					num += num * YiguCulturalFeats.YouzhouArmyInfluenceFeat.EffectBonus;
				}
				result = num;
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
				result = 1f;
			}
			return result;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0001B76C File Offset: 0x0001996C
		public override ExplainedNumber CalculateDailyCohesionChange(Army army, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.CalculateDailyCohesionChange(army, includeDescriptions);
			bool flag = army.Parties.Count >= 5;
			if (flag)
			{
				result.Add(1f, TKArmyManagementCalculationModel.LargeArmy, null);
			}
			return result;
		}

		// Token: 0x040000EA RID: 234
		private readonly float _minimumPartySizeScoreNeeded = 0.4f;

		// Token: 0x040000EB RID: 235
		private static readonly TextObject LargeArmy = new TextObject("大型军团", null);
	}
}
