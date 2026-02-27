using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Modules.HistoryQuest
{
	// Token: 0x02000207 RID: 519
	public class HistoryQuessSubModule : ModuleBase
	{
		// Token: 0x06001104 RID: 4356 RVA: 0x000A3564 File Offset: 0x000A1764
		public override void InitializeGameStarter(Game game, IGameStarter gameStarter)
		{
			CampaignGameStarter campaignGameStarter = gameStarter as CampaignGameStarter;
			bool flag = campaignGameStarter != null;
			if (flag)
			{
				campaignGameStarter.AddBehavior(new HistoryQuestBehavior());
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06001105 RID: 4357 RVA: 0x000A358F File Offset: 0x000A178F
		public override IEnumerable<MissionBehavior> MissionBehaviors
		{
			get
			{
				return new List<MissionBehavior>();
			}
		}
	}
}
