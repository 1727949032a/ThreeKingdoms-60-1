using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.BodyGuard.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.EliteParty.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem
{
	// Token: 0x020000B5 RID: 181
	public class SpecialityHelper
	{
		// Token: 0x060003EF RID: 1007 RVA: 0x0003D7A8 File Offset: 0x0003B9A8
		public static Speciality ConvertWrapper(SpecialityCSVWrapper wrapper)
		{
			Speciality speciality = new Speciality();
			speciality.ID = wrapper.ID;
			speciality.Name = new TextObject("{=" + speciality.ID + "}" + wrapper.Name, null);
			speciality.Class = wrapper.Class;
			speciality.Description = new TextObject("{=" + speciality.ID + "_desc}" + wrapper.Description, null);
			speciality.EffectRange = wrapper.EffectRange;
			speciality.SimulationSide = wrapper.SimulationSide;
			List<FormationClass> list = new List<FormationClass>();
			string[] array = wrapper.FormationClass.Split(new char[]
			{
				'|'
			});
			foreach (string value in array)
			{
				FormationClass item;
				bool flag = Enum.TryParse<FormationClass>(value, out item);
				if (flag)
				{
					list.Add(item);
				}
			}
			bool flag2 = list.Count == 0;
			if (flag2)
			{
				list.Add(10);
			}
			speciality.FormationClasses = list;
			List<TraitObject> list2 = new List<TraitObject>();
			bool flag3 = !string.IsNullOrEmpty(wrapper.RelatedTraits);
			if (flag3)
			{
				string[] array3 = wrapper.RelatedTraits.Split(new char[]
				{
					'|'
				});
				string[] array4 = array3;
				for (int j = 0; j < array4.Length; j++)
				{
					string traitStr = array4[j];
					TraitObject traitObject = (from t in TraitObject.All
					where t.StringId == traitStr
					select t).FirstOrDefault<TraitObject>();
					bool flag4 = traitObject != null;
					if (flag4)
					{
						list2.Add(traitObject);
					}
				}
			}
			speciality.RelatedTraits = list2;
			speciality.FirstEffectType = wrapper.FirstEffectType;
			speciality.FirstEffectBaseValue = wrapper.FirstEffectBaseValue;
			speciality.FirstEffectGrowthValue = wrapper.FirstEffectGrowthValue;
			bool flag5 = string.IsNullOrEmpty(wrapper.FirstEffectDescription);
			if (flag5)
			{
				speciality.FirstEffectDescription = new TextObject("", null);
			}
			else
			{
				speciality.FirstEffectDescription = new TextObject("{=" + speciality.ID + "_1st_effect_desc}" + wrapper.FirstEffectDescription, null);
			}
			speciality.SecondEffectType = wrapper.SecondEffectType;
			speciality.SecondEffectBaseValue = wrapper.SecondEffectBaseValue;
			speciality.SecondEffectGrowthValue = wrapper.SecondEffectGrowthValue;
			bool flag6 = string.IsNullOrEmpty(wrapper.SecondEffectDescription);
			if (flag6)
			{
				speciality.SecondEffectDescription = new TextObject("", null);
			}
			else
			{
				speciality.SecondEffectDescription = new TextObject("{=" + speciality.ID + "_2nd_effect_desc}" + wrapper.SecondEffectDescription, null);
			}
			speciality.ThirdEffectType = wrapper.ThirdEffectType;
			speciality.ThirdEffectBaseValue = wrapper.ThirdEffectBaseValue;
			speciality.ThirdEffectGrowthValue = wrapper.ThirdEffectGrowthValue;
			bool flag7 = string.IsNullOrEmpty(wrapper.ThirdEffectDescription);
			if (flag7)
			{
				speciality.ThirdEffectDescription = new TextObject("", null);
			}
			else
			{
				speciality.ThirdEffectDescription = new TextObject("{=" + speciality.ID + "_3rd_effect_desc}" + wrapper.ThirdEffectDescription, null);
			}
			speciality.EliteTroop = wrapper.EliteTroop;
			speciality.ShouldBeAutoAssigned = wrapper.ShouldBeAutoAssigned;
			return speciality;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0003DAC0 File Offset: 0x0003BCC0
		public static void AddPerkBonusForCharacter(string specialityId, Hero general, ref float bonuses, int effectIndex = 1)
		{
			bool flag = general != null;
			if (flag)
			{
				HeroSpeciality heroSpecialityReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(general, specialityId);
				bool flag2 = heroSpecialityReadOnly != null;
				if (flag2)
				{
					float num;
					OfficialPositionSpecialityEffectType officialPositionSpecialityEffectType;
					switch (effectIndex)
					{
					case 1:
						num = heroSpecialityReadOnly.FirstEffectValue;
						officialPositionSpecialityEffectType = heroSpecialityReadOnly.Speciality.FirstEffectType;
						break;
					case 2:
						num = heroSpecialityReadOnly.SecondEffectValue;
						officialPositionSpecialityEffectType = heroSpecialityReadOnly.Speciality.SecondEffectType;
						break;
					case 3:
						num = heroSpecialityReadOnly.ThirdEffectValue;
						officialPositionSpecialityEffectType = heroSpecialityReadOnly.Speciality.ThirdEffectType;
						break;
					default:
						throw new ArgumentException("Invalid effect index. It must be 1, 2, or 3.");
					}
					switch (officialPositionSpecialityEffectType)
					{
					case OfficialPositionSpecialityEffectType.Percentage:
						bonuses *= 1f + num;
						break;
					case OfficialPositionSpecialityEffectType.Add:
						bonuses += num;
						break;
					}
				}
			}
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0003DBA8 File Offset: 0x0003BDA8
		public static void AddPerkBonusForCharacter(string specialityId, CharacterObject generalCharacter, ref ExplainedNumber explainedNumber, int effectIndex = 1)
		{
			bool flag = generalCharacter != null && generalCharacter.HeroObject != null;
			if (flag)
			{
				HeroSpeciality heroSpecialityReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(generalCharacter.HeroObject, specialityId);
				bool flag2 = heroSpecialityReadOnly != null;
				if (flag2)
				{
					float num;
					OfficialPositionSpecialityEffectType officialPositionSpecialityEffectType;
					switch (effectIndex)
					{
					case 1:
						num = heroSpecialityReadOnly.FirstEffectValue;
						officialPositionSpecialityEffectType = heroSpecialityReadOnly.Speciality.FirstEffectType;
						break;
					case 2:
						num = heroSpecialityReadOnly.SecondEffectValue;
						officialPositionSpecialityEffectType = heroSpecialityReadOnly.Speciality.SecondEffectType;
						break;
					case 3:
						num = heroSpecialityReadOnly.ThirdEffectValue;
						officialPositionSpecialityEffectType = heroSpecialityReadOnly.Speciality.ThirdEffectType;
						break;
					default:
						throw new ArgumentException("Invalid effect index. It must be 1, 2, or 3.");
					}
					switch (officialPositionSpecialityEffectType)
					{
					case OfficialPositionSpecialityEffectType.Percentage:
					{
						float num2 = explainedNumber.ResultNumber * num;
						explainedNumber.Add(num2, heroSpecialityReadOnly.Speciality.Name, null);
						break;
					}
					case OfficialPositionSpecialityEffectType.Add:
						explainedNumber.Add(num, heroSpecialityReadOnly.Speciality.Name, null);
						break;
					}
				}
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0003DCC0 File Offset: 0x0003BEC0
		public static void AddPerkBonusForSubCommander(string specialityId, MobileParty party, ref float bonuses, int effectIndex = 1)
		{
			bool flag = party == null;
			if (!flag)
			{
				HeroSpeciality heroSpeciality = null;
				Hero hero = null;
				bool flag2 = party.EffectiveScout != party.LeaderHero;
				if (flag2)
				{
					HeroSpeciality heroSpecialityReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(party.EffectiveScout, specialityId);
					bool flag3 = heroSpecialityReadOnly != null && (heroSpeciality == null || heroSpecialityReadOnly.Level > heroSpeciality.Level);
					if (flag3)
					{
						heroSpeciality = heroSpecialityReadOnly;
						hero = party.EffectiveScout;
					}
				}
				bool flag4 = party.EffectiveQuartermaster != party.LeaderHero;
				if (flag4)
				{
					HeroSpeciality heroSpecialityReadOnly2 = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(party.EffectiveQuartermaster, specialityId);
					bool flag5 = heroSpecialityReadOnly2 != null && (heroSpeciality == null || heroSpecialityReadOnly2.Level > heroSpeciality.Level);
					if (flag5)
					{
						heroSpeciality = heroSpecialityReadOnly2;
						hero = party.EffectiveQuartermaster;
					}
				}
				bool flag6 = party.EffectiveEngineer != party.LeaderHero;
				if (flag6)
				{
					HeroSpeciality heroSpecialityReadOnly3 = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(party.EffectiveEngineer, specialityId);
					bool flag7 = heroSpecialityReadOnly3 != null && (heroSpeciality == null || heroSpecialityReadOnly3.Level > heroSpeciality.Level);
					if (flag7)
					{
						heroSpeciality = heroSpecialityReadOnly3;
						hero = party.EffectiveEngineer;
					}
				}
				bool flag8 = party.EffectiveSurgeon != party.LeaderHero;
				if (flag8)
				{
					HeroSpeciality heroSpecialityReadOnly4 = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(party.EffectiveSurgeon, specialityId);
					bool flag9 = heroSpecialityReadOnly4 != null && (heroSpeciality == null || heroSpecialityReadOnly4.Level > heroSpeciality.Level);
					if (flag9)
					{
						heroSpeciality = heroSpecialityReadOnly4;
						hero = party.EffectiveSurgeon;
					}
				}
				bool flag10 = Campaign.Current.BodyguardComponent().GetCaptainOfBodyguard(party) != null;
				if (flag10)
				{
					Hero captainOfBodyguard = Campaign.Current.BodyguardComponent().GetCaptainOfBodyguard(party);
					HeroSpeciality heroSpecialityReadOnly5 = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(captainOfBodyguard, specialityId);
					bool flag11 = heroSpecialityReadOnly5 != null && (heroSpeciality == null || heroSpecialityReadOnly5.Level > heroSpeciality.Level);
					if (flag11)
					{
						hero = captainOfBodyguard;
					}
				}
				bool flag12 = hero != null;
				if (flag12)
				{
					SpecialityHelper.AddPerkBonusForCharacter(specialityId, hero, ref bonuses, effectIndex);
				}
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0003DEDC File Offset: 0x0003C0DC
		public static void AddPerkBonusForSubCommander(string specialityId, MobileParty party, ref ExplainedNumber explainedNumber, int effectIndex = 1)
		{
			bool flag = party == null;
			if (!flag)
			{
				HeroSpeciality heroSpeciality = null;
				Hero hero = null;
				bool flag2 = party.EffectiveScout != party.LeaderHero;
				if (flag2)
				{
					HeroSpeciality heroSpecialityReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(party.EffectiveScout, specialityId);
					bool flag3 = heroSpecialityReadOnly != null && (heroSpeciality == null || heroSpecialityReadOnly.Level > heroSpeciality.Level);
					if (flag3)
					{
						heroSpeciality = heroSpecialityReadOnly;
						hero = party.EffectiveScout;
					}
				}
				bool flag4 = party.EffectiveQuartermaster != party.LeaderHero;
				if (flag4)
				{
					HeroSpeciality heroSpecialityReadOnly2 = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(party.EffectiveQuartermaster, specialityId);
					bool flag5 = heroSpecialityReadOnly2 != null && (heroSpeciality == null || heroSpecialityReadOnly2.Level > heroSpeciality.Level);
					if (flag5)
					{
						heroSpeciality = heroSpecialityReadOnly2;
						hero = party.EffectiveQuartermaster;
					}
				}
				bool flag6 = party.EffectiveEngineer != party.LeaderHero;
				if (flag6)
				{
					HeroSpeciality heroSpecialityReadOnly3 = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(party.EffectiveEngineer, specialityId);
					bool flag7 = heroSpecialityReadOnly3 != null && (heroSpeciality == null || heroSpecialityReadOnly3.Level > heroSpeciality.Level);
					if (flag7)
					{
						heroSpeciality = heroSpecialityReadOnly3;
						hero = party.EffectiveEngineer;
					}
				}
				bool flag8 = party.EffectiveSurgeon != party.LeaderHero;
				if (flag8)
				{
					HeroSpeciality heroSpecialityReadOnly4 = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(party.EffectiveSurgeon, specialityId);
					bool flag9 = heroSpecialityReadOnly4 != null && (heroSpeciality == null || heroSpecialityReadOnly4.Level > heroSpeciality.Level);
					if (flag9)
					{
						heroSpeciality = heroSpecialityReadOnly4;
						hero = party.EffectiveSurgeon;
					}
				}
				bool flag10 = Campaign.Current.BodyguardComponent().GetCaptainOfBodyguard(party) != null;
				if (flag10)
				{
					Hero captainOfBodyguard = Campaign.Current.BodyguardComponent().GetCaptainOfBodyguard(party);
					HeroSpeciality heroSpecialityReadOnly5 = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(captainOfBodyguard, specialityId);
					bool flag11 = heroSpecialityReadOnly5 != null && (heroSpeciality == null || heroSpecialityReadOnly5.Level > heroSpeciality.Level);
					if (flag11)
					{
						hero = captainOfBodyguard;
					}
				}
				bool flag12 = hero != null;
				if (flag12)
				{
					SpecialityHelper.AddPerkBonusForCharacter(specialityId, hero.CharacterObject, ref explainedNumber, effectIndex);
				}
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0003E0FC File Offset: 0x0003C2FC
		public static void AddElitePartyPerkBonusForCharacter(HeroSpeciality heroSpeciality, PartyBase party, ref float bonuses, int effectIndex = 1)
		{
			bool flag = party.LeaderHero != null;
			if (flag)
			{
				bool flag2 = heroSpeciality.Speciality.Class != SpecialityClass.EliteParty;
				if (!flag2)
				{
					int num = Campaign.Current.ElitePartySystem().TryGetPartyEliteLevel(party, heroSpeciality);
					bool flag3 = num > 0;
					if (flag3)
					{
						float num2;
						OfficialPositionSpecialityEffectType officialPositionSpecialityEffectType;
						switch (effectIndex)
						{
						case 1:
							num2 = heroSpeciality.FirstEffectValue;
							officialPositionSpecialityEffectType = heroSpeciality.Speciality.FirstEffectType;
							break;
						case 2:
							num2 = heroSpeciality.SecondEffectValue;
							officialPositionSpecialityEffectType = heroSpeciality.Speciality.SecondEffectType;
							break;
						case 3:
							num2 = heroSpeciality.ThirdEffectValue;
							officialPositionSpecialityEffectType = heroSpeciality.Speciality.ThirdEffectType;
							break;
						default:
							throw new ArgumentException("Invalid effect index. It must be 1, 2, or 3.");
						}
						switch (num)
						{
						case 2:
							num2 *= 1.15f;
							break;
						case 3:
							num2 *= 1.3f;
							break;
						case 4:
							num2 *= 1.5f;
							break;
						}
						switch (officialPositionSpecialityEffectType)
						{
						case OfficialPositionSpecialityEffectType.Percentage:
							bonuses *= 1f + num2;
							break;
						case OfficialPositionSpecialityEffectType.Add:
							bonuses += num2;
							break;
						}
					}
				}
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0003E254 File Offset: 0x0003C454
		public static void AddElitePartyPerkBonusForCharacter(HeroSpeciality heroSpeciality, PartyBase party, ref ExplainedNumber explainedNumber, int effectIndex = 1)
		{
			bool flag = party.LeaderHero != null;
			if (flag)
			{
				bool flag2 = heroSpeciality.Speciality.Class != SpecialityClass.EliteParty;
				if (!flag2)
				{
					int num = Campaign.Current.ElitePartySystem().TryGetPartyEliteLevel(party, heroSpeciality);
					bool flag3 = num > 0;
					if (flag3)
					{
						float num2;
						OfficialPositionSpecialityEffectType officialPositionSpecialityEffectType;
						switch (effectIndex)
						{
						case 1:
							num2 = heroSpeciality.FirstEffectValue;
							officialPositionSpecialityEffectType = heroSpeciality.Speciality.FirstEffectType;
							break;
						case 2:
							num2 = heroSpeciality.SecondEffectValue;
							officialPositionSpecialityEffectType = heroSpeciality.Speciality.SecondEffectType;
							break;
						case 3:
							num2 = heroSpeciality.ThirdEffectValue;
							officialPositionSpecialityEffectType = heroSpeciality.Speciality.ThirdEffectType;
							break;
						default:
							throw new ArgumentException("Invalid effect index. It must be 1, 2, or 3.");
						}
						switch (num)
						{
						case 2:
							num2 *= 1.15f;
							break;
						case 3:
							num2 *= 1.3f;
							break;
						case 4:
							num2 *= 1.5f;
							break;
						}
						switch (officialPositionSpecialityEffectType)
						{
						case OfficialPositionSpecialityEffectType.Percentage:
						{
							float num3 = explainedNumber.ResultNumber * num2;
							explainedNumber.Add(num3, heroSpeciality.Speciality.Name, null);
							break;
						}
						case OfficialPositionSpecialityEffectType.Add:
							explainedNumber.Add(num2, heroSpeciality.Speciality.Name, null);
							break;
						}
					}
				}
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0003E3CC File Offset: 0x0003C5CC
		public static void ApplySpecialityResult(string specialityId, Hero general, ref bool specialityJudgeResult)
		{
			bool flag = general != null;
			if (flag)
			{
				HeroSpeciality heroSpecialityReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(general, specialityId);
				bool flag2 = heroSpecialityReadOnly != null;
				if (flag2)
				{
					OfficialPositionSpecialityEffectType firstEffectType = heroSpecialityReadOnly.Speciality.FirstEffectType;
					OfficialPositionSpecialityEffectType officialPositionSpecialityEffectType = firstEffectType;
					if (officialPositionSpecialityEffectType == OfficialPositionSpecialityEffectType.Boolean)
					{
						bool flag3 = heroSpecialityReadOnly.FirstEffectValue - 1f < 0.001f;
						if (flag3)
						{
							specialityJudgeResult = true;
						}
						else
						{
							bool flag4 = heroSpecialityReadOnly.FirstEffectValue - 0f < 0.001f;
							if (flag4)
							{
								specialityJudgeResult = false;
							}
						}
					}
				}
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0003E458 File Offset: 0x0003C658
		public static void AddPerkBonusBySpecialityLevel(string specialityID, int specialityLevel, ref ExplainedNumber explainedNumber, int effectIndex = 1)
		{
			Speciality speciality = TKCampaign.Current.SpecialitySystem.idToSpecialityDict[specialityID];
			float num;
			OfficialPositionSpecialityEffectType officialPositionSpecialityEffectType;
			switch (effectIndex)
			{
			case 1:
				num = speciality.FirstEffectValue(specialityLevel);
				officialPositionSpecialityEffectType = speciality.FirstEffectType;
				break;
			case 2:
				num = speciality.SecondEffectValue(specialityLevel);
				officialPositionSpecialityEffectType = speciality.SecondEffectType;
				break;
			case 3:
				num = speciality.ThirdEffectValue(specialityLevel);
				officialPositionSpecialityEffectType = speciality.ThirdEffectType;
				break;
			default:
				throw new ArgumentException("Invalid effect index. It must be 1, 2, or 3.");
			}
			switch (officialPositionSpecialityEffectType)
			{
			case OfficialPositionSpecialityEffectType.Percentage:
			{
				float num2 = explainedNumber.ResultNumber * num;
				explainedNumber.Add(num2, speciality.Name, null);
				break;
			}
			case OfficialPositionSpecialityEffectType.Add:
				explainedNumber.Add(num, speciality.Name, null);
				break;
			}
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0003E52C File Offset: 0x0003C72C
		public static bool HasSpeciality(string specialityId, Hero general)
		{
			bool flag = general != null;
			if (flag)
			{
				HeroSpeciality heroSpecialityReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialityReadOnly(general, specialityId);
				bool flag2 = heroSpecialityReadOnly != null;
				if (flag2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0003E568 File Offset: 0x0003C768
		public static PartyBase GetAgentParty(Agent agent)
		{
			bool flag = agent == null;
			PartyBase result;
			if (flag)
			{
				result = null;
			}
			else
			{
				IAgentOriginBase origin = agent.Origin;
				bool flag2 = origin == null;
				if (flag2)
				{
					result = null;
				}
				else
				{
					result = (origin.BattleCombatant as PartyBase);
				}
			}
			return result;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0003E5A8 File Offset: 0x0003C7A8
		public static PartyBase GetAgentParty(IAgentOriginBase origin)
		{
			bool flag = origin == null;
			PartyBase result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = (origin.BattleCombatant as PartyBase);
			}
			return result;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0003E5D4 File Offset: 0x0003C7D4
		public static Hero GetAgentPartyLeader(Agent agent)
		{
			PartyBase agentParty = SpecialityHelper.GetAgentParty(agent);
			bool flag = agentParty != null;
			Hero result;
			if (flag)
			{
				result = agentParty.LeaderHero;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0003E600 File Offset: 0x0003C800
		public static PartyBase GetMountAgentParty(Agent agent)
		{
			bool flag = agent == null;
			PartyBase result;
			if (flag)
			{
				result = null;
			}
			else
			{
				bool flag2 = agent.RiderAgent == null;
				if (flag2)
				{
					result = null;
				}
				else
				{
					IAgentOriginBase origin = agent.RiderAgent.Origin;
					bool flag3 = origin == null;
					if (flag3)
					{
						result = null;
					}
					else
					{
						result = (origin.BattleCombatant as PartyBase);
					}
				}
			}
			return result;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0003E658 File Offset: 0x0003C858
		public static Hero GetMountAgentPartyLeader(Agent agent)
		{
			PartyBase mountAgentParty = SpecialityHelper.GetMountAgentParty(agent);
			bool flag = mountAgentParty != null;
			Hero result;
			if (flag)
			{
				result = mountAgentParty.LeaderHero;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0003E684 File Offset: 0x0003C884
		public static Hero GetAgentPartyLeaderFromOrigin(IAgentOriginBase origin)
		{
			bool flag = origin == null;
			Hero result;
			if (flag)
			{
				result = null;
			}
			else
			{
				PartyBase partyBase = origin.BattleCombatant as PartyBase;
				bool flag2 = partyBase == null;
				if (flag2)
				{
					result = null;
				}
				else
				{
					result = partyBase.LeaderHero;
				}
			}
			return result;
		}
	}
}
