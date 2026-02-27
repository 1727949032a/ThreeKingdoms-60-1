using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SandBox;
using SandBox.CampaignBehaviors;
using SandBox.Conversation;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.HeroJoin.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.HeroJoin.Patches
{
	// Token: 0x0200021D RID: 541
	[HarmonyPatch]
	public class CompanionRolesCampaignBehaviorPatch
	{
		// Token: 0x060011D9 RID: 4569 RVA: 0x000AD300 File Offset: 0x000AB500
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CompanionRolesCampaignBehavior), "companion_fire_on_consequence")]
		private static bool companion_fire_on_consequence_Patch()
		{
			bool flag = Hero.OneToOneConversationHero == null;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				Hero companion = Hero.OneToOneConversationHero;
				RecruitHeroBehavior behavior = Campaign.Current.CampaignBehaviorManager.GetBehavior<RecruitHeroBehavior>();
				Clan clan3;
				bool flag2 = !behavior.TryGetCompanionOriginalClan(companion, out clan3);
				if (flag2)
				{
					result = true;
				}
				else
				{
					Agent oneToOneConversationAgent = ConversationMission.OneToOneConversationAgent;
					RemoveCompanionAction.ApplyByFire(Hero.OneToOneConversationHero.CompanionOf, Hero.OneToOneConversationHero);
					bool flag3 = Hero.MainHero.CurrentSettlement != null;
					if (flag3)
					{
						AgentNavigator agentNavigator = oneToOneConversationAgent.GetComponent<CampaignAgentComponent>().AgentNavigator;
						bool flag4 = ((agentNavigator != null) ? agentNavigator.GetActiveBehavior() : null) is FollowAgentBehavior;
						if (flag4)
						{
							agentNavigator.GetBehaviorGroup<DailyBehaviorGroup>().RemoveBehavior<FollowAgentBehavior>();
						}
						LocationCharacter locationCharacter = LocationComplex.Current.FindCharacter(oneToOneConversationAgent);
						PlayerEncounter.LocationEncounter.RemoveAccompanyingCharacter(locationCharacter);
					}
					bool flag5 = PlayerEncounter.Current != null;
					if (flag5)
					{
						PlayerEncounter.LeaveEncounter = true;
					}
					bool flag6 = clan3.IsReady && !clan3.IsEliminated;
					if (flag6)
					{
						companion.Clan = clan3;
						MakeHeroFugitiveAction.Apply(companion);
					}
					else
					{
						bool flag7 = clan3.Kingdom != null;
						if (flag7)
						{
							Clan randomElementInefficiently = Extensions.GetRandomElementInefficiently<Clan>(from clan in clan3.Kingdom.Clans
							where clan.IsReady && !clan.IsEliminated
							select clan);
							companion.Clan = randomElementInefficiently;
							MakeHeroFugitiveAction.Apply(companion);
						}
						else
						{
							IEnumerable<Clan> enumerable = from clan in Clan.All
							where clan.Kingdom != null && clan.IsReady && !clan.IsEliminated
							select clan;
							Clan[] source = (enumerable as Clan[]) ?? enumerable.ToArray<Clan>();
							Clan clan2 = ((source.FirstOrDefault((Clan clan) => clan.Culture == companion.Culture && companion.GetRelation(clan.Leader) > 0) ?? source.FirstOrDefault((Clan clan) => clan.Culture == companion.Culture)) ?? source.FirstOrDefault((Clan clan) => companion.GetRelation(clan.Leader) > 0)) ?? source.FirstOrDefault<Clan>();
							companion.Clan = clan2;
							MakeHeroFugitiveAction.Apply(companion);
						}
					}
					result = false;
				}
			}
			return result;
		}
	}
}
