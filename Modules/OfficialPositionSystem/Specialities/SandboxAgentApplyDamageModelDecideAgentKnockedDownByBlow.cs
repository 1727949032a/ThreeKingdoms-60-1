using System;
using HarmonyLib;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Specialities
{
	// Token: 0x02000119 RID: 281
	[HarmonyPatch(typeof(SandboxAgentApplyDamageModel))]
	public class SandboxAgentApplyDamageModelDecideAgentKnockedDownByBlow
	{
		// Token: 0x0600068B RID: 1675 RVA: 0x0004E12C File Offset: 0x0004C32C
		[HarmonyPostfix]
		[HarmonyPatch("DecideAgentKnockedDownByBlow")]
		private static void Postfix(ref bool __result, Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			bool flag = (blow.BlowFlag & 256) <= 0;
			if (flag)
			{
				int num = (int)victimAgent.HealthLimit;
				float num2 = (float)collisionData.InflictedDamage;
				bool flag2 = (blow.BlowFlag & 16) > 0;
				AttackCollisionData attackCollisionData = collisionData;
				bool flag3 = attackCollisionData.IsHorseCharge && flag2;
				if (flag3)
				{
					float horseChargePenetration = MissionGameModels.Current.AgentApplyDamageModel.GetHorseChargePenetration();
					Hero agentPartyLeader = SpecialityHelper.GetAgentPartyLeader(attackerAgent.RiderAgent);
					TKLog.Speciality.Debug(string.Format("[特性系统] 冲撞倒敵 before：{0}", horseChargePenetration));
					SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.HorseChargePenetration, agentPartyLeader, ref horseChargePenetration, 1);
					TKLog.Speciality.Debug(string.Format("[特性系统] 冲撞倒敵 after：{0}", horseChargePenetration));
					float knockDownResistance = MissionGameModels.Current.AgentStatCalculateModel.GetKnockDownResistance(victimAgent, -1);
					float num3 = (float)num * Math.Max(0f, knockDownResistance - horseChargePenetration);
					__result = (num2 >= num3);
					TKLog.Speciality.Debug(string.Format("[特性系统] 坐騎衝撞破敵計算：坐騎衝撞力={0}，被攻擊者抵抗能力={1}，本次被撞倒的臨界傷害值={2}，本次傷害值={3}", new object[]
					{
						horseChargePenetration,
						knockDownResistance,
						num3,
						num2
					}));
				}
			}
		}
	}
}
