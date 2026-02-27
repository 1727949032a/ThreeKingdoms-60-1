using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.HistoryKingdoms
{
	// Token: 0x02000217 RID: 535
	internal class NpcWuJiangMissionLogic : MissionLogic
	{
		// Token: 0x060011A8 RID: 4520 RVA: 0x000A9BC0 File Offset: 0x000A7DC0
		public override void OnAfterMissionCreated()
		{
			base.OnAfterMissionCreated();
			this._nextHealTimer = MissionTime.Zero;
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x000A9BD8 File Offset: 0x000A7DD8
		public override void OnAgentBuild(Agent agent, Banner banner)
		{
			base.OnAgentBuild(agent, banner);
			bool flag = Agent.Main == null;
			if (!flag)
			{
				bool isHuman = agent.IsHuman;
				if (isHuman)
				{
					bool flag2 = agent != null && agent.IsHero && agent != Agent.Main;
					if (flag2)
					{
						this._highLevelAiHeroes.Add(agent);
					}
					int skillValue = agent.Character.GetSkillValue(DefaultSkills.Medicine);
					agent.BaseHealthLimit += (float)skillValue;
					agent.Health += (float)skillValue;
					agent.HealthLimit += (float)skillValue;
				}
			}
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x000A9C78 File Offset: 0x000A7E78
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
			bool flag = this._highLevelAiHeroes.Contains(affectedAgent);
			if (flag)
			{
				this._highLevelAiHeroes.Remove(affectedAgent);
			}
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x000A9CB4 File Offset: 0x000A7EB4
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			bool flag = Mission.Current == null || (!Mission.Current.IsFieldBattle && !Mission.Current.IsSiegeBattle && !Mission.Current.IsSallyOutBattle);
			if (!flag)
			{
				bool flag2 = MissionTime.Now < this._nextHealTimer;
				if (!flag2)
				{
					bool flag3 = this.ApplyHealing();
					if (flag3)
					{
						this._nextHealTimer = MissionTime.SecondsFromNow(1.5f);
					}
				}
			}
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x000A9D38 File Offset: 0x000A7F38
		private bool ApplyHealing()
		{
			foreach (Agent agent in this._highLevelAiHeroes)
			{
				bool flag = agent != null && agent.IsActive() && agent.Health < agent.HealthLimit;
				if (flag)
				{
					BasicCharacterObject character = agent.Character;
					float num = (float)((character != null && character.Level > 40) ? 6 : 3);
					agent.Health = Math.Min(agent.Health + num, agent.HealthLimit);
				}
			}
			return true;
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x000A9DEC File Offset: 0x000A7FEC
		protected override void OnEndMission()
		{
			base.OnEndMission();
			this._highLevelAiHeroes.Clear();
		}

		// Token: 0x040007DB RID: 2011
		private readonly List<Agent> _highLevelAiHeroes = new List<Agent>();

		// Token: 0x040007DC RID: 2012
		private MissionTime _nextHealTimer;

		// Token: 0x040007DD RID: 2013
		private const float HealInterval = 1.5f;

		// Token: 0x040007DE RID: 2014
		private const int HealAmount = 3;
	}
}
