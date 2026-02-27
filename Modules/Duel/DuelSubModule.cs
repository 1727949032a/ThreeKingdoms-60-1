using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core.Frameworks;
using YiGu.ThreeKingdoms.Modules.Duel.BattleDuel;
using YiGu.ThreeKingdoms.Modules.Duel.FriendlyDuel;

namespace YiGu.ThreeKingdoms.Modules.Duel
{
	// Token: 0x02000234 RID: 564
	public class DuelSubModule : ModuleBase
	{
		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06001256 RID: 4694 RVA: 0x000AFF36 File Offset: 0x000AE136
		public override IEnumerable<CampaignBehaviorBase> CampaignBehaviors
		{
			get
			{
				return new List<CampaignBehaviorBase>
				{
					new FriendlyDuelCampaignBehavior()
				};
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x000AFF49 File Offset: 0x000AE149
		public override IEnumerable<MissionBehavior> MissionBehaviors
		{
			get
			{
				return new List<MissionBehavior>
				{
					new BattleDuelMissionLogic()
				};
			}
		}
	}
}
