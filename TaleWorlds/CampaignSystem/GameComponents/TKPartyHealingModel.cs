using System;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000005 RID: 5
	public class TKPartyHealingModel : DefaultPartyHealingModel
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00002394 File Offset: 0x00000594
		public override float GetSurgeryChance(PartyBase party)
		{
			MobileParty mobileParty = party.MobileParty;
			bool flag = mobileParty == null;
			int? num;
			if (flag)
			{
				num = null;
			}
			else
			{
				Hero effectiveSurgeon = mobileParty.EffectiveSurgeon;
				num = ((effectiveSurgeon != null) ? new int?(effectiveSurgeon.GetSkillValue(DefaultSkills.Medicine)) : null);
			}
			int valueOrDefault = num.GetValueOrDefault();
			return 0.0015f * (float)valueOrDefault;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002400 File Offset: 0x00000600
		public override float GetSiegeBombardmentHitSurgeryChance(PartyBase party)
		{
			float num = 0f;
			bool flag = party != null && party.IsMobile && party.MobileParty.HasPerk(DefaultPerks.Medicine.SiegeMedic, false);
			if (flag)
			{
				num += DefaultPerks.Medicine.SiegeMedic.PrimaryBonus;
			}
			return num;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000244C File Offset: 0x0000064C
		public override float GetSurvivalChance(PartyBase party, CharacterObject character, DamageTypes damageType, bool canDamageKillEvenIfBlunt, PartyBase enemyParty = null)
		{
			bool flag = (damageType == 2 && !canDamageKillEvenIfBlunt) || (character.IsHero && CampaignOptions.BattleDeath == null) || (character.IsPlayerCharacter && CampaignOptions.BattleDeath == 1);
			float result;
			if (flag)
			{
				result = 1f;
			}
			else
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(1f, false, null);
				bool flag2 = ((party != null) ? party.MobileParty : null) != null;
				float num;
				if (flag2)
				{
					MobileParty mobileParty = party.MobileParty;
					SkillHelper.AddSkillBonusForParty(DefaultSkills.Medicine, DefaultSkillEffects.SurgeonSurvivalBonus, mobileParty, ref explainedNumber);
					bool flag3 = ((enemyParty != null) ? enemyParty.MobileParty : null) != null && enemyParty.MobileParty.HasPerk(DefaultPerks.Medicine.DoctorsOath, false);
					if (flag3)
					{
						SkillHelper.AddSkillBonusForParty(DefaultSkills.Medicine, DefaultSkillEffects.SurgeonSurvivalBonus, enemyParty.MobileParty, ref explainedNumber);
						SkillLevelingManager.OnSurgeryApplied(enemyParty.MobileParty, false, character.Tier);
					}
					explainedNumber.Add((float)character.Level * 0.02f, null, null);
					bool flag4 = !character.IsHero && party.MapEvent != null && character.Tier < 3;
					if (flag4)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.PhysicianOfPeople, party.MobileParty, false, ref explainedNumber);
					}
					bool isHero = character.IsHero;
					if (isHero)
					{
						explainedNumber.Add(character.GetTotalArmorSum(false) * 0.01f, null, null);
						explainedNumber.Add(character.Age * -0.01f, null, null);
						explainedNumber.AddFactor(50f, null);
					}
					ExplainedNumber explainedNumber2;
					explainedNumber2..ctor(1f / explainedNumber.ResultNumber, false, null);
					bool isHero2 = character.IsHero;
					if (isHero2)
					{
						bool flag5 = party.IsMobile && party.MobileParty.HasPerk(DefaultPerks.Medicine.CheatDeath, true);
						if (flag5)
						{
							explainedNumber2.AddFactor(DefaultPerks.Medicine.CheatDeath.SecondaryBonus, DefaultPerks.Medicine.CheatDeath.Name);
						}
						bool flag6 = character.HeroObject.Clan == Clan.PlayerClan;
						if (flag6)
						{
							float clanMemberDeathChanceMultiplier = Campaign.Current.Models.DifficultyModel.GetClanMemberDeathChanceMultiplier();
							bool flag7 = !MBMath.ApproximatelyEqualsTo(clanMemberDeathChanceMultiplier, 0f, 1E-05f);
							if (flag7)
							{
								explainedNumber2.AddFactor(clanMemberDeathChanceMultiplier, GameTexts.FindText("str_game_difficulty", null));
							}
						}
					}
					num = 1f - MBMath.ClampFloat(explainedNumber2.ResultNumber, 0f, 1f);
				}
				else
				{
					bool flag8 = character.IsHero && character.HeroObject.IsPrisoner;
					if (flag8)
					{
						num = 1f - character.Age * 0.0035f;
					}
					else
					{
						bool flag9 = MBMath.ApproximatelyEqualsTo(explainedNumber.ResultNumber, 0f, 1E-05f);
						if (flag9)
						{
							num = 0f;
						}
						else
						{
							num = 1f - 1f / explainedNumber.ResultNumber;
						}
					}
				}
				bool flag10 = !character.IsHero;
				if (flag10)
				{
					switch (character.DefaultFormationClass)
					{
					case 0:
						num *= 0.8f;
						break;
					case 1:
						num *= 0.5f;
						break;
					case 2:
						num *= 0.45f;
						break;
					case 3:
						num *= 0.45f;
						break;
					}
				}
				bool flag11 = !character.IsHero;
				if (flag11)
				{
					switch (character.Tier)
					{
					case 1:
						num *= 0.6f;
						break;
					case 2:
						num *= 0.65f;
						break;
					case 3:
						num *= 0.7f;
						break;
					case 4:
						num *= 0.75f;
						break;
					case 5:
						num *= 0.8f;
						break;
					case 6:
						num *= 0.85f;
						break;
					case 7:
						num *= 0.9f;
						break;
					case 8:
						num *= 0.95f;
						break;
					case 9:
						num *= 1f;
						break;
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002830 File Offset: 0x00000A30
		public override int GetSkillXpFromHealingTroop(PartyBase party)
		{
			return 5;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002844 File Offset: 0x00000A44
		public override ExplainedNumber GetDailyHealingForRegulars(MobileParty party, bool includeDescriptions = false)
		{
			ExplainedNumber result;
			result..ctor(0f, includeDescriptions, null);
			bool flag = party.Party.IsStarving || (party.IsGarrison && party.CurrentSettlement.IsStarving);
			if (flag)
			{
				bool isGarrison = party.IsGarrison;
				if (isGarrison)
				{
					bool flag2 = SettlementHelper.IsGarrisonStarving(party.CurrentSettlement);
					if (flag2)
					{
						int num = MBRandom.RoundRandomized((float)party.MemberRoster.TotalRegulars * 0.1f);
						result.Add(-(float)num, TKPartyHealingModel.StarvingText, null);
					}
				}
				else
				{
					int totalRegulars = party.MemberRoster.TotalRegulars;
					result.Add(-(float)totalRegulars * 0.25f, TKPartyHealingModel.StarvingText, null);
				}
			}
			else
			{
				result..ctor(5f, includeDescriptions, null);
				bool isGarrison2 = party.IsGarrison;
				if (isGarrison2)
				{
					bool isTown = party.CurrentSettlement.IsTown;
					if (isTown)
					{
						SkillHelper.AddSkillBonusForTown(DefaultSkills.Medicine, DefaultSkillEffects.GovernorHealingRateBonus, party.CurrentSettlement.Town, ref result);
					}
				}
				else
				{
					SkillHelper.AddSkillBonusForParty(DefaultSkills.Medicine, DefaultSkillEffects.HealingRateBonusForRegulars, party, ref result);
				}
				bool flag3 = !party.IsGarrison && !party.IsMilitia;
				if (flag3)
				{
					bool flag4 = !party.IsMoving;
					if (flag4)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.TriageTent, party, true, ref result);
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Athletics.AGoodDaysRest, party, true, ref result);
					}
					else
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.WalkItOff, party, true, ref result);
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Athletics.WalkItOff, party, true, ref result);
					}
				}
				bool flag5 = party.Morale >= Campaign.Current.Models.PartyMoraleModel.HighMoraleValue;
				if (flag5)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.BestMedicine, party, true, ref result);
				}
				Settlement currentSettlement = party.CurrentSettlement;
				bool flag6 = currentSettlement != null && !currentSettlement.IsHideout;
				if (flag6)
				{
					bool isFortification = party.CurrentSettlement.IsFortification;
					if (isFortification)
					{
						result.Add(10f, TKPartyHealingModel.SettlementText, null);
					}
					bool flag7 = party.SiegeEvent == null && !party.CurrentSettlement.IsUnderSiege && !party.CurrentSettlement.IsRaided && !party.CurrentSettlement.IsUnderRaid;
					if (flag7)
					{
						bool isTown2 = party.CurrentSettlement.IsTown;
						if (isTown2)
						{
							PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.PristineStreets, party, false, ref result);
						}
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.GoodLogdings, party, true, ref result);
					}
				}
				else
				{
					bool flag8 = !party.IsMoving && party.LastVisitedSettlement != null && party.LastVisitedSettlement.IsVillage && party.LastVisitedSettlement.Position2D.DistanceSquared(party.Position2D) < 2f && !party.LastVisitedSettlement.IsUnderRaid && !party.LastVisitedSettlement.IsRaided;
					if (flag8)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.BushDoctor, party, false, ref result);
					}
				}
				bool flag9 = party.Army != null;
				if (flag9)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Scouting.Rearguard, party, true, ref result);
				}
				bool flag10 = party.ItemRoster.FoodVariety > 0 && party.HasPerk(DefaultPerks.Medicine.PerfectHealth, false);
				if (flag10)
				{
					result.AddFactor((float)party.ItemRoster.FoodVariety * DefaultPerks.Medicine.PerfectHealth.PrimaryBonus, DefaultPerks.Medicine.PerfectHealth.Name);
				}
				bool flag11 = party.HasPerk(DefaultPerks.Medicine.HelpingHands, false);
				if (flag11)
				{
					float num2 = (float)MathF.Floor((float)party.MemberRoster.TotalManCount / 10f) * DefaultPerks.Medicine.HelpingHands.PrimaryBonus;
					result.AddFactor(num2, DefaultPerks.Medicine.HelpingHands.Name);
				}
			}
			return result;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002BFC File Offset: 0x00000DFC
		public override ExplainedNumber GetDailyHealingHpForHeroes(MobileParty party, bool includeDescriptions = false)
		{
			bool flag = party.Party.IsStarving && party.CurrentSettlement == null;
			ExplainedNumber result;
			if (flag)
			{
				result = new ExplainedNumber(-19f, includeDescriptions, TKPartyHealingModel.StarvingText);
			}
			else
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(11f, includeDescriptions, null);
				bool flag2 = !party.IsGarrison && !party.IsMilitia;
				if (flag2)
				{
					bool flag3 = !party.IsMoving;
					if (flag3)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.TriageTent, party, true, ref explainedNumber);
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Athletics.AGoodDaysRest, party, true, ref explainedNumber);
					}
					else
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.WalkItOff, party, true, ref explainedNumber);
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Athletics.WalkItOff, party, true, ref explainedNumber);
					}
				}
				bool flag4 = party.Morale >= Campaign.Current.Models.PartyMoraleModel.HighMoraleValue;
				if (flag4)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.BestMedicine, party, true, ref explainedNumber);
				}
				Settlement currentSettlement = party.CurrentSettlement;
				bool flag5 = currentSettlement != null && !currentSettlement.IsHideout;
				if (flag5)
				{
					bool isFortification = party.CurrentSettlement.IsFortification;
					if (isFortification)
					{
						explainedNumber.Add(8f, TKPartyHealingModel.SettlementText, null);
					}
					bool isTown = party.CurrentSettlement.IsTown;
					if (isTown)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.PristineStreets, party, false, ref explainedNumber);
					}
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.GoodLogdings, party, true, ref explainedNumber);
				}
				else
				{
					bool flag6 = !party.IsMoving && party.LastVisitedSettlement != null && party.LastVisitedSettlement.IsVillage && party.LastVisitedSettlement.Position2D.DistanceSquared(party.Position2D) < 2f && !party.LastVisitedSettlement.IsUnderRaid && !party.LastVisitedSettlement.IsRaided;
					if (flag6)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.BushDoctor, party, false, ref explainedNumber);
					}
				}
				SkillHelper.AddSkillBonusForParty(DefaultSkills.Medicine, DefaultSkillEffects.HealingRateBonusForHeroes, party, ref explainedNumber);
				result = explainedNumber;
			}
			return result;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002DF4 File Offset: 0x00000FF4
		public override int GetHeroesEffectedHealingAmount(Hero hero, float healingRate)
		{
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(healingRate, false, null);
			PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Medicine.SelfMedication, hero.CharacterObject, true, ref explainedNumber);
			float resultNumber = explainedNumber.ResultNumber;
			bool flag = resultNumber - (float)((int)resultNumber) > MBRandom.RandomFloat;
			int result;
			if (flag)
			{
				result = (int)resultNumber + 1;
			}
			else
			{
				result = (int)resultNumber;
			}
			return result;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002E48 File Offset: 0x00001048
		public override int GetBattleEndHealingAmount(MobileParty party, Hero hero)
		{
			float num = 0f;
			bool perkValue = hero.GetPerkValue(DefaultPerks.Medicine.PreventiveMedicine);
			if (perkValue)
			{
				num += (float)(hero.MaxHitPoints - hero.HitPoints) * DefaultPerks.Medicine.PreventiveMedicine.SecondaryBonus;
			}
			bool flag = party.MapEventSide == party.MapEvent.AttackerSide && hero.GetPerkValue(DefaultPerks.Medicine.WalkItOff);
			if (flag)
			{
				num += DefaultPerks.Medicine.WalkItOff.SecondaryBonus;
			}
			return MathF.Round(num);
		}

		// Token: 0x04000007 RID: 7
		private const int StarvingEffectHeroes = -19;

		// Token: 0x04000008 RID: 8
		private const int FortificationEffectForHeroes = 8;

		// Token: 0x04000009 RID: 9
		private const int FortificationEffectForRegulars = 10;

		// Token: 0x0400000A RID: 10
		private const int BaseDailyHealingForHeroes = 11;

		// Token: 0x0400000B RID: 11
		private const int BaseDailyHealingForTroops = 5;

		// Token: 0x0400000C RID: 12
		private const int SkillExpFromHealingTroops = 5;

		// Token: 0x0400000D RID: 13
		private const float StarvingWoundedEffectRatio = 0.25f;

		// Token: 0x0400000E RID: 14
		private const float StarvingWoundedEffectRatioForGarrison = 0.1f;

		// Token: 0x0400000F RID: 15
		private static readonly TextObject StarvingText = new TextObject("{=jZYUdkXF}Starving", null);

		// Token: 0x04000010 RID: 16
		private static readonly TextObject SettlementText = new TextObject("{=M0Gpl0dH}In Settlement", null);
	}
}
