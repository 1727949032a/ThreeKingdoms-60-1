using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using YiGu.ThreeKingdoms.Core;

namespace YiGu.ThreeKingdoms.Modules.HistoryQuess
{
	// Token: 0x0200020D RID: 525
	internal class DongbaiMissionLogic : MissionLogic
	{
		// Token: 0x0600117E RID: 4478 RVA: 0x000A8890 File Offset: 0x000A6A90
		public override void OnAgentCreated(Agent agent)
		{
			base.OnAgentCreated(agent);
			bool flag = TKCampaign.Current.HistoryQuest != null && TKCampaign.Current.HistoryQuest.saiWaiZhiGe_dongbai_01_haogandu >= 40;
			if (flag)
			{
				this.is_dongbai_ok = true;
			}
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x000A88D8 File Offset: 0x000A6AD8
		public override void AfterAddTeam(Team team)
		{
			base.AfterAddTeam(team);
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x000A88E4 File Offset: 0x000A6AE4
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			bool flag = Agent.Main != null && Mission.Current.IsFieldBattle;
			if (flag)
			{
				Mission mission = Mission.Current;
				bool flag2 = this.is_dongbai_ok;
				if (flag2)
				{
					this.is_dongbai_ok = false;
					MobileParty mobileParty = MobileParty.CreateParty("dongbai", null, null);
					CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("lord_dongbai");
					bool flag3 = Mission.Current.Agents.Count > 1500;
					Team playerAllyTeam = Mission.Current.PlayerAllyTeam;
					bool flag4 = !flag3;
					if (flag4)
					{
						PartyAgentOrigin partyAgentOrigin = new PartyAgentOrigin(MobileParty.MainParty.Party, @object, -1, default(UniqueTroopDescriptor), false);
						Agent agent = Mission.Current.SpawnTroop(partyAgentOrigin, true, true, @object.HasMount(), false, 1, 1, true, true, false, null, null, null, null, 10, false);
						agent.TeleportToPosition(Agent.Main.Position);
						ActionIndexCache actionIndexCache = ActionIndexCache.Create("act_stand_up_floor_1");
						agent.SetActionChannel(0, actionIndexCache, true, 0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						agent.SetWatchState(2);
						for (int i = 0; i < 5; i++)
						{
							CharacterObject object2 = MBObjectManager.Instance.GetObject<CharacterObject>("mateng_sol_001");
							PartyAgentOrigin partyAgentOrigin2 = new PartyAgentOrigin(MobileParty.MainParty.Party, object2, -1, default(UniqueTroopDescriptor), false);
							Agent agent2 = Mission.Current.SpawnTroop(partyAgentOrigin2, true, true, object2.HasMount(), false, 1, 1, true, true, false, null, null, null, null, 10, false);
							agent.TeleportToPosition(Agent.Main.Position);
							ActionIndexCache actionIndexCache2 = ActionIndexCache.Create("act_stand_up_floor_1");
							agent.SetActionChannel(0, actionIndexCache, true, 0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
							agent.SetWatchState(2);
						}
					}
				}
			}
		}

		// Token: 0x040007CE RID: 1998
		private bool is_dongbai_ok = false;
	}
}
