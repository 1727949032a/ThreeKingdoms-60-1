using System;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x0200005B RID: 91
	public class TKBattleMoraleModel : SandboxBattleMoraleModel
	{
		// Token: 0x060001DD RID: 477 RVA: 0x0001B7D8 File Offset: 0x000199D8
		public override ValueTuple<float, float> CalculateMaxMoraleChangeDueToAgentIncapacitated(Agent affectedAgent, AgentState affectedAgentState, Agent affectorAgent, in KillingBlow killingBlow)
		{
			ValueTuple<float, float> valueTuple = base.CalculateMaxMoraleChangeDueToAgentIncapacitated(affectedAgent, affectedAgentState, affectorAgent, ref killingBlow);
			CharacterObject characterObject = affectedAgent.Character as CharacterObject;
			PartyBase agentParty = SpecialityHelper.GetAgentParty(affectedAgent);
			Hero agentPartyLeader = SpecialityHelper.GetAgentPartyLeader(affectedAgent);
			bool flag = agentParty != null && agentPartyLeader != null;
			if (flag)
			{
				float item = valueTuple.Item1;
				HeroSpeciality heroSpeciality = TKCampaign.Current.SpecialitySystem.GetHeroSpeciality(agentPartyLeader, SpecialityCollection.DaJiShi);
				bool flag2 = heroSpeciality != null;
				if (flag2)
				{
					SpecialityHelper.AddElitePartyPerkBonusForCharacter(heroSpeciality, agentParty, ref item, 2);
					valueTuple.Item1 = item;
				}
			}
			return valueTuple;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0001B868 File Offset: 0x00019A68
		public override ValueTuple<float, float> CalculateMaxMoraleChangeDueToAgentPanicked(Agent agent)
		{
			ValueTuple<float, float> valueTuple = base.CalculateMaxMoraleChangeDueToAgentPanicked(agent);
			CharacterObject characterObject = agent.Character as CharacterObject;
			PartyBase agentParty = SpecialityHelper.GetAgentParty(agent);
			Hero agentPartyLeader = SpecialityHelper.GetAgentPartyLeader(agent);
			bool flag = agentParty != null && agentPartyLeader != null;
			if (flag)
			{
				float item = valueTuple.Item1;
				HeroSpeciality heroSpeciality = TKCampaign.Current.SpecialitySystem.GetHeroSpeciality(agentPartyLeader, SpecialityCollection.DaJiShi);
				bool flag2 = heroSpeciality != null;
				if (flag2)
				{
					SpecialityHelper.AddElitePartyPerkBonusForCharacter(heroSpeciality, agentParty, ref item, 2);
					valueTuple.Item1 = item;
				}
			}
			return valueTuple;
		}
	}
}
