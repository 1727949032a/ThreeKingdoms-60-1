using System;
using HarmonyLib;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Specialities
{
	// Token: 0x0200011F RID: 287
	[HarmonyPatch(typeof(SandboxAgentStatCalculateModel))]
	public class SoldierHealthSpecialities
	{
		// Token: 0x06000697 RID: 1687 RVA: 0x0004E714 File Offset: 0x0004C914
		[HarmonyPostfix]
		[HarmonyPatch("GetEffectiveMaxHealth")]
		private static void Postfix(Agent agent, ref float __result)
		{
			bool isHuman = agent.IsHuman;
			if (isHuman)
			{
				CharacterObject characterObject = agent.Character as CharacterObject;
				PartyBase agentParty = SpecialityHelper.GetAgentParty(agent);
				Hero agentPartyLeader = SpecialityHelper.GetAgentPartyLeader(agent);
				bool flag = agentParty != null && agentPartyLeader != null;
				if (flag)
				{
					SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.InfantryHealth, agentPartyLeader, ref __result, 1);
					HeroSpeciality heroSpeciality = TKCampaign.Current.SpecialitySystem.GetHeroSpeciality(agentPartyLeader, SpecialityCollection.FeiXiongJun);
					bool flag2 = heroSpeciality != null;
					if (flag2)
					{
						SpecialityHelper.AddElitePartyPerkBonusForCharacter(heroSpeciality, agentParty, ref __result, 1);
					}
				}
			}
		}
	}
}
