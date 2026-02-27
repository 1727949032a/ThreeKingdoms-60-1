using System;
using System.Collections.Generic;
using Helpers;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000058 RID: 88
	public class TKAgentStatCalculateModel : SandboxAgentStatCalculateModel
	{
		// Token: 0x060001B7 RID: 439 RVA: 0x00017880 File Offset: 0x00015A80
		public override float GetDifficultyModifier()
		{
			Campaign campaign = Campaign.Current;
			bool flag = campaign == null;
			float? num;
			if (flag)
			{
				num = null;
			}
			else
			{
				GameModels models = campaign.Models;
				bool flag2 = models == null;
				if (flag2)
				{
					num = null;
				}
				else
				{
					DifficultyModel difficultyModel = models.DifficultyModel;
					num = ((difficultyModel != null) ? new float?(difficultyModel.GetCombatAIDifficultyMultiplier()) : null);
				}
			}
			float? num2 = num;
			bool flag3 = num2 == null;
			float result;
			if (flag3)
			{
				result = 0.5f;
			}
			else
			{
				result = num2.GetValueOrDefault();
			}
			return result;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0001791C File Offset: 0x00015B1C
		public override bool CanAgentRideMount(Agent agent, Agent targetMount)
		{
			return agent.CheckSkillForMounting(targetMount);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00017938 File Offset: 0x00015B38
		public override void InitializeAgentStats(Agent agent, Equipment spawnEquipment, AgentDrivenProperties agentDrivenProperties, AgentBuildData agentBuildData)
		{
			agentDrivenProperties.ArmorEncumbrance = this.GetEffectiveArmorEncumbrance(agent, spawnEquipment);
			bool isHero = agent.IsHero;
			if (isHero)
			{
				CharacterObject characterObject = agent.Character as CharacterObject;
				AgentFlag agentFlag = agent.GetAgentFlags();
				bool perkValue = characterObject.GetPerkValue(DefaultPerks.Bow.HorseMaster);
				if (perkValue)
				{
					agentFlag |= 16777216;
				}
				bool perkValue2 = characterObject.GetPerkValue(DefaultPerks.Crossbow.MountedCrossbowman);
				if (perkValue2)
				{
					agentFlag |= 33554432;
				}
				bool perkValue3 = characterObject.GetPerkValue(DefaultPerks.TwoHanded.ProjectileDeflection);
				if (perkValue3)
				{
					agentFlag |= 67108864;
				}
				agent.SetAgentFlags(agentFlag);
			}
			else
			{
				agent.HealthLimit = this.GetEffectiveMaxHealth(agent);
				agent.Health = agent.HealthLimit;
			}
			this.UpdateAgentStats(agent, agentDrivenProperties);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x000179F4 File Offset: 0x00015BF4
		public override void InitializeMissionEquipment(Agent agent)
		{
			bool isHuman = agent.IsHuman;
			if (isHuman)
			{
				CharacterObject characterObject = agent.Character as CharacterObject;
				bool flag = characterObject != null;
				if (flag)
				{
					bool flag2 = agent == null;
					object obj;
					if (flag2)
					{
						obj = null;
					}
					else
					{
						IAgentOriginBase origin = agent.Origin;
						obj = ((origin != null) ? origin.BattleCombatant : null);
					}
					PartyBase partyBase = (PartyBase)obj;
					MapEvent mapEvent = (partyBase != null) ? partyBase.MapEvent : null;
					MobileParty mobileParty = (partyBase != null && partyBase.IsMobile) ? partyBase.MobileParty : null;
					CharacterObject characterObject2 = PartyBaseHelper.GetVisualPartyLeader(partyBase);
					bool flag3 = characterObject2 == characterObject;
					if (flag3)
					{
						characterObject2 = null;
					}
					MissionEquipment equipment = agent.Equipment;
					for (int i = 0; i < 5; i++)
					{
						EquipmentIndex equipmentIndex = i;
						MissionWeapon missionWeapon = equipment[equipmentIndex];
						bool flag4 = !missionWeapon.IsEmpty;
						if (flag4)
						{
							WeaponComponentData currentUsageItem = missionWeapon.CurrentUsageItem;
							bool flag5 = currentUsageItem != null;
							if (flag5)
							{
								bool flag6 = currentUsageItem.IsConsumable && currentUsageItem.RelevantSkill != null;
								if (flag6)
								{
									ExplainedNumber explainedNumber;
									explainedNumber..ctor(0f, false, null);
									bool flag7 = currentUsageItem.RelevantSkill == DefaultSkills.Bow;
									if (flag7)
									{
										PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.DeepQuivers, characterObject, true, ref explainedNumber);
										bool flag8 = characterObject2 != null && characterObject2.GetPerkValue(DefaultPerks.Bow.DeepQuivers);
										if (flag8)
										{
											explainedNumber.Add(DefaultPerks.Bow.DeepQuivers.SecondaryBonus, null, null);
										}
									}
									else
									{
										bool flag9 = currentUsageItem.RelevantSkill == DefaultSkills.Crossbow;
										if (flag9)
										{
											PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Crossbow.Fletcher, characterObject, true, ref explainedNumber);
											bool flag10 = characterObject2 != null && characterObject2.GetPerkValue(DefaultPerks.Crossbow.Fletcher);
											if (flag10)
											{
												explainedNumber.Add(DefaultPerks.Crossbow.Fletcher.SecondaryBonus, null, null);
											}
										}
										else
										{
											bool flag11 = currentUsageItem.RelevantSkill == DefaultSkills.Throwing;
											if (flag11)
											{
												PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.WellPrepared, characterObject, true, ref explainedNumber);
												PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.Resourceful, characterObject, true, ref explainedNumber);
												bool hasMount = agent.HasMount;
												if (hasMount)
												{
													PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.Saddlebags, characterObject, true, ref explainedNumber);
												}
												PerkHelper.AddPerkBonusForParty(DefaultPerks.Throwing.WellPrepared, mobileParty, false, ref explainedNumber);
											}
										}
									}
									int num = MathF.Round(explainedNumber.ResultNumber);
									ExplainedNumber explainedNumber2;
									explainedNumber2..ctor((float)((int)missionWeapon.Amount + num), false, null);
									bool flag12 = mobileParty != null && mapEvent != null && mapEvent.AttackerSide == partyBase.MapEventSide && mapEvent.EventType == 5;
									if (flag12)
									{
										PerkHelper.AddPerkBonusForParty(DefaultPerks.Engineering.MilitaryPlanner, mobileParty, true, ref explainedNumber2);
									}
									int num2 = MathF.Round(explainedNumber2.ResultNumber);
									bool flag13 = num2 != (int)missionWeapon.Amount;
									if (flag13)
									{
										equipment.SetAmountOfSlot(equipmentIndex, (short)num2, true);
									}
								}
								else
								{
									bool isShield = currentUsageItem.IsShield;
									if (isShield)
									{
										ExplainedNumber explainedNumber3;
										explainedNumber3..ctor((float)missionWeapon.HitPoints, false, null);
										PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Engineering.Scaffolds, characterObject, false, ref explainedNumber3);
										int num3 = MathF.Round(explainedNumber3.ResultNumber);
										bool flag14 = num3 != (int)missionWeapon.HitPoints;
										if (flag14)
										{
											equipment.SetHitPointsOfSlot(equipmentIndex, (short)num3, true);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00017D34 File Offset: 0x00015F34
		public override void UpdateAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			bool isHuman = agent.IsHuman;
			if (isHuman)
			{
				this.UpdateHumanStats(agent, agentDrivenProperties);
			}
			else
			{
				this.UpdateHorseStats(agent, agentDrivenProperties);
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00017D64 File Offset: 0x00015F64
		public override int GetEffectiveSkill(Agent agent, SkillObject skill)
		{
			ExplainedNumber explainedNumber;
			explainedNumber..ctor((float)base.GetEffectiveSkill(agent, skill), false, null);
			CharacterObject characterObject = agent.Character as CharacterObject;
			Formation formation = agent.Formation;
			IAgentOriginBase origin = agent.Origin;
			PartyBase partyBase = (PartyBase)((origin != null) ? origin.BattleCombatant : null);
			MobileParty mobileParty = (partyBase != null && partyBase.IsMobile) ? partyBase.MobileParty : null;
			bool flag = formation == null;
			object obj;
			if (flag)
			{
				obj = null;
			}
			else
			{
				Agent captain = formation.Captain;
				obj = ((captain != null) ? captain.Character : null);
			}
			CharacterObject characterObject2 = obj as CharacterObject;
			bool flag2 = characterObject2 == characterObject;
			if (flag2)
			{
				characterObject2 = null;
			}
			bool flag3 = characterObject2 != null;
			if (flag3)
			{
				bool flag4 = skill == DefaultSkills.Bow || skill == DefaultSkills.Crossbow || skill == DefaultSkills.Throwing;
				bool flag5 = skill == DefaultSkills.OneHanded || skill == DefaultSkills.TwoHanded || skill == DefaultSkills.Polearm;
				bool flag6 = characterObject != null && ((characterObject.IsInfantry && flag4) || (characterObject.IsRanged && flag5));
				if (flag6)
				{
					PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Throwing.FlexibleFighter, characterObject2, ref explainedNumber);
				}
			}
			bool flag7 = skill == DefaultSkills.Bow;
			if (flag7)
			{
				bool flag8 = characterObject2 != null;
				if (flag8)
				{
					PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Bow.DeadAim, characterObject2, ref explainedNumber);
					bool flag9 = characterObject != null && characterObject.HasMount();
					if (flag9)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Bow.HorseMaster, characterObject2, ref explainedNumber);
					}
				}
			}
			else
			{
				bool flag10 = skill == DefaultSkills.Throwing;
				if (flag10)
				{
					bool flag11 = characterObject2 != null;
					if (flag11)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Athletics.StrongArms, characterObject2, ref explainedNumber);
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Throwing.RunningThrow, characterObject2, ref explainedNumber);
					}
				}
				else
				{
					bool flag12 = skill == DefaultSkills.Crossbow && characterObject2 != null;
					if (flag12)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Crossbow.DonkeysSwiftness, characterObject2, ref explainedNumber);
					}
				}
			}
			bool flag13 = mobileParty != null && mobileParty.HasPerk(DefaultPerks.Roguery.OneOfTheFamily, false) && characterObject != null && characterObject.Occupation == 15 && (skill.CharacterAttribute == DefaultCharacterAttributes.Vigor || skill.CharacterAttribute == DefaultCharacterAttributes.Control);
			if (flag13)
			{
				explainedNumber.Add(DefaultPerks.Roguery.OneOfTheFamily.PrimaryBonus, DefaultPerks.Roguery.OneOfTheFamily.Name, null);
			}
			bool flag14 = characterObject != null && characterObject.HasMount();
			if (flag14)
			{
				bool flag15 = skill == DefaultSkills.Riding && characterObject2 != null;
				if (flag15)
				{
					PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Riding.NimbleSteed, characterObject2, ref explainedNumber);
				}
			}
			else
			{
				bool flag16 = mobileParty != null && formation != null;
				if (flag16)
				{
					bool flag17 = skill == DefaultSkills.OneHanded || skill == DefaultSkills.TwoHanded || skill == DefaultSkills.Polearm;
					bool flag18 = formation.ArrangementOrder.OrderEnum == 5;
					bool flag19 = flag17 && flag18;
					if (flag19)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Polearm.Phalanx, mobileParty, true, ref explainedNumber);
					}
				}
				bool flag20 = characterObject2 != null;
				if (flag20)
				{
					bool flag21 = skill == DefaultSkills.OneHanded;
					if (flag21)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.OneHanded.WrappedHandles, characterObject2, ref explainedNumber);
					}
					else
					{
						bool flag22 = skill == DefaultSkills.TwoHanded;
						if (flag22)
						{
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.TwoHanded.StrongGrip, characterObject2, ref explainedNumber);
						}
						else
						{
							bool flag23 = skill == DefaultSkills.Polearm;
							if (flag23)
							{
								PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Polearm.CleanThrust, characterObject2, ref explainedNumber);
								PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Polearm.CounterWeight, characterObject2, ref explainedNumber);
							}
						}
					}
				}
			}
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000180D0 File Offset: 0x000162D0
		public override float GetWeaponDamageMultiplier(Agent agent, WeaponComponentData weapon)
		{
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(1f, false, null);
			SkillObject skillObject = (weapon != null) ? weapon.RelevantSkill : null;
			CharacterObject characterObject;
			bool flag = (characterObject = (agent.Character as CharacterObject)) != null && skillObject != null;
			if (flag)
			{
				bool flag2 = skillObject == DefaultSkills.OneHanded;
				if (flag2)
				{
					int effectiveSkill = this.GetEffectiveSkill(agent, skillObject);
					SkillHelper.AddSkillBonusForCharacter(skillObject, DefaultSkillEffects.OneHandedDamage, characterObject, ref explainedNumber, effectiveSkill, true, 0);
				}
				else
				{
					bool flag3 = skillObject == DefaultSkills.TwoHanded;
					if (flag3)
					{
						int effectiveSkill2 = this.GetEffectiveSkill(agent, skillObject);
						SkillHelper.AddSkillBonusForCharacter(skillObject, DefaultSkillEffects.TwoHandedDamage, characterObject, ref explainedNumber, effectiveSkill2, true, 0);
					}
					else
					{
						bool flag4 = skillObject == DefaultSkills.Polearm;
						if (flag4)
						{
							int effectiveSkill3 = this.GetEffectiveSkill(agent, skillObject);
							SkillHelper.AddSkillBonusForCharacter(skillObject, DefaultSkillEffects.PolearmDamage, characterObject, ref explainedNumber, effectiveSkill3, true, 0);
						}
						else
						{
							bool flag5 = skillObject == DefaultSkills.Bow;
							if (flag5)
							{
								int effectiveSkill4 = this.GetEffectiveSkill(agent, skillObject);
								SkillHelper.AddSkillBonusForCharacter(skillObject, DefaultSkillEffects.BowDamage, characterObject, ref explainedNumber, effectiveSkill4, true, 0);
							}
							else
							{
								bool flag6 = skillObject == DefaultSkills.Throwing;
								if (flag6)
								{
									int effectiveSkill5 = this.GetEffectiveSkill(agent, skillObject);
									SkillHelper.AddSkillBonusForCharacter(skillObject, DefaultSkillEffects.ThrowingDamage, characterObject, ref explainedNumber, effectiveSkill5, true, 0);
								}
							}
						}
					}
				}
			}
			return Math.Max(0f, explainedNumber.ResultNumber);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00018220 File Offset: 0x00016420
		public override float GetKnockBackResistance(Agent agent)
		{
			bool isHuman = agent.IsHuman;
			float result;
			if (isHuman)
			{
				int effectiveSkill = this.GetEffectiveSkill(agent, DefaultSkills.Athletics);
				float val = DefaultSkillEffects.KnockBackResistance.GetPrimaryValue(effectiveSkill) * 0.01f;
				result = Math.Max(0f, val);
			}
			else
			{
				result = float.MaxValue;
			}
			return result;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00018270 File Offset: 0x00016470
		public override float GetKnockDownResistance(Agent agent, StrikeType strikeType = -1)
		{
			bool isHuman = agent.IsHuman;
			float result;
			if (isHuman)
			{
				int effectiveSkill = this.GetEffectiveSkill(agent, DefaultSkills.Athletics);
				float num = DefaultSkillEffects.KnockDownResistance.GetPrimaryValue(effectiveSkill) * 0.01f;
				bool hasMount = agent.HasMount;
				if (hasMount)
				{
					num += 0.1f;
				}
				else
				{
					bool flag = strikeType == 1;
					if (flag)
					{
						num += 0.15f;
					}
				}
				result = Math.Max(0f, num);
			}
			else
			{
				result = float.MaxValue;
			}
			return result;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000182EC File Offset: 0x000164EC
		public override float GetDismountResistance(Agent agent)
		{
			bool isHuman = agent.IsHuman;
			float result;
			if (isHuman)
			{
				int effectiveSkill = this.GetEffectiveSkill(agent, DefaultSkills.Riding);
				float val = DefaultSkillEffects.DismountResistance.GetPrimaryValue(effectiveSkill) * 0.01f;
				result = Math.Max(0f, val);
			}
			else
			{
				result = float.MaxValue;
			}
			return result;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0001833C File Offset: 0x0001653C
		public override float GetWeaponInaccuracy(Agent agent, WeaponComponentData weapon, int weaponSkill)
		{
			CharacterObject characterObject = agent.Character as CharacterObject;
			Formation formation = agent.Formation;
			bool flag = formation == null;
			object obj;
			if (flag)
			{
				obj = null;
			}
			else
			{
				Agent captain = formation.Captain;
				obj = ((captain != null) ? captain.Character : null);
			}
			CharacterObject characterObject2 = obj as CharacterObject;
			bool flag2 = characterObject == characterObject2;
			if (flag2)
			{
				characterObject2 = null;
			}
			float num = 0f;
			bool isRangedWeapon = weapon.IsRangedWeapon;
			if (isRangedWeapon)
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(1f, false, null);
				bool flag3 = characterObject != null;
				if (flag3)
				{
					bool flag4 = weapon.RelevantSkill == DefaultSkills.Bow;
					if (flag4)
					{
						SkillHelper.AddSkillBonusForCharacter(DefaultSkills.Bow, DefaultSkillEffects.BowAccuracy, characterObject, ref explainedNumber, weaponSkill, false, 0);
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Bow.QuickAdjustments, characterObject2, ref explainedNumber);
					}
					else
					{
						bool flag5 = weapon.RelevantSkill == DefaultSkills.Crossbow;
						if (flag5)
						{
							SkillHelper.AddSkillBonusForCharacter(DefaultSkills.Crossbow, DefaultSkillEffects.CrossbowAccuracy, characterObject, ref explainedNumber, weaponSkill, false, 0);
						}
						else
						{
							bool flag6 = weapon.RelevantSkill == DefaultSkills.Throwing;
							if (flag6)
							{
								SkillHelper.AddSkillBonusForCharacter(DefaultSkills.Throwing, DefaultSkillEffects.ThrowingAccuracy, characterObject, ref explainedNumber, weaponSkill, false, 0);
							}
						}
					}
				}
				num = (100f - (float)weapon.Accuracy) * explainedNumber.ResultNumber * 0.001f;
			}
			else
			{
				bool flag7 = Extensions.HasAllFlags<WeaponFlags>(weapon.WeaponFlags, 64L);
				if (flag7)
				{
					num = 1f - (float)weaponSkill * 0.01f;
				}
			}
			return MathF.Max(num, 0f);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000184BC File Offset: 0x000166BC
		public override float GetInteractionDistance(Agent agent)
		{
			CharacterObject characterObject;
			bool flag = agent.HasMount && (characterObject = (agent.Character as CharacterObject)) != null && characterObject.GetPerkValue(DefaultPerks.Throwing.LongReach);
			float result;
			if (flag)
			{
				result = 3f;
			}
			else
			{
				result = base.GetInteractionDistance(agent);
			}
			return result;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00018508 File Offset: 0x00016708
		public override float GetMaxCameraZoom(Agent agent)
		{
			CharacterObject characterObject = agent.Character as CharacterObject;
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(1f, false, null);
			bool flag = characterObject != null;
			if (flag)
			{
				MissionEquipment equipment = agent.Equipment;
				EquipmentIndex wieldedItemIndex = agent.GetWieldedItemIndex(0);
				WeaponComponentData weaponComponentData = (wieldedItemIndex != -1) ? equipment[wieldedItemIndex].CurrentUsageItem : null;
				bool flag2 = weaponComponentData != null;
				if (flag2)
				{
					bool flag3 = weaponComponentData.RelevantSkill == DefaultSkills.Bow;
					if (flag3)
					{
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.EagleEye, characterObject, true, ref explainedNumber);
					}
					else
					{
						bool flag4 = weaponComponentData.RelevantSkill == DefaultSkills.Crossbow;
						if (flag4)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Crossbow.LongShots, characterObject, true, ref explainedNumber);
						}
						else
						{
							bool flag5 = weaponComponentData.RelevantSkill == DefaultSkills.Throwing;
							if (flag5)
							{
								PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.Focus, characterObject, true, ref explainedNumber);
							}
						}
					}
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x000185F8 File Offset: 0x000167F8
		private List<PerkObject> GetPerksOfAgent(CharacterObject agentCharacter, SkillObject skill = null, bool filterPerkRole = false, SkillEffect.PerkRole perkRole = 12)
		{
			List<PerkObject> list = new List<PerkObject>();
			bool flag = agentCharacter != null;
			if (flag)
			{
				foreach (PerkObject perkObject in PerkObject.All)
				{
					bool flag2 = agentCharacter.GetPerkValue(perkObject) && (skill == null || skill == perkObject.Skill);
					if (flag2)
					{
						if (filterPerkRole)
						{
							bool flag3 = perkObject.PrimaryRole == perkRole || perkObject.SecondaryRole == perkRole;
							if (flag3)
							{
								list.Add(perkObject);
							}
						}
						else
						{
							list.Add(perkObject);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000186C4 File Offset: 0x000168C4
		public override string GetMissionDebugInfoForAgent(Agent agent)
		{
			string text = "";
			text += "Base: Initial stats modified only by skills\n";
			text += "Effective (Eff): Stats that are modified by perks & mission effects\n\n";
			string text2 = "{0,-20}";
			text = string.Concat(new string[]
			{
				text,
				string.Format(text2, "Name"),
				": ",
				agent.Name,
				"\n"
			});
			text = string.Concat(new object[]
			{
				text,
				string.Format(text2, "Age"),
				": ",
				(int)agent.Age,
				"\n"
			});
			text = string.Concat(new object[]
			{
				text,
				string.Format(text2, "Health"),
				": ",
				agent.Health,
				"\n"
			});
			int num = agent.IsHuman ? agent.Character.MaxHitPoints() : agent.Monster.HitPoints;
			text = string.Concat(new object[]
			{
				text,
				string.Format(text2, "Max.Health"),
				": ",
				num,
				"(Base)\n"
			});
			text = string.Concat(new object[]
			{
				text,
				string.Format(text2, ""),
				"  ",
				MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveMaxHealth(agent),
				"(Eff)\n"
			});
			text = string.Concat(new string[]
			{
				text,
				string.Format(text2, "Team"),
				": ",
				(agent.Team != null) ? (agent.Team.IsAttacker ? "Attacker" : "Defender") : "N/A",
				"\n"
			});
			bool isHuman = agent.IsHuman;
			if (isHuman)
			{
				string format = text2 + ": {1,4:G}, {2,4:G}";
				text += "-------------------------------------\n";
				text = text + string.Format(text2 + ": {1,4}, {2,4}", "Skills", "Base", "Eff") + "\n";
				text += "-------------------------------------\n";
				foreach (SkillObject skillObject in Skills.All)
				{
					int skillValue = agent.Character.GetSkillValue(skillObject);
					int effectiveSkill = MissionGameModels.Current.AgentStatCalculateModel.GetEffectiveSkill(agent, skillObject);
					string str = string.Format(format, skillObject.Name, skillValue, effectiveSkill);
					text = text + str + "\n";
				}
				text += "-------------------------------------\n";
				CharacterObject agentCharacter = agent.Character as CharacterObject;
				string debugPerkInfoForAgent = this.GetDebugPerkInfoForAgent(agentCharacter, false, 12);
				bool flag = debugPerkInfoForAgent.Length > 0;
				if (flag)
				{
					text = text + string.Format(text2 + ": ", "Perks") + "\n";
					text += "-------------------------------------\n";
					text += debugPerkInfoForAgent;
					text += "-------------------------------------\n";
				}
				Formation formation = agent.Formation;
				bool flag2 = formation == null;
				object obj;
				if (flag2)
				{
					obj = null;
				}
				else
				{
					Agent captain = formation.Captain;
					obj = ((captain != null) ? captain.Character : null);
				}
				CharacterObject characterObject = obj as CharacterObject;
				string debugPerkInfoForAgent2 = this.GetDebugPerkInfoForAgent(characterObject, true, 13);
				bool flag3 = debugPerkInfoForAgent2.Length > 0;
				if (flag3)
				{
					text = string.Concat(new object[]
					{
						text,
						string.Format(text2 + ": ", "Captain Perks"),
						characterObject.Name,
						"\n"
					});
					text += "-------------------------------------\n";
					text += debugPerkInfoForAgent2;
					text += "-------------------------------------\n";
				}
				IAgentOriginBase origin = agent.Origin;
				PartyBase partyBase = (PartyBase)((origin != null) ? origin.BattleCombatant : null);
				bool flag4 = partyBase == null;
				PartyBase partyBase2;
				if (flag4)
				{
					partyBase2 = null;
				}
				else
				{
					MobileParty mobileParty = partyBase.MobileParty;
					partyBase2 = ((mobileParty != null) ? mobileParty.Party : null);
				}
				CharacterObject visualPartyLeader = PartyBaseHelper.GetVisualPartyLeader(partyBase2);
				string debugPerkInfoForAgent3 = this.GetDebugPerkInfoForAgent(visualPartyLeader, true, 5);
				bool flag5 = debugPerkInfoForAgent3.Length > 0;
				if (flag5)
				{
					text = string.Concat(new object[]
					{
						text,
						string.Format(text2 + ": ", "Party Leader Perks"),
						visualPartyLeader.Name,
						"\n"
					});
					text += "-------------------------------------\n";
					text += debugPerkInfoForAgent3;
					text += "-------------------------------------\n";
				}
			}
			return text;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00018B94 File Offset: 0x00016D94
		private float GetEffectiveArmorEncumbrance(Agent agent, Equipment equipment)
		{
			float totalWeightOfArmor = equipment.GetTotalWeightOfArmor(agent.IsHuman);
			float num = 1f;
			CharacterObject characterObject;
			bool flag = (characterObject = (agent.Character as CharacterObject)) != null && characterObject.GetPerkValue(DefaultPerks.Athletics.FormFittingArmor);
			if (flag)
			{
				num += DefaultPerks.Athletics.FormFittingArmor.PrimaryBonus;
			}
			return MathF.Max(0f, totalWeightOfArmor * num);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00018BF8 File Offset: 0x00016DF8
		public override float GetEffectiveMaxHealth(Agent agent)
		{
			bool isHero = agent.IsHero;
			float result;
			if (isHero)
			{
				result = (float)agent.Character.MaxHitPoints();
			}
			else
			{
				float baseHealthLimit = agent.BaseHealthLimit;
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(baseHealthLimit, false, null);
				bool isHuman = agent.IsHuman;
				if (isHuman)
				{
					CharacterObject characterObject = agent.Character as CharacterObject;
					IAgentOriginBase origin = agent.Origin;
					PartyBase partyBase = (PartyBase)((origin != null) ? origin.BattleCombatant : null);
					MobileParty mobileParty = (partyBase != null) ? partyBase.MobileParty : null;
					bool flag = mobileParty == null;
					CharacterObject characterObject2;
					if (flag)
					{
						characterObject2 = null;
					}
					else
					{
						Hero leaderHero = mobileParty.LeaderHero;
						characterObject2 = ((leaderHero != null) ? leaderHero.CharacterObject : null);
					}
					CharacterObject characterObject3 = characterObject2;
					bool flag2 = characterObject != null && characterObject3 != null;
					if (flag2)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.TwoHanded.ThickHides, mobileParty, false, ref explainedNumber);
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Polearm.HardyFrontline, mobileParty, true, ref explainedNumber);
						bool isRanged = characterObject.IsRanged;
						if (isRanged)
						{
							PerkHelper.AddPerkBonusForParty(DefaultPerks.Crossbow.PickedShots, mobileParty, false, ref explainedNumber);
						}
						bool flag3 = !agent.HasMount;
						if (flag3)
						{
							PerkHelper.AddPerkBonusForParty(DefaultPerks.Athletics.WellBuilt, mobileParty, false, ref explainedNumber);
							PerkHelper.AddPerkBonusForParty(DefaultPerks.Polearm.HardKnock, mobileParty, false, ref explainedNumber);
							bool isInfantry = characterObject.IsInfantry;
							if (isInfantry)
							{
								PerkHelper.AddPerkBonusForParty(DefaultPerks.OneHanded.UnwaveringDefense, mobileParty, false, ref explainedNumber);
							}
						}
						bool perkValue = characterObject3.GetPerkValue(DefaultPerks.Medicine.MinisterOfHealth);
						if (perkValue)
						{
							int num = (int)((float)MathF.Max(characterObject3.GetSkillValue(DefaultSkills.Medicine) - Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus, 0) * DefaultPerks.Medicine.MinisterOfHealth.PrimaryBonus);
							bool flag4 = num > 0;
							if (flag4)
							{
								explainedNumber.Add((float)num, null, null);
							}
						}
					}
				}
				else
				{
					Agent riderAgent = agent.RiderAgent;
					bool flag5 = riderAgent != null;
					if (flag5)
					{
						CharacterObject characterObject4 = riderAgent.Character as CharacterObject;
						IAgentOriginBase origin2 = riderAgent.Origin;
						object obj = (origin2 != null) ? origin2.BattleCombatant : null;
						PartyBase partyBase2 = (PartyBase)obj;
						MobileParty mobileParty2 = (partyBase2 != null) ? partyBase2.MobileParty : null;
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.Sledges, mobileParty2, false, ref explainedNumber);
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Riding.Veterinary, characterObject4, true, ref explainedNumber);
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Riding.Veterinary, mobileParty2, false, ref explainedNumber);
					}
				}
				result = explainedNumber.ResultNumber;
			}
			return result;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00018E54 File Offset: 0x00017054
		public override float GetEnvironmentSpeedFactor(Agent agent)
		{
			Scene scene = agent.Mission.Scene;
			float num = 1f;
			bool flag = !agent.Mission.Scene.IsAtmosphereIndoor;
			if (flag)
			{
				bool flag2 = agent.Mission.Scene.GetRainDensity() > 0f;
				if (flag2)
				{
					num *= 0.9f;
				}
				bool flag3 = !agent.IsHuman && CampaignTime.Now.IsNightTime;
				if (flag3)
				{
					num *= 0.9f;
				}
			}
			return num;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00018EE4 File Offset: 0x000170E4
		private string GetDebugPerkInfoForAgent(CharacterObject agentCharacter, bool filterPerkRole = false, SkillEffect.PerkRole perkRole = 12)
		{
			string text = "";
			string format = "{0,-18}";
			bool flag = this.GetPerksOfAgent(agentCharacter, null, filterPerkRole, perkRole).Count > 0;
			if (flag)
			{
				foreach (SkillObject skillObject in Skills.All)
				{
					List<PerkObject> perksOfAgent = this.GetPerksOfAgent(agentCharacter, skillObject, filterPerkRole, perkRole);
					bool flag2 = perksOfAgent != null && perksOfAgent.Count > 0;
					if (flag2)
					{
						string text2 = string.Format(format, skillObject.Name) + ": ";
						int num = 5;
						int num2 = 0;
						foreach (PerkObject perkObject in perksOfAgent)
						{
							string str = perkObject.Name.ToString();
							bool flag3 = num2 == num;
							if (flag3)
							{
								text2 = text2 + "\n" + string.Format(format, "") + "  ";
								num2 = 0;
							}
							text2 = text2 + str + ", ";
							num2++;
						}
						text2 = text2.Remove(text2.LastIndexOf(",", StringComparison.Ordinal));
						text = text + text2 + "\n";
					}
				}
			}
			return text;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00019080 File Offset: 0x00017280
		private void UpdateHumanStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			Equipment spawnEquipment = agent.SpawnEquipment;
			agentDrivenProperties.ArmorHead = spawnEquipment.GetHeadArmorSum();
			agentDrivenProperties.ArmorTorso = spawnEquipment.GetHumanBodyArmorSum();
			agentDrivenProperties.ArmorLegs = spawnEquipment.GetLegArmorSum();
			agentDrivenProperties.ArmorArms = spawnEquipment.GetArmArmorSum();
			BasicCharacterObject character = agent.Character;
			CharacterObject characterObject = character as CharacterObject;
			MissionEquipment equipment = agent.Equipment;
			float num = equipment.GetTotalWeightOfWeapons();
			float effectiveArmorEncumbrance = this.GetEffectiveArmorEncumbrance(agent, spawnEquipment);
			int weight = agent.Monster.Weight;
			EquipmentIndex wieldedItemIndex = agent.GetWieldedItemIndex(0);
			EquipmentIndex wieldedItemIndex2 = agent.GetWieldedItemIndex(1);
			bool flag = wieldedItemIndex != -1;
			if (flag)
			{
				ItemObject item = equipment[wieldedItemIndex].Item;
				WeaponComponent weaponComponent = item.WeaponComponent;
				bool flag2 = weaponComponent != null;
				if (flag2)
				{
					ItemObject.ItemTypeEnum itemType = weaponComponent.GetItemType();
					bool flag3 = false;
					bool flag4 = characterObject != null;
					if (flag4)
					{
						bool flag5 = itemType == 8 && characterObject.GetPerkValue(DefaultPerks.Bow.RangersSwiftness);
						bool flag6 = itemType == 9 && characterObject.GetPerkValue(DefaultPerks.Crossbow.LooseAndMove);
						flag3 = (flag5 || flag6);
					}
					bool flag7 = !flag3;
					if (flag7)
					{
						float realWeaponLength = weaponComponent.PrimaryWeapon.GetRealWeaponLength();
						num += 4f * MathF.Sqrt(realWeaponLength) * item.Weight;
					}
				}
			}
			bool flag8 = wieldedItemIndex2 != -1;
			if (flag8)
			{
				ItemObject item2 = equipment[wieldedItemIndex2].Item;
				WeaponComponentData primaryWeapon = item2.PrimaryWeapon;
				bool flag9 = primaryWeapon != null && Extensions.HasAnyFlag<WeaponFlags>(primaryWeapon.WeaponFlags, 268435456L) && (characterObject == null || !characterObject.GetPerkValue(DefaultPerks.OneHanded.ShieldBearer));
				if (flag9)
				{
					num += 1.5f * item2.Weight;
				}
			}
			agentDrivenProperties.WeaponsEncumbrance = num;
			agentDrivenProperties.ArmorEncumbrance = effectiveArmorEncumbrance;
			float num2 = effectiveArmorEncumbrance + num;
			EquipmentIndex wieldedItemIndex3 = agent.GetWieldedItemIndex(0);
			WeaponComponentData weaponComponentData = (wieldedItemIndex3 != -1) ? equipment[wieldedItemIndex3].CurrentUsageItem : null;
			EquipmentIndex wieldedItemIndex4 = agent.GetWieldedItemIndex(1);
			WeaponComponentData weaponComponentData2 = (wieldedItemIndex4 != -1) ? equipment[wieldedItemIndex4].CurrentUsageItem : null;
			agentDrivenProperties.SwingSpeedMultiplier = 0.93f;
			agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier = 0.93f;
			agentDrivenProperties.HandlingMultiplier = 1f;
			agentDrivenProperties.ShieldBashStunDurationMultiplier = 1f;
			agentDrivenProperties.KickStunDurationMultiplier = 1f;
			agentDrivenProperties.ReloadSpeed = 0.93f;
			agentDrivenProperties.MissileSpeedMultiplier = 1f;
			agentDrivenProperties.ReloadMovementPenaltyFactor = 1f;
			base.SetAllWeaponInaccuracy(agent, agentDrivenProperties, wieldedItemIndex3, weaponComponentData);
			int effectiveSkill = this.GetEffectiveSkill(agent, DefaultSkills.Athletics);
			int effectiveSkill2 = this.GetEffectiveSkill(agent, DefaultSkills.Riding);
			bool flag10 = weaponComponentData != null;
			if (flag10)
			{
				WeaponComponentData weaponComponentData3 = weaponComponentData;
				int effectiveSkillForWeapon = this.GetEffectiveSkillForWeapon(agent, weaponComponentData3);
				bool isRangedWeapon = weaponComponentData3.IsRangedWeapon;
				if (isRangedWeapon)
				{
					int thrustSpeed = weaponComponentData3.ThrustSpeed;
					bool flag11 = !agent.HasMount;
					if (flag11)
					{
						float num3 = MathF.Max(0f, 1f - (float)effectiveSkillForWeapon / 500f);
						agentDrivenProperties.WeaponMaxMovementAccuracyPenalty = MathF.Max(0f, 0.125f * num3);
						agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty = MathF.Max(0f, 0.1f * num3);
					}
					else
					{
						float num4 = MathF.Max(0f, (1f - (float)effectiveSkillForWeapon / 500f) * (1f - (float)effectiveSkill2 / 1800f));
						agentDrivenProperties.WeaponMaxMovementAccuracyPenalty = MathF.Max(0f, 0.025f * num4);
						agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty = MathF.Max(0f, 0.12f * num4);
					}
					bool flag12 = weaponComponentData3.RelevantSkill == DefaultSkills.Bow;
					if (flag12)
					{
						float num5 = ((float)thrustSpeed - 45f) / 90f;
						num5 = MBMath.ClampFloat(num5, 0f, 1f);
						agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= 6f;
						agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= 4.5f / MBMath.Lerp(0.75f, 2f, num5, 1E-05f);
					}
					else
					{
						bool flag13 = weaponComponentData3.RelevantSkill == DefaultSkills.Throwing;
						if (flag13)
						{
							float num6 = ((float)thrustSpeed - 89f) / 13f;
							num6 = MBMath.ClampFloat(num6, 0f, 1f);
							agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= 0.5f;
							agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= 1.5f * MBMath.Lerp(1.5f, 0.8f, num6, 1E-05f);
						}
						else
						{
							bool flag14 = weaponComponentData3.RelevantSkill == DefaultSkills.Crossbow;
							if (flag14)
							{
								agentDrivenProperties.WeaponMaxMovementAccuracyPenalty *= 2.5f;
								agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty *= 1.2f;
							}
						}
					}
					bool flag15 = weaponComponentData3.WeaponClass == 15;
					if (flag15)
					{
						agentDrivenProperties.WeaponBestAccuracyWaitTime = 0.3f + (95.75f - (float)thrustSpeed) * 0.005f;
						float num7 = ((float)thrustSpeed - 45f) / 90f;
						num7 = MBMath.ClampFloat(num7, 0f, 1f);
						agentDrivenProperties.WeaponUnsteadyBeginTime = 0.6f + (float)effectiveSkillForWeapon * 0.01f * MBMath.Lerp(2f, 4f, num7, 1E-05f);
						bool isAIControlled = agent.IsAIControlled;
						if (isAIControlled)
						{
							agentDrivenProperties.WeaponUnsteadyBeginTime *= 4f;
						}
						agentDrivenProperties.WeaponUnsteadyEndTime = 2f + agentDrivenProperties.WeaponUnsteadyBeginTime;
						agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.1f;
					}
					else
					{
						bool flag16 = weaponComponentData3.WeaponClass == 21 || weaponComponentData3.WeaponClass == 19 || weaponComponentData3.WeaponClass == 20;
						if (flag16)
						{
							agentDrivenProperties.WeaponBestAccuracyWaitTime = 0.2f + (89f - (float)thrustSpeed) * 0.009f;
							agentDrivenProperties.WeaponUnsteadyBeginTime = 2.5f + (float)effectiveSkillForWeapon * 0.01f;
							agentDrivenProperties.WeaponUnsteadyEndTime = 10f + agentDrivenProperties.WeaponUnsteadyBeginTime;
							agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.025f;
						}
						else
						{
							agentDrivenProperties.WeaponBestAccuracyWaitTime = 0.1f;
							agentDrivenProperties.WeaponUnsteadyBeginTime = 0f;
							agentDrivenProperties.WeaponUnsteadyEndTime = 0f;
							agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = 0.1f;
						}
					}
				}
				else
				{
					bool flag17 = Extensions.HasAllFlags<WeaponFlags>(weaponComponentData3.WeaponFlags, 64L);
					if (flag17)
					{
						agentDrivenProperties.WeaponUnsteadyBeginTime = 1f + (float)effectiveSkillForWeapon * 0.005f;
						agentDrivenProperties.WeaponUnsteadyEndTime = 3f + (float)effectiveSkillForWeapon * 0.01f;
					}
				}
			}
			agentDrivenProperties.TopSpeedReachDuration = 2.5f + MathF.Max(5f - (1f + (float)effectiveSkill * 0.01f), 1f) / 3.5f - MathF.Min((float)weight / ((float)weight + num2), 0.8f);
			float num8 = 0.7f * (1f + 3f * DefaultSkillEffects.AthleticsSpeedFactor.PrimaryBonus);
			float num9 = (num8 - 0.7f) / 300f;
			float num10 = 0.7f + num9 * (float)effectiveSkill;
			float num11 = MathF.Max(0.2f * (1f - DefaultSkillEffects.AthleticsWeightFactor.GetPrimaryValue(effectiveSkill) * 0.01f), 0f) * num2 / (float)weight;
			float num12 = MBMath.ClampFloat(num10 - num11, 0f, num8);
			agentDrivenProperties.MaxSpeedMultiplier = this.GetEnvironmentSpeedFactor(agent) * num12;
			float managedParameter = ManagedParameters.Instance.GetManagedParameter(5);
			float managedParameter2 = ManagedParameters.Instance.GetManagedParameter(6);
			float num13 = MathF.Min(num2 / (float)weight, 1f);
			agentDrivenProperties.CombatMaxSpeedMultiplier = MathF.Min(MBMath.Lerp(managedParameter2, managedParameter, num13, 1E-05f), 1f);
			agentDrivenProperties.AttributeShieldMissileCollisionBodySizeAdder = 0.3f;
			Agent mountAgent = agent.MountAgent;
			float num14 = (mountAgent != null) ? mountAgent.GetAgentDrivenPropertyValue(68) : 1f;
			agentDrivenProperties.AttributeRiding = (float)effectiveSkill2 * num14;
			agentDrivenProperties.AttributeHorseArchery = MissionGameModels.Current.StrikeMagnitudeModel.CalculateHorseArcheryFactor(character);
			agentDrivenProperties.BipedalRangedReadySpeedMultiplier = ManagedParameters.Instance.GetManagedParameter(7);
			agentDrivenProperties.BipedalRangedReloadSpeedMultiplier = ManagedParameters.Instance.GetManagedParameter(8);
			bool flag18 = characterObject != null;
			if (flag18)
			{
				bool flag19 = weaponComponentData != null;
				if (flag19)
				{
					this.SetWeaponSkillEffectsOnAgent(agent, characterObject, agentDrivenProperties, weaponComponentData);
					bool hasMount = agent.HasMount;
					if (hasMount)
					{
						this.SetMountedPenaltiesOnAgent(agent, agentDrivenProperties, weaponComponentData);
					}
				}
				this.SetPerkAndBannerEffectsOnAgent(agent, characterObject, agentDrivenProperties, weaponComponentData);
			}
			base.SetAiRelatedProperties(agent, agentDrivenProperties, weaponComponentData, weaponComponentData2);
			float num15 = 1f;
			bool flag20 = !agent.Mission.Scene.IsAtmosphereIndoor;
			if (flag20)
			{
				float rainDensity = agent.Mission.Scene.GetRainDensity();
				float fog = agent.Mission.Scene.GetFog();
				bool flag21 = rainDensity > 0f || fog > 0f;
				if (flag21)
				{
					num15 += MathF.Min(0.3f, rainDensity + fog);
				}
				bool flag22 = !MBMath.IsBetween(agent.Mission.Scene.TimeOfDay, 4f, 20.01f);
				if (flag22)
				{
					num15 += 0.1f;
				}
			}
			agentDrivenProperties.AiShooterError *= num15;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x000199C0 File Offset: 0x00017BC0
		private void UpdateHorseStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			Equipment spawnEquipment = agent.SpawnEquipment;
			EquipmentElement equipmentElement = spawnEquipment[10];
			ItemObject item = equipmentElement.Item;
			EquipmentElement equipmentElement2 = spawnEquipment[11];
			agentDrivenProperties.AiSpeciesIndex = (int)item.Id.InternalValue;
			agentDrivenProperties.AttributeRiding = 0.8f + ((equipmentElement2.Item != null) ? 0.2f : 0f);
			float num = 0f;
			for (int i = 1; i < 12; i++)
			{
				bool flag = spawnEquipment[i].Item != null;
				if (flag)
				{
					num += (float)spawnEquipment[i].GetModifiedMountBodyArmor();
				}
			}
			agentDrivenProperties.ArmorTorso = num;
			int modifiedMountManeuver = equipmentElement.GetModifiedMountManeuver(ref equipmentElement2);
			int num2 = equipmentElement.GetModifiedMountSpeed(ref equipmentElement2) + 1;
			int num3 = 0;
			float environmentSpeedFactor = this.GetEnvironmentSpeedFactor(agent);
			bool flag2 = Campaign.Current.Models.MapWeatherModel.GetWeatherEffectOnTerrainForPosition(MobileParty.MainParty.Position2D) == 1;
			Agent riderAgent = agent.RiderAgent;
			bool flag3 = riderAgent != null;
			if (flag3)
			{
				CharacterObject characterObject = riderAgent.Character as CharacterObject;
				Formation formation = riderAgent.Formation;
				Agent agent2 = (formation != null) ? formation.Captain : null;
				bool flag4 = agent2 == riderAgent;
				if (flag4)
				{
					agent2 = null;
				}
				CharacterObject characterObject2 = ((agent2 != null) ? agent2.Character : null) as CharacterObject;
				BannerComponent activeBanner = MissionGameModels.Current.BattleBannerBearersModel.GetActiveBanner(formation);
				ExplainedNumber explainedNumber;
				explainedNumber..ctor((float)modifiedMountManeuver, false, null);
				ExplainedNumber explainedNumber2;
				explainedNumber2..ctor((float)num2, false, null);
				num3 = this.GetEffectiveSkill(agent.RiderAgent, DefaultSkills.Riding);
				SkillHelper.AddSkillBonusForCharacter(DefaultSkills.Riding, DefaultSkillEffects.HorseManeuver, agent.RiderAgent.Character as CharacterObject, ref explainedNumber, num3, true, 0);
				SkillHelper.AddSkillBonusForCharacter(DefaultSkills.Riding, DefaultSkillEffects.HorseSpeed, agent.RiderAgent.Character as CharacterObject, ref explainedNumber2, num3, true, 0);
				bool flag5 = activeBanner != null;
				if (flag5)
				{
					BannerHelper.AddBannerBonusForBanner(DefaultBannerEffects.IncreasedMountMovementSpeed, activeBanner, ref explainedNumber2);
				}
				PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Riding.NimbleSteed, characterObject, true, ref explainedNumber);
				PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Riding.SweepingWind, characterObject, true, ref explainedNumber2);
				ExplainedNumber explainedNumber3;
				explainedNumber3..ctor(agentDrivenProperties.ArmorTorso, false, null);
				PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Riding.ToughSteed, characterObject2, ref explainedNumber3);
				PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Riding.ToughSteed, characterObject, true, ref explainedNumber3);
				bool flag6 = characterObject != null && characterObject.GetPerkValue(DefaultPerks.Riding.TheWayOfTheSaddle);
				if (flag6)
				{
					float num4 = (float)MathF.Max(num3 - Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus, 0) * DefaultPerks.Riding.TheWayOfTheSaddle.PrimaryBonus;
					explainedNumber.Add(num4, null, null);
				}
				bool flag7 = equipmentElement2.Item == null;
				if (flag7)
				{
					explainedNumber.AddFactor(-0.1f, null);
					explainedNumber2.AddFactor(-0.1f, null);
				}
				bool flag8 = flag2;
				if (flag8)
				{
					explainedNumber2.AddFactor(-0.25f, null);
				}
				agentDrivenProperties.ArmorTorso = explainedNumber3.ResultNumber;
				agentDrivenProperties.MountManeuver = explainedNumber.ResultNumber;
				agentDrivenProperties.MountSpeed = environmentSpeedFactor * 0.22f * (1f + explainedNumber2.ResultNumber);
			}
			else
			{
				agentDrivenProperties.MountManeuver = (float)modifiedMountManeuver;
				agentDrivenProperties.MountSpeed = environmentSpeedFactor * 0.22f * (float)(1 + num2);
			}
			float num5 = equipmentElement.Weight / 2f + (equipmentElement2.IsEmpty ? 0f : equipmentElement2.Weight);
			agentDrivenProperties.MountDashAccelerationMultiplier = ((num5 > 200f) ? ((num5 < 300f) ? (1f - (num5 - 200f) / 111f) : 0.1f) : 1f);
			bool flag9 = flag2;
			if (flag9)
			{
				agentDrivenProperties.MountDashAccelerationMultiplier *= 0.75f;
			}
			agentDrivenProperties.TopSpeedReachDuration = Game.Current.BasicModels.RidingModel.CalculateAcceleration(ref equipmentElement, ref equipmentElement2, num3);
			agentDrivenProperties.MountChargeDamage = (float)equipmentElement.GetModifiedMountCharge(ref equipmentElement2) * 0.004f;
			agentDrivenProperties.MountDifficulty = (float)equipmentElement.Item.Difficulty;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00019DE4 File Offset: 0x00017FE4
		private void SetPerkAndBannerEffectsOnAgent(Agent agent, CharacterObject agentCharacter, AgentDrivenProperties agentDrivenProperties, WeaponComponentData equippedWeaponComponent)
		{
			Formation formation = agent.Formation;
			bool flag = formation == null;
			object obj;
			if (flag)
			{
				obj = null;
			}
			else
			{
				Agent captain = formation.Captain;
				obj = ((captain != null) ? captain.Character : null);
			}
			CharacterObject characterObject = obj as CharacterObject;
			Formation formation2 = agent.Formation;
			bool flag2 = ((formation2 != null) ? formation2.Captain : null) == agent;
			if (flag2)
			{
				characterObject = null;
			}
			ItemObject itemObject = null;
			EquipmentIndex wieldedItemIndex = agent.GetWieldedItemIndex(1);
			bool flag3 = wieldedItemIndex != -1;
			if (flag3)
			{
				itemObject = agent.Equipment[wieldedItemIndex].Item;
			}
			BannerComponent activeBanner = MissionGameModels.Current.BattleBannerBearersModel.GetActiveBanner(agent.Formation);
			bool flag4 = equippedWeaponComponent != null && equippedWeaponComponent.IsRangedWeapon;
			bool flag5 = equippedWeaponComponent != null && equippedWeaponComponent.IsMeleeWeapon;
			bool flag6 = itemObject != null && itemObject.PrimaryWeapon.IsShield;
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(agentDrivenProperties.CombatMaxSpeedMultiplier, false, null);
			ExplainedNumber explainedNumber2;
			explainedNumber2..ctor(agentDrivenProperties.MaxSpeedMultiplier, false, null);
			PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.FleetOfFoot, agentCharacter, true, ref explainedNumber);
			ExplainedNumber explainedNumber3;
			explainedNumber3..ctor(agentDrivenProperties.KickStunDurationMultiplier, false, null);
			PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Roguery.DirtyFighting, agentCharacter, true, ref explainedNumber3);
			agentDrivenProperties.KickStunDurationMultiplier = explainedNumber3.ResultNumber;
			bool flag7 = equippedWeaponComponent != null;
			if (flag7)
			{
				ExplainedNumber explainedNumber4;
				explainedNumber4..ctor(agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier, false, null);
				bool flag8 = flag5;
				if (flag8)
				{
					ExplainedNumber explainedNumber5;
					explainedNumber5..ctor(agentDrivenProperties.SwingSpeedMultiplier, false, null);
					ExplainedNumber explainedNumber6;
					explainedNumber6..ctor(agentDrivenProperties.HandlingMultiplier, false, null);
					bool flag9 = !agent.HasMount;
					if (flag9)
					{
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Athletics.Fury, agentCharacter, true, ref explainedNumber6);
						bool flag10 = characterObject != null;
						if (flag10)
						{
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Athletics.Fury, characterObject, ref explainedNumber6);
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.TwoHanded.OnTheEdge, characterObject, ref explainedNumber5);
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.TwoHanded.BladeMaster, characterObject, ref explainedNumber5);
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Polearm.SwiftSwing, characterObject, ref explainedNumber5);
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.TwoHanded.BladeMaster, characterObject, ref explainedNumber4);
						}
					}
					bool flag11 = equippedWeaponComponent.RelevantSkill == DefaultSkills.OneHanded;
					if (flag11)
					{
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.SwiftStrike, agentCharacter, true, ref explainedNumber5);
						PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.OneHanded.WayOfTheSword, agentCharacter, DefaultSkills.OneHanded, true, ref explainedNumber5, Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus);
						PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.OneHanded.WayOfTheSword, agentCharacter, DefaultSkills.OneHanded, true, ref explainedNumber4, Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus);
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.WrappedHandles, agentCharacter, true, ref explainedNumber6);
					}
					else
					{
						bool flag12 = equippedWeaponComponent.RelevantSkill == DefaultSkills.TwoHanded;
						if (flag12)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.TwoHanded.OnTheEdge, agentCharacter, true, ref explainedNumber5);
							PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.TwoHanded.WayOfTheGreatAxe, agentCharacter, DefaultSkills.TwoHanded, true, ref explainedNumber5, Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus);
							PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.TwoHanded.WayOfTheGreatAxe, agentCharacter, DefaultSkills.TwoHanded, true, ref explainedNumber4, Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus);
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.TwoHanded.StrongGrip, agentCharacter, true, ref explainedNumber6);
						}
						else
						{
							bool flag13 = equippedWeaponComponent.RelevantSkill == DefaultSkills.Polearm;
							if (flag13)
							{
								PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Polearm.Footwork, agentCharacter, true, ref explainedNumber);
								PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Polearm.SwiftSwing, agentCharacter, true, ref explainedNumber5);
								PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.Polearm.WayOfTheSpear, agentCharacter, DefaultSkills.Polearm, true, ref explainedNumber5, Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus);
								PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.Polearm.WayOfTheSpear, agentCharacter, DefaultSkills.Polearm, true, ref explainedNumber4, Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus);
								bool flag14 = equippedWeaponComponent.SwingDamageType != -1;
								if (flag14)
								{
									PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Polearm.CounterWeight, agentCharacter, true, ref explainedNumber6);
								}
							}
						}
					}
					agentDrivenProperties.SwingSpeedMultiplier = explainedNumber5.ResultNumber;
					agentDrivenProperties.HandlingMultiplier = explainedNumber6.ResultNumber;
				}
				bool flag15 = flag4;
				if (flag15)
				{
					ExplainedNumber explainedNumber7;
					explainedNumber7..ctor(agentDrivenProperties.WeaponInaccuracy, false, null);
					ExplainedNumber explainedNumber8;
					explainedNumber8..ctor(agentDrivenProperties.WeaponMaxMovementAccuracyPenalty, false, null);
					ExplainedNumber explainedNumber9;
					explainedNumber9..ctor(agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty, false, null);
					ExplainedNumber explainedNumber10;
					explainedNumber10..ctor(agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians, false, null);
					ExplainedNumber explainedNumber11;
					explainedNumber11..ctor(agentDrivenProperties.WeaponUnsteadyBeginTime, false, null);
					ExplainedNumber explainedNumber12;
					explainedNumber12..ctor(agentDrivenProperties.WeaponUnsteadyEndTime, false, null);
					ExplainedNumber explainedNumber13;
					explainedNumber13..ctor(agentDrivenProperties.ReloadMovementPenaltyFactor, false, null);
					ExplainedNumber explainedNumber14;
					explainedNumber14..ctor(agentDrivenProperties.ReloadSpeed, false, null);
					ExplainedNumber explainedNumber15;
					explainedNumber15..ctor(agentDrivenProperties.MissileSpeedMultiplier, false, null);
					PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.NockingPoint, agentCharacter, true, ref explainedNumber13);
					bool flag16 = characterObject != null;
					if (flag16)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Crossbow.LooseAndMove, characterObject, ref explainedNumber2);
					}
					bool flag17 = activeBanner != null;
					if (flag17)
					{
						BannerHelper.AddBannerBonusForBanner(DefaultBannerEffects.DecreasedRangedAccuracyPenalty, activeBanner, ref explainedNumber7);
					}
					bool hasMount = agent.HasMount;
					if (hasMount)
					{
						bool perkValue = agentCharacter.GetPerkValue(DefaultPerks.Riding.Sagittarius);
						if (perkValue)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Riding.Sagittarius, agentCharacter, true, ref explainedNumber8);
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Riding.Sagittarius, agentCharacter, true, ref explainedNumber9);
						}
						bool flag18 = characterObject != null && characterObject.GetPerkValue(DefaultPerks.Riding.Sagittarius);
						if (flag18)
						{
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Riding.Sagittarius, characterObject, ref explainedNumber8);
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Riding.Sagittarius, characterObject, ref explainedNumber9);
						}
						bool flag19 = equippedWeaponComponent.RelevantSkill == DefaultSkills.Bow && agentCharacter.GetPerkValue(DefaultPerks.Bow.MountedArchery);
						if (flag19)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.MountedArchery, agentCharacter, true, ref explainedNumber8);
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.MountedArchery, agentCharacter, true, ref explainedNumber9);
						}
						bool flag20 = equippedWeaponComponent.RelevantSkill == DefaultSkills.Throwing && agentCharacter.GetPerkValue(DefaultPerks.Throwing.MountedSkirmisher);
						if (flag20)
						{
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.MountedSkirmisher, agentCharacter, true, ref explainedNumber8);
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.MountedSkirmisher, agentCharacter, true, ref explainedNumber9);
						}
					}
					bool flag21 = false;
					bool flag22 = equippedWeaponComponent.RelevantSkill == DefaultSkills.Bow;
					if (flag22)
					{
						flag21 = true;
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.BowControl, agentCharacter, true, ref explainedNumber8);
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.RapidFire, agentCharacter, true, ref explainedNumber14);
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.QuickAdjustments, agentCharacter, true, ref explainedNumber10);
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.Discipline, agentCharacter, true, ref explainedNumber11);
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.Discipline, agentCharacter, true, ref explainedNumber12);
						PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Bow.QuickDraw, agentCharacter, true, ref explainedNumber4);
						bool flag23 = characterObject != null;
						if (flag23)
						{
							PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Bow.RapidFire, characterObject, ref explainedNumber14);
							bool flag24 = !agent.HasMount;
							if (flag24)
							{
								PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Bow.NockingPoint, characterObject, ref explainedNumber2);
							}
						}
						PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.Bow.Deadshot, agentCharacter, DefaultSkills.Bow, true, ref explainedNumber14, Campaign.Current.Models.CharacterDevelopmentModel.MinSkillRequiredForEpicPerkBonus);
					}
					else
					{
						bool flag25 = equippedWeaponComponent.RelevantSkill == DefaultSkills.Crossbow;
						if (flag25)
						{
							flag21 = true;
							bool hasMount2 = agent.HasMount;
							if (hasMount2)
							{
								PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Crossbow.Steady, agentCharacter, true, ref explainedNumber8);
								PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Crossbow.Steady, agentCharacter, true, ref explainedNumber10);
							}
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Crossbow.WindWinder, agentCharacter, true, ref explainedNumber14);
							bool flag26 = characterObject != null;
							if (flag26)
							{
								PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Crossbow.WindWinder, characterObject, ref explainedNumber14);
							}
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Crossbow.DonkeysSwiftness, agentCharacter, true, ref explainedNumber8);
							PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Crossbow.Marksmen, agentCharacter, true, ref explainedNumber4);
							PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.Crossbow.MightyPull, agentCharacter, DefaultSkills.Crossbow, true, ref explainedNumber14, Campaign.Current.Models.CharacterDevelopmentModel.MinSkillRequiredForEpicPerkBonus);
						}
						else
						{
							bool flag27 = equippedWeaponComponent.RelevantSkill == DefaultSkills.Throwing;
							if (flag27)
							{
								PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.QuickDraw, agentCharacter, true, ref explainedNumber14);
								PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Throwing.PerfectTechnique, agentCharacter, true, ref explainedNumber15);
								bool flag28 = characterObject != null;
								if (flag28)
								{
									PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Throwing.QuickDraw, characterObject, ref explainedNumber14);
									PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Throwing.PerfectTechnique, characterObject, ref explainedNumber15);
								}
								PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.Throwing.UnstoppableForce, agentCharacter, DefaultSkills.Throwing, true, ref explainedNumber15, Campaign.Current.Models.CharacterDevelopmentModel.MinSkillRequiredForEpicPerkBonus);
							}
						}
					}
					bool flag29 = flag21 && Campaign.Current.Models.MapWeatherModel.GetWeatherEffectOnTerrainForPosition(MobileParty.MainParty.Position2D) == 1;
					if (flag29)
					{
						explainedNumber15.AddFactor(-0.2f, null);
					}
					agentDrivenProperties.ReloadMovementPenaltyFactor = explainedNumber13.ResultNumber;
					agentDrivenProperties.ReloadSpeed = explainedNumber14.ResultNumber;
					agentDrivenProperties.MissileSpeedMultiplier = explainedNumber15.ResultNumber;
					agentDrivenProperties.WeaponInaccuracy = explainedNumber7.ResultNumber;
					agentDrivenProperties.WeaponMaxMovementAccuracyPenalty = explainedNumber8.ResultNumber;
					agentDrivenProperties.WeaponMaxUnsteadyAccuracyPenalty = explainedNumber9.ResultNumber;
					agentDrivenProperties.WeaponUnsteadyBeginTime = explainedNumber11.ResultNumber;
					agentDrivenProperties.WeaponUnsteadyEndTime = explainedNumber12.ResultNumber;
					agentDrivenProperties.WeaponRotationalAccuracyPenaltyInRadians = explainedNumber10.ResultNumber;
				}
				agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier = explainedNumber4.ResultNumber;
			}
			bool flag30 = flag6;
			if (flag30)
			{
				ExplainedNumber explainedNumber16;
				explainedNumber16..ctor(agentDrivenProperties.AttributeShieldMissileCollisionBodySizeAdder, false, null);
				bool flag31 = characterObject != null;
				if (flag31)
				{
					Formation formation3 = agent.Formation;
					bool flag32 = formation3 != null && formation3.ArrangementOrder.OrderEnum == 5;
					if (flag32)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.OneHanded.ShieldWall, characterObject, ref explainedNumber16);
					}
					PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.OneHanded.ArrowCatcher, characterObject, ref explainedNumber16);
				}
				PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.ArrowCatcher, agentCharacter, true, ref explainedNumber16);
				agentDrivenProperties.AttributeShieldMissileCollisionBodySizeAdder = explainedNumber16.ResultNumber;
				ExplainedNumber explainedNumber17;
				explainedNumber17..ctor(agentDrivenProperties.ShieldBashStunDurationMultiplier, false, null);
				PerkHelper.AddPerkBonusForCharacter(DefaultPerks.OneHanded.Basher, agentCharacter, true, ref explainedNumber17);
				agentDrivenProperties.ShieldBashStunDurationMultiplier = explainedNumber17.ResultNumber;
			}
			else
			{
				PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Athletics.MorningExercise, agentCharacter, true, ref explainedNumber2);
				PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Medicine.SelfMedication, agentCharacter, false, ref explainedNumber2);
				bool flag33 = !flag6 && !flag4;
				if (flag33)
				{
					PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Athletics.Sprint, agentCharacter, true, ref explainedNumber2);
				}
				bool flag34 = equippedWeaponComponent == null && itemObject == null;
				if (flag34)
				{
					PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Roguery.FleetFooted, agentCharacter, true, ref explainedNumber2);
				}
				bool flag35 = characterObject != null;
				if (flag35)
				{
					PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Athletics.MorningExercise, characterObject, ref explainedNumber2);
					PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.OneHanded.ShieldBearer, characterObject, ref explainedNumber2);
					PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.OneHanded.FleetOfFoot, characterObject, ref explainedNumber2);
					PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.TwoHanded.RecklessCharge, characterObject, ref explainedNumber2);
					PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Polearm.Footwork, characterObject, ref explainedNumber2);
					bool flag36 = agentCharacter.Tier >= 3;
					if (flag36)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Athletics.FormFittingArmor, characterObject, ref explainedNumber2);
					}
					bool isInfantry = agentCharacter.IsInfantry;
					if (isInfantry)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Athletics.Sprint, characterObject, ref explainedNumber2);
					}
				}
			}
			bool isHero = agent.IsHero;
			if (isHero)
			{
				ItemObject item = (Mission.Current.DoesMissionRequireCivilianEquipment ? agentCharacter.FirstCivilianEquipment : agentCharacter.FirstBattleEquipment)[6].Item;
				bool flag37 = item != null && item.IsCivilian && agentCharacter.GetPerkValue(DefaultPerks.Roguery.SmugglerConnections);
				if (flag37)
				{
					agentDrivenProperties.ArmorTorso += DefaultPerks.Roguery.SmugglerConnections.PrimaryBonus;
				}
			}
			float num = 0f;
			float num2 = 0f;
			bool flag38 = false;
			bool flag39 = characterObject != null;
			if (flag39)
			{
				bool flag40 = agent.HasMount && characterObject.GetPerkValue(DefaultPerks.Riding.DauntlessSteed);
				if (flag40)
				{
					num += DefaultPerks.Riding.DauntlessSteed.SecondaryBonus;
					flag38 = true;
				}
				else
				{
					bool flag41 = !agent.HasMount && characterObject.GetPerkValue(DefaultPerks.Athletics.IgnorePain);
					if (flag41)
					{
						num += DefaultPerks.Athletics.IgnorePain.SecondaryBonus;
						flag38 = true;
					}
				}
				bool perkValue2 = characterObject.GetPerkValue(DefaultPerks.Engineering.Metallurgy);
				if (perkValue2)
				{
					num += DefaultPerks.Engineering.Metallurgy.SecondaryBonus;
					flag38 = true;
				}
			}
			bool flag42 = !agent.HasMount && agentCharacter.GetPerkValue(DefaultPerks.Athletics.IgnorePain);
			if (flag42)
			{
				num2 += DefaultPerks.Athletics.IgnorePain.PrimaryBonus;
				flag38 = true;
			}
			bool flag43 = flag38;
			if (flag43)
			{
				float num3 = 1f + num2;
				agentDrivenProperties.ArmorHead = MathF.Max(0f, (agentDrivenProperties.ArmorHead + num) * num3);
				agentDrivenProperties.ArmorTorso = MathF.Max(0f, (agentDrivenProperties.ArmorTorso + num) * num3);
				agentDrivenProperties.ArmorArms = MathF.Max(0f, (agentDrivenProperties.ArmorArms + num) * num3);
				agentDrivenProperties.ArmorLegs = MathF.Max(0f, (agentDrivenProperties.ArmorLegs + num) * num3);
			}
			bool flag44 = Mission.Current != null && Mission.Current.HasValidTerrainType;
			if (flag44)
			{
				TerrainType terrainType = Mission.Current.TerrainType;
				bool flag45 = terrainType == 2 || terrainType == 10;
				bool flag46 = flag45;
				if (flag46)
				{
					PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Tactics.ExtendedSkirmish, characterObject, ref explainedNumber2);
				}
				else
				{
					bool flag47 = terrainType == 4 || terrainType == 3 || terrainType == 5;
					if (flag47)
					{
						PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Tactics.DecisiveBattle, characterObject, ref explainedNumber2);
					}
				}
			}
			bool flag48 = agentCharacter.Tier >= 3 && agentCharacter.IsInfantry;
			if (flag48)
			{
				PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Athletics.FormFittingArmor, characterObject, ref explainedNumber2);
			}
			bool flag49 = agent.Formation != null && agent.Formation.CountOfUnits <= 15;
			if (flag49)
			{
				PerkHelper.AddPerkBonusFromCaptain(DefaultPerks.Tactics.SmallUnitTactics, characterObject, ref explainedNumber2);
			}
			bool flag50 = activeBanner != null;
			if (flag50)
			{
				BannerHelper.AddBannerBonusForBanner(DefaultBannerEffects.IncreasedTroopMovementSpeed, activeBanner, ref explainedNumber2);
			}
			agentDrivenProperties.MaxSpeedMultiplier = explainedNumber2.ResultNumber;
			agentDrivenProperties.CombatMaxSpeedMultiplier = explainedNumber.ResultNumber;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0001AB10 File Offset: 0x00018D10
		private void SetWeaponSkillEffectsOnAgent(Agent agent, CharacterObject agentCharacter, AgentDrivenProperties agentDrivenProperties, WeaponComponentData equippedWeaponComponent)
		{
			int effectiveSkill = this.GetEffectiveSkill(agent, equippedWeaponComponent.RelevantSkill);
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(agentDrivenProperties.SwingSpeedMultiplier, false, null);
			ExplainedNumber explainedNumber2;
			explainedNumber2..ctor(agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier, false, null);
			ExplainedNumber explainedNumber3;
			explainedNumber3..ctor(agentDrivenProperties.ReloadSpeed, false, null);
			bool flag = equippedWeaponComponent.RelevantSkill == DefaultSkills.OneHanded;
			if (flag)
			{
				SkillHelper.AddSkillBonusForCharacter(DefaultSkills.OneHanded, DefaultSkillEffects.OneHandedSpeed, agentCharacter, ref explainedNumber, effectiveSkill, true, 0);
				SkillHelper.AddSkillBonusForCharacter(DefaultSkills.OneHanded, DefaultSkillEffects.OneHandedSpeed, agentCharacter, ref explainedNumber2, effectiveSkill, true, 0);
			}
			else
			{
				bool flag2 = equippedWeaponComponent.RelevantSkill == DefaultSkills.TwoHanded;
				if (flag2)
				{
					SkillHelper.AddSkillBonusForCharacter(DefaultSkills.TwoHanded, DefaultSkillEffects.TwoHandedSpeed, agentCharacter, ref explainedNumber, effectiveSkill, true, 0);
					SkillHelper.AddSkillBonusForCharacter(DefaultSkills.TwoHanded, DefaultSkillEffects.TwoHandedSpeed, agentCharacter, ref explainedNumber2, effectiveSkill, true, 0);
				}
				else
				{
					bool flag3 = equippedWeaponComponent.RelevantSkill == DefaultSkills.Polearm;
					if (flag3)
					{
						SkillHelper.AddSkillBonusForCharacter(DefaultSkills.Polearm, DefaultSkillEffects.PolearmSpeed, agentCharacter, ref explainedNumber, effectiveSkill, true, 0);
						SkillHelper.AddSkillBonusForCharacter(DefaultSkills.Polearm, DefaultSkillEffects.PolearmSpeed, agentCharacter, ref explainedNumber2, effectiveSkill, true, 0);
					}
					else
					{
						bool flag4 = equippedWeaponComponent.RelevantSkill == DefaultSkills.Crossbow;
						if (flag4)
						{
							SkillHelper.AddSkillBonusForCharacter(DefaultSkills.Crossbow, DefaultSkillEffects.CrossbowReloadSpeed, agentCharacter, ref explainedNumber3, effectiveSkill, true, 0);
						}
						else
						{
							bool flag5 = equippedWeaponComponent.RelevantSkill == DefaultSkills.Throwing;
							if (flag5)
							{
								SkillHelper.AddSkillBonusForCharacter(DefaultSkills.Throwing, DefaultSkillEffects.ThrowingSpeed, agentCharacter, ref explainedNumber2, effectiveSkill, true, 0);
							}
						}
					}
				}
			}
			agentDrivenProperties.SwingSpeedMultiplier = Math.Max(0f, explainedNumber.ResultNumber);
			agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier = Math.Max(0f, explainedNumber2.ResultNumber);
			agentDrivenProperties.ReloadSpeed = Math.Max(0f, explainedNumber3.ResultNumber);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0001ACD0 File Offset: 0x00018ED0
		private void SetMountedPenaltiesOnAgent(Agent agent, AgentDrivenProperties agentDrivenProperties, WeaponComponentData equippedWeaponComponent)
		{
			int effectiveSkill = this.GetEffectiveSkill(agent, DefaultSkills.Riding);
			float num = 0.01f * MathF.Max(0f, DefaultSkillEffects.MountedWeaponSpeedPenalty.GetPrimaryValue(effectiveSkill));
			bool flag = num > 0f;
			if (flag)
			{
				ExplainedNumber explainedNumber;
				explainedNumber..ctor(agentDrivenProperties.WeaponBestAccuracyWaitTime, false, null);
				ExplainedNumber explainedNumber2;
				explainedNumber2..ctor(agentDrivenProperties.SwingSpeedMultiplier, false, null);
				ExplainedNumber explainedNumber3;
				explainedNumber3..ctor(agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier, false, null);
				ExplainedNumber explainedNumber4;
				explainedNumber4..ctor(agentDrivenProperties.ReloadSpeed, false, null);
				explainedNumber2.AddFactor(-num, null);
				explainedNumber3.AddFactor(-num, null);
				explainedNumber4.AddFactor(-num, null);
				explainedNumber.AddFactor(num, null);
				agentDrivenProperties.SwingSpeedMultiplier = Math.Max(0f, explainedNumber2.ResultNumber);
				agentDrivenProperties.ThrustOrRangedReadySpeedMultiplier = Math.Max(0f, explainedNumber3.ResultNumber);
				agentDrivenProperties.ReloadSpeed = Math.Max(0f, explainedNumber4.ResultNumber);
				agentDrivenProperties.WeaponBestAccuracyWaitTime = Math.Max(0f, explainedNumber.ResultNumber);
			}
			float num2 = 5f - (float)effectiveSkill * 0.05f;
			bool flag2 = num2 > 0f;
			if (flag2)
			{
				ExplainedNumber explainedNumber5;
				explainedNumber5..ctor(agentDrivenProperties.WeaponInaccuracy, false, null);
				explainedNumber5.AddFactor(num2, null);
				agentDrivenProperties.WeaponInaccuracy = Math.Max(0f, explainedNumber5.ResultNumber);
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0001AE30 File Offset: 0x00019030
		public static float CalculateMaximumSpeedMultiplier(int athletics, float baseWeight, float totalEncumbrance)
		{
			return MathF.Min((200f + (float)athletics) / 300f * (baseWeight * 2f / (baseWeight * 2f + totalEncumbrance)), 1f);
		}
	}
}
