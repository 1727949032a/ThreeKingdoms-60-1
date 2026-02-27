using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Specialities
{
	// Token: 0x02000118 RID: 280
	[HarmonyPatch(typeof(Mission))]
	public class BattleDamageSpecialities
	{
		// Token: 0x06000689 RID: 1673 RVA: 0x0004E050 File Offset: 0x0004C250
		[HarmonyPrefix]
		[HarmonyPatch("RegisterBlow")]
		private static void Prefix(Agent attacker, Agent victim, GameEntity realHitEntity, ref Blow b, ref AttackCollisionData collisionData, in MissionWeapon attackerWeapon, ref CombatLogData combatLogData)
		{
			bool flag = collisionData.IsHorseCharge && attacker != null && attacker.IsMount && attacker.RiderAgent != null;
			if (flag)
			{
				Hero agentPartyLeader = SpecialityHelper.GetAgentPartyLeader(attacker.RiderAgent);
				bool flag2 = agentPartyLeader != null;
				if (flag2)
				{
					float num = (float)b.InflictedDamage;
					float num2 = num;
					TKLog.Speciality.Debug(string.Format("[特性系统] 冲撞傷害 before：{0}", num2));
					SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.HorseChargeDamage, agentPartyLeader, ref num2, 1);
					TKLog.Speciality.Debug(string.Format("[特性系统] 冲撞傷害 after：{0}", num2));
					b.InflictedDamage = (int)num2;
					collisionData.InflictedDamage = (int)num2;
					combatLogData.InflictedDamage = (int)num2;
					combatLogData.ModifiedDamage += (int)(num2 - num);
				}
			}
		}
	}
}
