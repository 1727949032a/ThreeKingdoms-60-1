using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Specialities
{
	// Token: 0x0200011D RID: 285
	[HarmonyPatch(typeof(MissionCombatMechanicsHelper))]
	public class MissionCombatMechanicsHelperComputeBlowDamage
	{
		// Token: 0x06000693 RID: 1683 RVA: 0x0004E4E4 File Offset: 0x0004C6E4
		[HarmonyPrefix]
		[HarmonyPatch("ComputeBlowDamage")]
		private static bool Prefix(in AttackInformation attackInformation, in AttackCollisionData attackCollisionData, WeaponComponentData attackerWeapon, DamageTypes damageType, float magnitude, int speedBonus, bool cancelDamage, out int inflictedDamage, out int absorbedByArmor)
		{
			float armorAmountFloat = attackInformation.ArmorAmountFloat;
			WeaponComponentData shieldOnBack = attackInformation.ShieldOnBack;
			AgentFlag victimAgentFlag = attackInformation.VictimAgentFlag;
			float victimAgentAbsorbedDamageRatio = attackInformation.VictimAgentAbsorbedDamageRatio;
			float damageMultiplierOfBone = attackInformation.DamageMultiplierOfBone;
			float combatDifficultyMultiplier = attackInformation.CombatDifficultyMultiplier;
			AttackCollisionData attackCollisionData2 = attackCollisionData;
			Vec3 collisionGlobalPosition = attackCollisionData2.CollisionGlobalPosition;
			attackCollisionData2 = attackCollisionData;
			bool attackBlockedWithShield = attackCollisionData2.AttackBlockedWithShield;
			attackCollisionData2 = attackCollisionData;
			bool collidedWithShieldOnBack = attackCollisionData2.CollidedWithShieldOnBack;
			attackCollisionData2 = attackCollisionData;
			bool isFallDamage = attackCollisionData2.IsFallDamage;
			BasicCharacterObject attackerAgentCharacter = attackInformation.AttackerAgentCharacter;
			BasicCharacterObject attackerCaptainCharacter = attackInformation.AttackerCaptainCharacter;
			BasicCharacterObject victimAgentCharacter = attackInformation.VictimAgentCharacter;
			BasicCharacterObject victimCaptainCharacter = attackInformation.VictimCaptainCharacter;
			float num = 0f;
			bool flag = !isFallDamage;
			if (flag)
			{
				num = MissionGameModels.Current.StrikeMagnitudeModel.CalculateAdjustedArmorForBlow(armorAmountFloat, attackerAgentCharacter, attackerCaptainCharacter, victimAgentCharacter, victimCaptainCharacter, attackerWeapon);
				bool flag2 = num > 0f && attackerAgentCharacter != null && attackerAgentCharacter.IsInfantry;
				if (flag2)
				{
					IAgentOriginBase attackerAgentOrigin = attackInformation.AttackerAgentOrigin;
					PartyBase agentParty = SpecialityHelper.GetAgentParty(attackerAgentOrigin);
					Hero agentPartyLeaderFromOrigin = SpecialityHelper.GetAgentPartyLeaderFromOrigin(attackerAgentOrigin);
					bool flag3 = agentPartyLeaderFromOrigin != null;
					if (flag3)
					{
						SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.InfantryIgnoreArmor, agentPartyLeaderFromOrigin, ref num, 1);
						HeroSpeciality heroSpeciality = TKCampaign.Current.SpecialitySystem.GetHeroSpeciality(agentPartyLeaderFromOrigin, SpecialityCollection.FeiXiongJun);
						bool flag4 = heroSpeciality != null && agentParty != null;
						if (flag4)
						{
							SpecialityHelper.AddElitePartyPerkBonusForCharacter(heroSpeciality, agentParty, ref num, 2);
						}
					}
				}
			}
			bool flag5 = collidedWithShieldOnBack && shieldOnBack != null;
			if (flag5)
			{
				num += 10f;
			}
			float num2 = victimAgentAbsorbedDamageRatio;
			float num3 = MissionGameModels.Current.StrikeMagnitudeModel.ComputeRawDamage(damageType, magnitude, num, num2);
			float num4 = 1f;
			bool flag6 = !attackBlockedWithShield && !isFallDamage;
			if (flag6)
			{
				num4 *= damageMultiplierOfBone;
				num4 *= combatDifficultyMultiplier;
			}
			num3 *= num4;
			inflictedDamage = MBMath.ClampInt(MathF.Ceiling(num3), 0, 2000);
			int num5 = MBMath.ClampInt(MathF.Ceiling(MissionGameModels.Current.StrikeMagnitudeModel.ComputeRawDamage(damageType, magnitude, 0f, num2) * num4), 0, 2000);
			absorbedByArmor = num5 - inflictedDamage;
			return false;
		}
	}
}
