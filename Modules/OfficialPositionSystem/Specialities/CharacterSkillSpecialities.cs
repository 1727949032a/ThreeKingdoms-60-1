using System;
using HarmonyLib;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Specialities
{
	// Token: 0x0200011C RID: 284
	[HarmonyPatch(typeof(SandboxAgentStatCalculateModel))]
	public class CharacterSkillSpecialities
	{
		// Token: 0x06000691 RID: 1681 RVA: 0x0004E498 File Offset: 0x0004C698
		[HarmonyPostfix]
		[HarmonyPatch("GetEffectiveSkill")]
		private static void Postfix(Agent agent, SkillObject skill, ref int __result)
		{
			Hero agentPartyLeaderFromOrigin = SpecialityHelper.GetAgentPartyLeaderFromOrigin(agent.Origin);
			bool flag = agentPartyLeaderFromOrigin != null;
			if (flag)
			{
				float num = float.Parse(__result.ToString());
				SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.AllSkillsUp, agentPartyLeaderFromOrigin, ref num, 1);
				__result = (int)num;
			}
		}
	}
}
