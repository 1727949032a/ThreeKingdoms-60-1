using System;
using HarmonyLib;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Specialities
{
	// Token: 0x0200011A RID: 282
	[HarmonyPatch(typeof(SandboxAgentStatCalculateModel))]
	public class CalvarySpeedSpecialities
	{
		// Token: 0x0600068D RID: 1677 RVA: 0x0004E274 File Offset: 0x0004C474
		[HarmonyPostfix]
		[HarmonyPatch("UpdateHorseStats")]
		private static void Postfix(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			bool flag = agent.IsMount && agent.RiderAgent != null;
			if (flag)
			{
				Hero agentPartyLeader = SpecialityHelper.GetAgentPartyLeader(agent.RiderAgent);
				bool flag2 = agentPartyLeader != null;
				if (flag2)
				{
					TKLog.Speciality.Debug(string.Format("[特性系统] 坐骑速度 before：{0}", agentDrivenProperties.MountSpeed));
					float mountSpeed = agentDrivenProperties.MountSpeed;
					SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.CalvarySpeedBooster, agentPartyLeader, ref mountSpeed, 1);
					TKLog.Speciality.Debug(string.Format("[特性系统] 坐骑速度 after：{0}", mountSpeed));
					agentDrivenProperties.MountSpeed = mountSpeed;
				}
			}
		}
	}
}
