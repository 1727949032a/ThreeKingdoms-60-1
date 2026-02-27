using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Specialities
{
	// Token: 0x0200011B RID: 283
	[HarmonyPatch(typeof(MissionCombatMechanicsHelper))]
	public class MissionCombatMechanicsHelperDecideMountRearedByBlow
	{
		// Token: 0x0600068F RID: 1679 RVA: 0x0004E314 File Offset: 0x0004C514
		[HarmonyPostfix]
		[HarmonyPatch("DecideMountRearedByBlow")]
		private static void Postfix(ref bool __result, Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			bool flag = __result;
			if (flag)
			{
				Hero mountAgentPartyLeader = SpecialityHelper.GetMountAgentPartyLeader(victimAgent);
				bool flag2 = mountAgentPartyLeader != null;
				if (flag2)
				{
					float damageMultiplierOfCombatDifficulty = Mission.Current.GetDamageMultiplierOfCombatDifficulty(victimAgent, attackerAgent);
					bool flag3 = attackerWeapon != null && Extensions.HasAnyFlag<WeaponFlags>(attackerWeapon.WeaponFlags, 64L) && blow.StrikeType == 1;
					if (flag3)
					{
						AttackCollisionData attackCollisionData = collisionData;
						bool flag4 = attackCollisionData.ThrustTipHit && attackerAgent != null && !attackerAgent.HasMount && Extensions.HasAnyFlag<AgentFlag>(victimAgent.GetAgentFlags(), 4) && victimAgent.MovementVelocity.y > 5f && Vec3.DotProduct(blow.Direction, victimAgent.Frame.rotation.f) < -0.35f;
						if (flag4)
						{
							Vec3 globalPosition = blow.GlobalPosition;
							bool flag5 = Vec2.DotProduct(globalPosition.AsVec2 - victimAgent.Position.AsVec2, victimAgent.GetMovementDirection()) > 0f;
							if (flag5)
							{
								float num = ManagedParameters.Instance.GetManagedParameter(12) * damageMultiplierOfCombatDifficulty;
								TKLog.Speciality.Debug(string.Format("[特性系统] 衝鋒抗性 before：{0}", num));
								SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.HorseChargeUnstoppable, mountAgentPartyLeader, ref num, 1);
								TKLog.Speciality.Debug(string.Format("[特性系统] 衝鋒抗性 after：{0}", num));
								__result = ((float)collisionData.InflictedDamage >= num);
							}
						}
					}
				}
			}
		}
	}
}
