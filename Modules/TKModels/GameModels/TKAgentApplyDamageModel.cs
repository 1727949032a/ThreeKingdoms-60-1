using System;
using Helpers;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000056 RID: 86
	public class TKAgentApplyDamageModel : SandboxAgentApplyDamageModel
	{
		// Token: 0x060001AD RID: 429 RVA: 0x000160E4 File Offset: 0x000142E4
		public override float CalculateDamage(in AttackInformation attackInformation, in AttackCollisionData collisionData, in MissionWeapon weapon, float baseDamage)
		{
			Formation attackerFormation = attackInformation.AttackerFormation;
			BannerComponent activeBanner = MissionGameModels.Current.BattleBannerBearersModel.GetActiveBanner(attackerFormation);
			Agent agent = attackInformation.IsAttackerAgentMount ? attackInformation.AttackerAgent.RiderAgent : attackInformation.AttackerAgent;
			CharacterObject characterObject = (attackInformation.IsAttackerAgentMount ? attackInformation.AttackerRiderAgentCharacter : attackInformation.AttackerAgentCharacter) as CharacterObject;
			CharacterObject characterObject2 = attackInformation.AttackerCaptainCharacter as CharacterObject;
			bool flag = attackInformation.IsAttackerAgentHuman && !attackInformation.DoesAttackerHaveMountAgent;
			bool flag2 = attackInformation.DoesAttackerHaveMountAgent || attackInformation.DoesAttackerHaveRiderAgent;
			CharacterObject characterObject3 = (attackInformation.IsVictimAgentMount ? attackInformation.VictimRiderAgentCharacter : attackInformation.VictimAgentCharacter) as CharacterObject;
			CharacterObject characterObject4 = attackInformation.VictimCaptainCharacter as CharacterObject;
			bool flag3 = attackInformation.IsVictimAgentHuman && !attackInformation.DoesVictimHaveMountAgent;
			bool flag4 = attackInformation.DoesVictimHaveMountAgent || attackInformation.DoesVictimHaveRiderAgent;
			Formation victimFormation = attackInformation.VictimFormation;
			BannerComponent activeBanner2 = MissionGameModels.Current.BattleBannerBearersModel.GetActiveBanner(victimFormation);
			MissionWeapon missionWeapon = attackInformation.VictimMainHandWeapon;
			WeaponComponentData currentUsageItem = missionWeapon.CurrentUsageItem;
			AttackCollisionData attackCollisionData = collisionData;
			bool flag5 = !attackCollisionData.AttackBlockedWithShield;
			bool flag6;
			if (flag5)
			{
				attackCollisionData = collisionData;
				flag6 = attackCollisionData.CollidedWithShieldOnBack;
			}
			else
			{
				flag6 = true;
			}
			float num = 0f;
			missionWeapon = weapon;
			WeaponComponentData currentUsageItem2 = missionWeapon.CurrentUsageItem;
			bool flag7 = false;
			bool flag8 = currentUsageItem2 != null && currentUsageItem2.IsConsumable;
			if (flag8)
			{
				attackCollisionData = collisionData;
				bool flag9 = attackCollisionData.CollidedWithShieldOnBack && characterObject3 != null && characterObject3.GetPerkValue(DefaultPerks.Crossbow.Pavise);
				if (flag9)
				{
					float num2 = MBMath.ClampFloat(DefaultPerks.Crossbow.Pavise.PrimaryBonus, 0f, 1f);
					flag7 = (MBRandom.RandomFloat <= num2);
				}
			}
			bool flag10 = !flag7;
			if (flag10)
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(baseDamage, false, null);
				bool flag11 = characterObject != null;
				if (flag11)
				{
					bool flag12 = currentUsageItem2 != null;
					if (flag12)
					{
						bool isMeleeWeapon = currentUsageItem2.IsMeleeWeapon;
						if (isMeleeWeapon)
						{
							bool flag13 = currentUsageItem2.RelevantSkill == DefaultSkills.OneHanded;
							if (flag13)
							{
								SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.DeadlyPurpose, characterObject2, ref explainedNumber, 1);
								bool flag14 = flag2;
								if (flag14)
								{
									PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.Cavalry, characterObject, true, ref explainedNumber);
								}
								missionWeapon = attackInformation.OffHandItem;
								bool isEmpty = missionWeapon.IsEmpty;
								if (isEmpty)
								{
									PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.Duelist, characterObject, true, ref explainedNumber);
								}
								bool flag15 = currentUsageItem2.WeaponClass == 6 || currentUsageItem2.WeaponClass == 4;
								if (flag15)
								{
									PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.ToBeBlunt, characterObject, true, ref explainedNumber);
								}
								bool flag16 = flag6;
								if (flag16)
								{
									PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.Prestige, characterObject, true, ref explainedNumber);
								}
								PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Roguery.Carver, characterObject2, ref explainedNumber);
								PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.OneHanded.WayOfTheSword, characterObject, DefaultSkills.OneHanded, false, ref explainedNumber, Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus);
							}
							else
							{
								bool flag17 = currentUsageItem2.RelevantSkill == DefaultSkills.TwoHanded;
								if (flag17)
								{
									bool flag18 = flag6;
									if (flag18)
									{
										PerkHelper.AddPerkBonusForCharacter(DefaultPerks.TwoHanded.WoodChopper, characterObject, true, ref explainedNumber);
										PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.TwoHanded.WoodChopper, characterObject2, ref explainedNumber);
										PerkHelper.AddPerkBonusForCharacter(DefaultPerks.TwoHanded.ShieldBreaker, characterObject, true, ref explainedNumber);
										PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.TwoHanded.ShieldBreaker, characterObject2, ref explainedNumber);
									}
									bool flag19 = currentUsageItem2.WeaponClass == 5 || currentUsageItem2.WeaponClass == 8;
									if (flag19)
									{
										PerkHelper.AddPerkBonusForCharacter(DefaultPerks.TwoHanded.HeadBasher, characterObject, true, ref explainedNumber);
									}
									bool isVictimAgentMount = attackInformation.IsVictimAgentMount;
									if (isVictimAgentMount)
									{
										PerkHelper.AddPerkBonusForCharacter(DefaultPerks.TwoHanded.BeastSlayer, characterObject, true, ref explainedNumber);
										PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.TwoHanded.BeastSlayer, characterObject2, ref explainedNumber);
									}
									bool flag20 = attackInformation.AttackerHitPointRate < 0.5f;
									if (flag20)
									{
										PerkHelper.AddPerkBonusForCharacter(DefaultPerks.TwoHanded.Berserker, characterObject, true, ref explainedNumber);
									}
									else
									{
										bool flag21 = attackInformation.AttackerHitPointRate > 0.9f;
										if (flag21)
										{
											PerkHelper.AddPerkBonusForCharacter(DefaultPerks.TwoHanded.Confidence, characterObject, true, ref explainedNumber);
										}
									}
									PerkHelper.AddPerkBonusForCharacter(DefaultPerks.TwoHanded.BladeMaster, characterObject, true, ref explainedNumber);
									PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Roguery.DashAndSlash, characterObject2, ref explainedNumber);
									PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.TwoHanded.WayOfTheGreatAxe, characterObject, DefaultSkills.TwoHanded, false, ref explainedNumber, Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus);
								}
								else
								{
									bool flag22 = currentUsageItem2.RelevantSkill == DefaultSkills.Polearm;
									if (flag22)
									{
										bool flag23 = flag2;
										if (flag23)
										{
											PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Polearm.Cavalry, characterObject, true, ref explainedNumber);
										}
										else
										{
											PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Polearm.Pikeman, characterObject, true, ref explainedNumber);
										}
										attackCollisionData = collisionData;
										bool flag24 = attackCollisionData.StrikeType == 1;
										if (flag24)
										{
											PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Polearm.CleanThrust, characterObject, true, ref explainedNumber);
											PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Polearm.SharpenTheTip, characterObject, true, ref explainedNumber);
										}
										bool isVictimAgentMount2 = attackInformation.IsVictimAgentMount;
										if (isVictimAgentMount2)
										{
											PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Polearm.SteedKiller, characterObject, true, ref explainedNumber);
											bool flag25 = flag;
											if (flag25)
											{
												PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Polearm.SteedKiller, characterObject2, ref explainedNumber);
											}
										}
										bool isHeadShot = attackInformation.IsHeadShot;
										if (isHeadShot)
										{
											PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Polearm.Guards, characterObject, true, ref explainedNumber);
										}
										PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Polearm.Phalanx, characterObject2, ref explainedNumber);
										PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.Polearm.WayOfTheSpear, characterObject, DefaultSkills.Polearm, false, ref explainedNumber, Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus);
									}
									else
									{
										bool isShield = currentUsageItem2.IsShield;
										if (isShield)
										{
											PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.Basher, characterObject, true, ref explainedNumber);
										}
									}
								}
							}
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Athletics.Powerful, characterObject, true, ref explainedNumber);
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Athletics.Powerful, characterObject2, ref explainedNumber);
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Engineering.ImprovedTools, characterObject2, ref explainedNumber);
							missionWeapon = weapon;
							bool flag26 = missionWeapon.Item != null;
							bool flag27;
							if (flag26)
							{
								missionWeapon = weapon;
								flag27 = (missionWeapon.Item.ItemType == 10);
							}
							else
							{
								flag27 = false;
							}
							bool flag28 = flag27;
							if (flag28)
							{
								PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.FlexibleFighter, characterObject, true, ref explainedNumber);
							}
							bool flag29 = flag2;
							if (flag29)
							{
								PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Riding.MountedWarrior, characterObject, true, ref explainedNumber);
								PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Riding.MountedWarrior, characterObject2, ref explainedNumber);
								PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.OneHanded.Cavalry, characterObject2, ref explainedNumber);
							}
							else
							{
								SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.DeadlyPurpose, characterObject2, ref explainedNumber, 1);
								attackCollisionData = collisionData;
								bool flag30 = attackCollisionData.StrikeType == 1;
								if (flag30)
								{
									PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Polearm.SharpenTheTip, characterObject2, ref explainedNumber);
								}
							}
							bool flag31 = activeBanner != null;
							if (flag31)
							{
								BannerHelper.AddBannerBonusForBanner(DefaultBannerEffects.IncreasedMeleeDamage, activeBanner, ref explainedNumber);
								bool doesVictimHaveMountAgent = attackInformation.DoesVictimHaveMountAgent;
								if (doesVictimHaveMountAgent)
								{
									BannerHelper.AddBannerBonusForBanner(DefaultBannerEffects.IncreasedMeleeDamageAgainstMountedTroops, activeBanner, ref explainedNumber);
								}
							}
						}
						else
						{
							bool isConsumable = currentUsageItem2.IsConsumable;
							if (isConsumable)
							{
								bool flag32 = currentUsageItem2.RelevantSkill == DefaultSkills.Bow;
								if (flag32)
								{
									attackCollisionData = collisionData;
									bool flag33 = attackCollisionData.CollisionBoneIndex != -1;
									if (flag33)
									{
										PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Bow.BowControl, characterObject2, ref explainedNumber);
										bool isHeadShot2 = attackInformation.IsHeadShot;
										if (isHeadShot2)
										{
											PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.DeadAim, characterObject, true, ref explainedNumber);
										}
										PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.StrongBows, characterObject, true, ref explainedNumber);
										bool flag34 = characterObject.Tier >= 3;
										if (flag34)
										{
											PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Bow.StrongBows, characterObject2, ref explainedNumber);
										}
										bool isVictimAgentMount3 = attackInformation.IsVictimAgentMount;
										if (isVictimAgentMount3)
										{
											PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.HunterClan, characterObject, true, ref explainedNumber);
										}
										PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.Bow.Deadshot, characterObject, DefaultSkills.Bow, false, ref explainedNumber, Campaign.Current.Models.CharacterDevelopmentModel.MinSkillRequiredForEpicPerkBonus);
										bool flag35 = characterObject4 != null && characterObject4.IsHero && characterObject4.HeroObject.PartyBelongedTo != null;
										if (flag35)
										{
											HeroSpeciality heroSpeciality = TKCampaign.Current.SpecialitySystem.GetHeroSpeciality(characterObject4.HeroObject, SpecialityCollection.DaJiShi);
											bool flag36 = heroSpeciality != null;
											if (flag36)
											{
												SpecialityHelper.AddElitePartyPerkBonusForCharacter(heroSpeciality, characterObject4.HeroObject.PartyBelongedTo.Party, ref explainedNumber, 1);
											}
										}
										goto IL_AB7;
									}
								}
								bool flag37 = currentUsageItem2.RelevantSkill == DefaultSkills.Crossbow;
								if (flag37)
								{
									attackCollisionData = collisionData;
									bool flag38 = attackCollisionData.CollisionBoneIndex != -1;
									if (flag38)
									{
										PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Engineering.TorsionEngines, characterObject, false, ref explainedNumber);
										bool isVictimAgentMount4 = attackInformation.IsVictimAgentMount;
										if (isVictimAgentMount4)
										{
											PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Crossbow.Unhorser, characterObject, true, ref explainedNumber);
											PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Crossbow.Unhorser, characterObject2, ref explainedNumber);
										}
										bool isHeadShot3 = attackInformation.IsHeadShot;
										if (isHeadShot3)
										{
											PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Crossbow.Sheriff, characterObject, true, ref explainedNumber);
										}
										bool flag39 = flag3;
										if (flag39)
										{
											PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Crossbow.Sheriff, characterObject2, ref explainedNumber);
										}
										PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Crossbow.HammerBolts, characterObject2, ref explainedNumber);
										PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Engineering.DreadfulSieger, characterObject2, ref explainedNumber);
										PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.Crossbow.MightyPull, characterObject, DefaultSkills.Crossbow, false, ref explainedNumber, Campaign.Current.Models.CharacterDevelopmentModel.MinSkillRequiredForEpicPerkBonus);
										bool flag40 = characterObject4 != null && characterObject4.IsHero && characterObject4.HeroObject.PartyBelongedTo != null;
										if (flag40)
										{
											HeroSpeciality heroSpeciality2 = TKCampaign.Current.SpecialitySystem.GetHeroSpeciality(characterObject4.HeroObject, SpecialityCollection.DaJiShi);
											bool flag41 = heroSpeciality2 != null;
											if (flag41)
											{
												SpecialityHelper.AddElitePartyPerkBonusForCharacter(heroSpeciality2, characterObject4.HeroObject.PartyBelongedTo.Party, ref explainedNumber, 1);
											}
										}
										goto IL_AB7;
									}
								}
								bool flag42 = currentUsageItem2.RelevantSkill == DefaultSkills.Throwing;
								if (flag42)
								{
									PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Athletics.StrongArms, characterObject, true, ref explainedNumber);
									bool flag43 = flag6;
									if (flag43)
									{
										PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.ShieldBreaker, characterObject, true, ref explainedNumber);
										PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Throwing.ShieldBreaker, characterObject2, ref explainedNumber);
										bool flag44 = currentUsageItem2.WeaponClass == 19;
										if (flag44)
										{
											PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.Splinters, characterObject, true, ref explainedNumber);
										}
										PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Throwing.Splinters, characterObject2, ref explainedNumber);
									}
									bool isVictimAgentMount5 = attackInformation.IsVictimAgentMount;
									if (isVictimAgentMount5)
									{
										PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.Hunter, characterObject, true, ref explainedNumber);
										PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Throwing.Hunter, characterObject2, ref explainedNumber);
									}
									bool flag45 = flag2;
									if (flag45)
									{
										PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Throwing.MountedSkirmisher, characterObject2, ref explainedNumber);
									}
									PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Throwing.Impale, characterObject2, ref explainedNumber);
									bool flag46 = flag4;
									if (flag46)
									{
										PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Throwing.KnockOff, characterObject2, ref explainedNumber);
									}
									bool flag47 = attackInformation.VictimAgentHealth <= attackInformation.VictimAgentMaxHealth * 0.5f;
									if (flag47)
									{
										PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.LastHit, characterObject, true, ref explainedNumber);
									}
									bool isHeadShot4 = attackInformation.IsHeadShot;
									if (isHeadShot4)
									{
										PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.HeadHunter, characterObject, true, ref explainedNumber);
									}
									PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.Throwing.UnstoppableForce, characterObject, DefaultSkills.Throwing, false, ref explainedNumber, Campaign.Current.Models.CharacterDevelopmentModel.MinSkillRequiredForEpicPerkBonus);
								}
								IL_AB7:
								bool flag48 = flag2;
								if (flag48)
								{
									PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Riding.HorseArcher, characterObject, true, ref explainedNumber);
									PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Riding.HorseArcher, characterObject2, ref explainedNumber);
								}
								bool flag49 = activeBanner != null;
								if (flag49)
								{
									BannerHelper.AddBannerBonusForBanner(DefaultBannerEffects.IncreasedRangedDamage, activeBanner, ref explainedNumber);
								}
							}
						}
						missionWeapon = weapon;
						bool flag50 = missionWeapon.Item != null;
						if (flag50)
						{
							missionWeapon = weapon;
							bool isCivilian = missionWeapon.Item.IsCivilian;
							if (isCivilian)
							{
								PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Roguery.Carver, characterObject, true, ref explainedNumber);
							}
						}
					}
					attackCollisionData = collisionData;
					bool isHorseCharge = attackCollisionData.IsHorseCharge;
					if (isHorseCharge)
					{
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Riding.FullSpeed, characterObject, true, ref explainedNumber);
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Riding.FullSpeed, characterObject2, ref explainedNumber);
						bool perkValue = characterObject.GetPerkValue(DefaultPerks.Riding.TheWayOfTheSaddle);
						if (perkValue)
						{
							float num3 = (float)MathF.Max(MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(agent, DefaultSkills.Riding) - Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus, 0) * DefaultPerks.Riding.TheWayOfTheSaddle.PrimaryBonus;
							explainedNumber.Add(num3, null, null);
						}
						bool flag51 = activeBanner != null;
						if (flag51)
						{
							BannerHelper.AddBannerBonusForBanner(DefaultBannerEffects.IncreasedChargeDamage, activeBanner, ref explainedNumber);
						}
					}
					bool flag52 = flag;
					if (flag52)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.TwoHanded.HeadBasher, characterObject2, ref explainedNumber);
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.TwoHanded.RecklessCharge, characterObject2, ref explainedNumber);
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Polearm.Pikeman, characterObject2, ref explainedNumber);
						bool flag53 = flag4;
						if (flag53)
						{
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Polearm.Braced, characterObject2, ref explainedNumber);
						}
					}
					bool flag54 = flag2;
					if (flag54)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Polearm.Cavalry, characterObject2, ref explainedNumber);
					}
					bool flag55 = currentUsageItem2 == null;
					if (flag55)
					{
						attackCollisionData = collisionData;
						bool flag56 = attackCollisionData.IsAlternativeAttack && characterObject.GetPerkValue(DefaultPerks.Athletics.StrongLegs);
						if (flag56)
						{
							explainedNumber.AddFactor(1f, null);
						}
					}
					bool flag57 = flag6;
					if (flag57)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Engineering.WallBreaker, characterObject2, ref explainedNumber);
					}
					attackCollisionData = collisionData;
					bool entityExists = attackCollisionData.EntityExists;
					if (entityExists)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.TwoHanded.Vandal, characterObject2, ref explainedNumber);
					}
					bool flag58 = characterObject3 != null;
					if (flag58)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Tactics.Coaching, characterObject2, ref explainedNumber);
						bool isBandit = characterObject3.Culture.IsBandit;
						if (isBandit)
						{
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Tactics.LawKeeper, characterObject2, ref explainedNumber);
						}
						bool flag59 = flag2 && flag3;
						if (flag59)
						{
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Tactics.Gensdarmes, characterObject2, ref explainedNumber);
						}
					}
					bool isBandit2 = characterObject.Culture.IsBandit;
					if (isBandit2)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Roguery.PartnersInCrime, characterObject2, ref explainedNumber);
					}
				}
				float num4 = 1f;
				bool isSallyOutBattle = Mission.Current.IsSallyOutBattle;
				if (isSallyOutBattle)
				{
					DestructableComponent hitObjectDestructibleComponent = attackInformation.HitObjectDestructibleComponent;
					bool flag60 = hitObjectDestructibleComponent != null && hitObjectDestructibleComponent.GameEntity.GetFirstScriptOfType<SiegeWeapon>() != null;
					if (flag60)
					{
						num4 *= 4.5f;
					}
				}
				explainedNumber..ctor(explainedNumber.ResultNumber * num4, false, null);
				bool flag61 = attackInformation.DoesAttackerHaveMountAgent && (currentUsageItem2 == null || currentUsageItem2.RelevantSkill != DefaultSkills.Crossbow);
				if (flag61)
				{
					int effectiveSkill = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(agent, DefaultSkills.Riding);
					float num5 = -0.01f * MathF.Max(0f, DefaultSkillEffects.MountedWeaponDamagePenalty.GetPrimaryValue(effectiveSkill));
					explainedNumber.AddFactor(num5, null);
				}
				bool flag62 = characterObject3 != null;
				if (flag62)
				{
					bool flag63 = currentUsageItem2 != null;
					if (flag63)
					{
						bool isConsumable2 = currentUsageItem2.IsConsumable;
						if (isConsumable2)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.SkirmishPhaseMaster, characterObject3, true, ref explainedNumber);
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Throwing.Skirmisher, characterObject4, ref explainedNumber);
							bool isRanged = characterObject3.IsRanged;
							if (isRanged)
							{
								PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Bow.SkirmishPhaseMaster, characterObject4, ref explainedNumber);
							}
							bool flag64 = currentUsageItem != null;
							if (flag64)
							{
								bool flag65 = currentUsageItem.WeaponClass == 16;
								if (flag65)
								{
									PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Crossbow.CounterFire, characterObject3, true, ref explainedNumber);
									PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Crossbow.CounterFire, characterObject4, ref explainedNumber);
								}
								else
								{
									bool flag66 = currentUsageItem.RelevantSkill == DefaultSkills.Throwing;
									if (flag66)
									{
										PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.Skirmisher, characterObject3, true, ref explainedNumber);
									}
								}
							}
							bool flag67 = activeBanner2 != null;
							if (flag67)
							{
								BannerHelper.AddBannerBonusForBanner(DefaultBannerEffects.DecreasedRangedAttackDamage, activeBanner2, ref explainedNumber);
							}
						}
						else
						{
							bool isMeleeWeapon2 = currentUsageItem2.IsMeleeWeapon;
							if (isMeleeWeapon2)
							{
								bool flag68 = characterObject4 != null;
								if (flag68)
								{
									Formation victimFormation2 = attackInformation.VictimFormation;
									bool flag69 = victimFormation2 != null && victimFormation2.ArrangementOrder.OrderEnum == 5;
									if (flag69)
									{
										PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.OneHanded.Basher, characterObject4, ref explainedNumber);
									}
								}
								bool flag70 = activeBanner2 != null;
								if (flag70)
								{
									BannerHelper.AddBannerBonusForBanner(DefaultBannerEffects.DecreasedMeleeAttackDamage, activeBanner2, ref explainedNumber);
								}
							}
						}
					}
					bool flag71 = flag6;
					if (flag71)
					{
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.SteelCoreShields, characterObject3, true, ref explainedNumber);
						bool flag72 = flag3;
						if (flag72)
						{
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.OneHanded.SteelCoreShields, characterObject4, ref explainedNumber);
						}
						attackCollisionData = collisionData;
						bool attackBlockedWithShield = attackCollisionData.AttackBlockedWithShield;
						if (attackBlockedWithShield)
						{
							attackCollisionData = collisionData;
							bool flag73 = !attackCollisionData.CorrectSideShieldBlock;
							if (flag73)
							{
								PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.ShieldWall, characterObject3, true, ref explainedNumber);
							}
						}
					}
					attackCollisionData = collisionData;
					bool isHorseCharge2 = attackCollisionData.IsHorseCharge;
					if (isHorseCharge2)
					{
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Polearm.SureFooted, characterObject3, true, ref explainedNumber);
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Athletics.Braced, characterObject3, true, ref explainedNumber);
						bool flag74 = characterObject4 != null;
						if (flag74)
						{
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Polearm.SureFooted, characterObject4, ref explainedNumber);
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Athletics.Braced, characterObject4, ref explainedNumber);
						}
					}
					attackCollisionData = collisionData;
					bool isFallDamage = attackCollisionData.IsFallDamage;
					if (isFallDamage)
					{
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Athletics.StrongLegs, characterObject3, true, ref explainedNumber);
					}
					PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Tactics.EliteReserves, characterObject4, ref explainedNumber);
				}
				num = explainedNumber.ResultNumber;
			}
			bool flag75 = characterObject != null && characterObject3 != null && !agent.IsHero && !agent.IsMainAgent;
			if (flag75)
			{
				switch (characterObject.Tier - characterObject3.Tier)
				{
				case 1:
					num *= 1.05f;
					break;
				case 2:
					num *= 1.1f;
					break;
				case 3:
					num *= 1.15f;
					break;
				case 4:
					num *= 1.2f;
					break;
				case 5:
					num *= 1.25f;
					break;
				case 6:
					num *= 1.3f;
					break;
				case 7:
					num *= 1.35f;
					break;
				case 8:
					num *= 1.4f;
					break;
				case 9:
					num *= 1.45f;
					break;
				case 10:
					num *= 1.5f;
					break;
				}
				switch (characterObject3.Tier - characterObject.Tier)
				{
				case 1:
					num *= 0.95f;
					break;
				case 2:
					num *= 0.9f;
					break;
				case 3:
					num *= 0.85f;
					break;
				case 4:
					num *= 0.8f;
					break;
				case 5:
					num *= 0.75f;
					break;
				case 6:
					num *= 0.7f;
					break;
				case 7:
					num *= 0.65f;
					break;
				case 8:
					num *= 0.6f;
					break;
				case 9:
					num *= 0.55f;
					break;
				case 10:
					num *= 0.5f;
					break;
				}
			}
			bool flag76 = agent != null && agent.IsHero && !agent.IsMainAgent;
			float result;
			if (flag76)
			{
				num *= 1.8f;
				result = MathF.Max(0f, num);
			}
			else
			{
				Agent agent2 = attackInformation.IsVictimAgentMount ? attackInformation.VictimAgent.RiderAgent : attackInformation.VictimAgent;
				bool flag77 = agent2 != null && agent2.IsHero && !agent2.IsMainAgent;
				if (flag77)
				{
					num *= 0.4f;
					result = MathF.Max(0f, num);
				}
				else
				{
					result = MathF.Max(0f, num);
				}
			}
			return result;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x000173D4 File Offset: 0x000155D4
		public override float GetKnockBackPenetration(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			float knockBackPenetration = base.GetKnockBackPenetration(attackerAgent, attackerWeapon, ref blow, ref collisionData);
			CharacterObject characterObject = attackerAgent.Character as CharacterObject;
			PartyBase agentParty = SpecialityHelper.GetAgentParty(attackerAgent);
			Hero agentPartyLeader = SpecialityHelper.GetAgentPartyLeader(attackerAgent);
			bool flag = agentParty != null && agentPartyLeader != null;
			if (flag)
			{
				HeroSpeciality heroSpeciality = TKCampaign.Current.SpecialitySystem.GetHeroSpeciality(agentPartyLeader, SpecialityCollection.DaJiShi);
				bool flag2 = heroSpeciality != null;
				if (flag2)
				{
					SpecialityHelper.AddElitePartyPerkBonusForCharacter(heroSpeciality, agentParty, ref knockBackPenetration, 3);
				}
			}
			return knockBackPenetration;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00017454 File Offset: 0x00015654
		public override float GetDismountPenetration(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			float dismountPenetration = base.GetDismountPenetration(attackerAgent, attackerWeapon, ref blow, ref collisionData);
			bool flag = attackerWeapon.RelevantSkill == DefaultSkills.Bow && attackerWeapon.IsConsumable;
			if (flag)
			{
				Hero agentPartyLeader = SpecialityHelper.GetAgentPartyLeader(attackerAgent);
				bool flag2 = agentPartyLeader != null;
				if (flag2)
				{
					SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.ArcherDismount, agentPartyLeader, ref dismountPenetration, 2);
				}
			}
			return dismountPenetration;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x000174B4 File Offset: 0x000156B4
		public override bool CanWeaponDismount(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			bool flag = base.CanWeaponDismount(attackerAgent, attackerWeapon, ref blow, ref collisionData);
			bool flag2 = flag;
			bool result;
			if (flag2)
			{
				result = flag;
			}
			else
			{
				bool flag3 = attackerWeapon.RelevantSkill == DefaultSkills.Bow && attackerWeapon.IsConsumable;
				if (flag3)
				{
					Hero agentPartyLeader = SpecialityHelper.GetAgentPartyLeader(attackerAgent);
					bool flag4 = agentPartyLeader != null;
					if (flag4)
					{
						SpecialityHelper.ApplySpecialityResult(SpecialityCollection.ArcherDismount, agentPartyLeader, ref flag);
					}
				}
				result = flag;
			}
			return result;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0001751C File Offset: 0x0001571C
		public override bool DecideCrushedThrough(Agent attackerAgent, Agent defenderAgent, float totalAttackEnergy, Agent.UsageDirection attackDirection, StrikeType strikeType, WeaponComponentData defendItem, bool isPassiveUsage)
		{
			EquipmentIndex wieldedItemIndex = attackerAgent.GetWieldedItemIndex(1);
			bool flag = wieldedItemIndex == -1;
			if (flag)
			{
				wieldedItemIndex = attackerAgent.GetWieldedItemIndex(0);
			}
			bool flag2 = wieldedItemIndex != -1 && attackerAgent.Equipment[wieldedItemIndex].CurrentUsageItem.IsPolearm;
			if (flag2)
			{
				bool flag3 = !defendItem.IsShield;
				if (flag3)
				{
					totalAttackEnergy = 60f;
				}
			}
			bool flag4 = wieldedItemIndex != -1 && !attackerAgent.Equipment[wieldedItemIndex].CurrentUsageItem.IsShield;
			if (flag4)
			{
				bool flag5 = !defendItem.IsShield;
				if (flag5)
				{
					totalAttackEnergy = 100f;
				}
			}
			return base.DecideCrushedThrough(attackerAgent, defenderAgent, totalAttackEnergy, attackDirection, strikeType, defendItem, isPassiveUsage);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000175E0 File Offset: 0x000157E0
		public override bool CanWeaponKnockDown(Agent attackerAgent, Agent victimAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			bool flag = base.CanWeaponKnockDown(attackerAgent, victimAgent, attackerWeapon, ref blow, ref collisionData);
			bool flag2 = flag;
			bool result;
			if (flag2)
			{
				result = flag;
			}
			else
			{
				bool flag3 = attackerWeapon.RelevantSkill == DefaultSkills.Bow && attackerWeapon.IsConsumable;
				if (flag3)
				{
					Hero agentPartyLeader = SpecialityHelper.GetAgentPartyLeader(attackerAgent);
					bool flag4 = agentPartyLeader != null;
					if (flag4)
					{
						SpecialityHelper.ApplySpecialityResult(SpecialityCollection.ArcherKnockDown, agentPartyLeader, ref flag);
					}
				}
				bool flag5 = attackerAgent.IsHero && attackerAgent.Character.Level > 30;
				if (flag5)
				{
					flag = true;
				}
				bool flag6 = victimAgent != null && victimAgent.IsHero && victimAgent.Character.Level > 30;
				if (flag6)
				{
					flag = false;
				}
				result = flag;
			}
			return result;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00017698 File Offset: 0x00015898
		public override float GetKnockDownPenetration(Agent attackerAgent, WeaponComponentData attackerWeapon, in Blow blow, in AttackCollisionData collisionData)
		{
			float num = base.GetKnockDownPenetration(attackerAgent, attackerWeapon, ref blow, ref collisionData);
			bool flag = attackerWeapon.RelevantSkill == DefaultSkills.Bow && attackerWeapon.IsConsumable;
			if (flag)
			{
				CharacterObject characterObject = ((attackerAgent != null) ? attackerAgent.Character : null) as CharacterObject;
				AttackCollisionData attackCollisionData = collisionData;
				bool flag2 = attackCollisionData.VictimHitBodyPart == 8;
				if (flag2)
				{
					num += 0.1f;
				}
				else
				{
					attackCollisionData = collisionData;
					bool flag3 = attackCollisionData.VictimHitBodyPart == 0;
					if (flag3)
					{
						num += 0.15f;
					}
				}
				Hero agentPartyLeader = SpecialityHelper.GetAgentPartyLeader(attackerAgent);
				bool flag4 = agentPartyLeader != null;
				if (flag4)
				{
					SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.ArcherKnockDown, agentPartyLeader, ref num, 2);
				}
			}
			return num;
		}
	}
}
