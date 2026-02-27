using System;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.Duel.BattleDuel.Models
{
	// Token: 0x02000248 RID: 584
	public class DuelAgent
	{
		// Token: 0x17000362 RID: 866
		// (get) Token: 0x060012DE RID: 4830 RVA: 0x000B3649 File Offset: 0x000B1849
		public bool IsPlayerTeam
		{
			get
			{
				return this.Agent != null && (this.Agent.Team == Mission.Current.PlayerTeam || this.Agent.Team == Mission.Current.PlayerAllyTeam);
			}
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x000B3687 File Offset: 0x000B1887
		public DuelAgent(Agent agent)
		{
			this.Agent = agent;
			this.Formation = agent.Formation;
		}

		// Token: 0x040008A1 RID: 2209
		public Agent Agent;

		// Token: 0x040008A2 RID: 2210
		public Formation Formation;

		// Token: 0x040008A3 RID: 2211
		public bool ReturnFormationState;
	}
}
